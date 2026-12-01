using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Domain.Titles.Port;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// A shire as the title tree draws it: the group it is named after and the seated titles in it.
/// A village liberty has no seated title: it is drawn from the villages it names.
/// </summary>
public record ShireSketch(
    string Id,
    string Name,
    IReadOnlyList<Title> SeatedTitles,
    JurisdictionKind Kind,
    string? SeeId,
    string? SeeName,
    bool IsMarch,
    bool IsPalatinate = false)
{
    /// <summary>The villages a village liberty is made of. A shire drawn from titles names none.</summary>
    public IReadOnlyList<string> VillageIds { get; init; } = Array.Empty<string>();
}

/// <summary>
/// Draws the shires from the de jure title tree. Every seated title belongs to the nearest group
/// above it that has no seat of its own, and that group is its shire. A seated title that is given
/// a jurisdiction of its own is a liberty: it is carved out of that group and is a shire by itself.
/// The configured jurisdiction of a shire is that of the nearest group, from the shire upwards,
/// that has one. A village liberty is one more shire, church land under its see, made of the
/// villages it names and of no title.
/// </summary>
public sealed class ShireLayout
{
    private readonly IFeudalStructure _feudalStructure;
    private readonly ITitleRepository _titleRepository;
    private readonly Dictionary<string, Jurisdiction> _jurisdictionByTitleId;
    private readonly IReadOnlyList<VillageLiberty> _villageLiberties;

    public ShireLayout(
        IFeudalStructure feudalStructure, ITitleRepository titleRepository, JurisdictionConfig jurisdictionConfig)
    {
        _feudalStructure = feudalStructure;
        _titleRepository = titleRepository;
        _jurisdictionByTitleId = jurisdictionConfig.Jurisdictions
            .ToDictionary(jurisdiction => jurisdiction.TitleId, StringComparer.Ordinal);
        _villageLiberties = jurisdictionConfig.VillageLiberties;
    }

    public IReadOnlyList<ShireSketch> Execute()
    {
        List<ShireSketch> fromTitles = _titleRepository.GetAllTitles()
            .Where(IsSeated)
            .GroupBy(ShireIdOf, StringComparer.Ordinal)
            .Select(shire => Sketch(shire.Key, shire.OrderBy(title => title.Id, StringComparer.Ordinal).ToList()))
            .ToList();

        // With no title drawn the titles are not loaded yet, and a liberty alone is not a drawing.
        if (fromTitles.Count == 0)
        {
            return fromTitles;
        }

        return fromTitles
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

    private bool IsSeated(Title? title) => !string.IsNullOrEmpty(title?.SeatSettlementId);

    private bool SharesATitleId(VillageLiberty liberty) => _titleRepository.GetTitle(liberty.Id) is not null;

    private string ShireIdOf(Title title)
    {
        if (_jurisdictionByTitleId.ContainsKey(title.Id))
        {
            return title.Id;
        }

        foreach (string groupId in Ancestors(title.Id))
        {
            if (!IsSeated(_titleRepository.GetTitle(groupId)))
            {
                return groupId;
            }
        }

        // A seated title with no group above it is a shire by itself.
        return title.Id;
    }

    private ShireSketch Sketch(string shireId, IReadOnlyList<Title> seatedTitles)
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
            governing?.IsPalatinate ?? false);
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
