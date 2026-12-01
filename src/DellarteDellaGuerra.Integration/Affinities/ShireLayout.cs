using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Domain.Titles.Port;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// Draws the shires from the de jure title tree. Every seated title belongs to the nearest group
/// above it that has no seat of its own, and that group is its shire. A seated title that is given
/// a jurisdiction of its own is a liberty: it is carved out of that group and is a shire by itself.
/// The configured jurisdiction of a shire is that of the nearest group, from the shire upwards,
/// that has one. A village liberty is one more shire, church land under its see, made of the
/// villages it names and of no title. A carved liberty may give villages back: they are bound to
/// its seat, and they go to the shire the title was carved out of.
/// </summary>
public sealed class ShireLayout
{
    private readonly IFeudalStructure _feudalStructure;
    private readonly ITitleRepository _titleRepository;
    private readonly IReadOnlyList<Jurisdiction> _jurisdictions;
    private readonly Dictionary<string, Jurisdiction> _jurisdictionByTitleId;
    private readonly IReadOnlyList<VillageLiberty> _villageLiberties;

    public ShireLayout(
        IFeudalStructure feudalStructure, ITitleRepository titleRepository, JurisdictionConfig jurisdictionConfig)
    {
        _feudalStructure = feudalStructure;
        _titleRepository = titleRepository;
        _jurisdictions = jurisdictionConfig.Jurisdictions;
        _jurisdictionByTitleId = _jurisdictions
            .ToDictionary(jurisdiction => jurisdiction.TitleId, StringComparer.Ordinal);
        _villageLiberties = jurisdictionConfig.VillageLiberties;
        IsAsWritten = jurisdictionConfig.IsAsWritten;
    }

    /// <summary>
    /// Whether the shires are laid out from the jurisdictions file as written. They are not when
    /// the file could not be read: every shire is then royal, and no liberty is drawn.
    /// </summary>
    public bool IsAsWritten { get; }

    public IReadOnlyList<ShireSketch> Execute()
    {
        ILookup<string, Title> titlesByShireId = _titleRepository.GetAllTitles()
            .Where(IsSeated)
            .OrderBy(title => title.Id, StringComparer.Ordinal)
            .ToLookup(ShireIdOf, StringComparer.Ordinal);

        // With no title drawn the titles are not loaded yet, and a liberty alone is not a drawing.
        if (titlesByShireId.Count == 0)
        {
            return Array.Empty<ShireSketch>();
        }

        ILookup<string, string> givenBackByShireId = Releases()
            .ToLookup(release => release.ShireId, release => release.VillageId, StringComparer.Ordinal);

        // A shire that only has villages given back to it is drawn too, so that they are not lost.
        return titlesByShireId.Select(shire => shire.Key)
            .Union(givenBackByShireId.Select(shire => shire.Key), StringComparer.Ordinal)
            .Select(shireId => Sketch(shireId, titlesByShireId[shireId].ToList(), givenBackByShireId[shireId].ToList()))
            .Concat(_villageLiberties.Where(liberty => !SharesATitleId(liberty)).Select(SketchOf))
            .OrderBy(shire => shire.Id, StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>
    /// The village liberties that are not drawn, because a title already has their id: a shire
    /// and its offices are known by that id, and two shires cannot share one.
    /// </summary>
    public IReadOnlyList<string> RefusedLibertyIds() =>
        _villageLiberties.Where(SharesATitleId).Select(liberty => liberty.Id).ToList();

    /// <summary>
    /// The entries that name lay villages and cannot give them back: only a seated title carved
    /// out of a shire has a shire to give them back to. Their lay villages stay where they are.
    /// </summary>
    public IReadOnlyList<string> UnableToGiveBackTitleIds() =>
        _jurisdictions
            .Where(jurisdiction => jurisdiction.LayVillageIds.Count > 0 && ShireAround(jurisdiction.TitleId) is null)
            .Select(jurisdiction => jurisdiction.TitleId)
            .ToList();

    /// <summary>
    /// The seat a village must be bound to for its liberty to give it back, or null when no carved
    /// liberty gives the village back.
    /// </summary>
    public string? SeatGivingBack(string villageId) =>
        Releases().Where(release => release.VillageId == villageId).Select(release => release.SeatId).FirstOrDefault();

    private bool IsSeated(Title? title) => !string.IsNullOrEmpty(title?.SeatSettlementId);

    private bool SharesATitleId(VillageLiberty liberty) => _titleRepository.GetTitle(liberty.Id) is not null;

    /// <summary>A seated title with a jurisdiction of its own, or with no group above it, is a shire by itself.</summary>
    private string ShireIdOf(Title title) =>
        _jurisdictionByTitleId.ContainsKey(title.Id) ? title.Id : ShireAround(title.Id) ?? title.Id;

    /// <summary>The shire a seated title lies in when it is not carved out, or null when it has none.</summary>
    private string? ShireAround(string titleId)
    {
        if (!IsSeated(_titleRepository.GetTitle(titleId)))
        {
            return null;
        }

        foreach (string groupId in Ancestors(titleId))
        {
            if (!IsSeated(_titleRepository.GetTitle(groupId)))
            {
                return groupId;
            }
        }

        return null;
    }

    /// <summary>Each village a carved liberty gives back, with the shire it goes to and the liberty's seat.</summary>
    private IEnumerable<(string ShireId, string SeatId, string VillageId)> Releases()
    {
        foreach (Jurisdiction jurisdiction in _jurisdictions)
        {
            string? shireId = jurisdiction.LayVillageIds.Count > 0 ? ShireAround(jurisdiction.TitleId) : null;

            if (shireId is null)
            {
                continue;
            }

            string seatId = _titleRepository.GetTitle(jurisdiction.TitleId)!.SeatSettlementId;

            foreach (string villageId in jurisdiction.LayVillageIds)
            {
                yield return (shireId, seatId, villageId);
            }
        }
    }

    private ShireSketch Sketch(string shireId, IReadOnlyList<Title> seatedTitles, IReadOnlyList<string> villageIds)
    {
        List<Jurisdiction> configured = new[] { shireId }
            .Concat(Ancestors(shireId))
            .Where(_jurisdictionByTitleId.ContainsKey)
            .Select(titleId => _jurisdictionByTitleId[titleId])
            .ToList();
        Jurisdiction? governing = configured.FirstOrDefault(jurisdiction => jurisdiction.Kind != JurisdictionKind.Royal);

        return new ShireSketch(
            shireId,
            _feudalStructure.GetTitleName(shireId) ?? shireId,
            seatedTitles,
            governing?.Kind ?? JurisdictionKind.Royal,
            governing?.SeeId,
            governing?.SeeName,
            configured.Any(jurisdiction => jurisdiction.IsMarch),
            governing?.IsPalatinate ?? false)
        {
            VillageIds = villageIds
        };
    }

    private ShireSketch SketchOf(VillageLiberty liberty) =>
        new(
            liberty.Id,
            liberty.Name,
            Array.Empty<Title>(),
            JurisdictionKind.Ecclesiastical,
            liberty.SeeId,
            liberty.SeeName,
            IsMarch: false)
        {
            VillageIds = liberty.VillageIds
        };

    private IEnumerable<string> Ancestors(string titleId)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal) { titleId };
        string? parentId = _feudalStructure.GetDeJureSuzerainTitleId(titleId);

        while (parentId is not null && seen.Add(parentId))
        {
            yield return parentId;
            parentId = _feudalStructure.GetDeJureSuzerainTitleId(parentId);
        }
    }
}
