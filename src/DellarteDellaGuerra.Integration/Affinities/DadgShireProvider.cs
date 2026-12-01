using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Domain.Titles.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// DADG's shires for the affinities module: the title tree's shires and the village liberties,
/// filled in from the campaign with their towns, castles and villages and with who governs them
/// today. Redrawn once a day, since holders and owners change.
/// </summary>
public sealed class DadgShireProvider : IShireProvider
{
    private static readonly IReadOnlyList<Shire> NoShires = Array.Empty<Shire>();

    private readonly ShireLayout _shireLayout;
    private readonly IGenealogy _genealogy;
    private readonly ILogger _logger;
    private readonly HashSet<string> _warnings = new(StringComparer.Ordinal);

    private IReadOnlyList<Shire> _shires = NoShires;
    private int _drawnOnDay = int.MinValue;

    public DadgShireProvider(ShireLayout shireLayout, IGenealogy genealogy, ILoggerFactory loggerFactory)
    {
        _shireLayout = shireLayout;
        _genealogy = genealogy;
        _logger = loggerFactory.CreateLogger<DadgShireProvider>();
    }

    public IReadOnlyList<Shire> GetShires()
    {
        if (Campaign.Current is null)
        {
            return NoShires;
        }

        int today = (int)TaleWorlds.CampaignSystem.CampaignTime.Now.ToDays;

        // An empty drawing is never kept: the titles may simply not be loaded yet.
        if (today != _drawnOnDay || _shires.Count == 0)
        {
            _shires = DrawAll();
            _drawnOnDay = today;
        }

        return _shires;
    }

    /// <summary>A village is church land when a bishop governs its shire.</summary>
    public bool IsChurchLand(string villageId) =>
        GetShires().Any(shire => shire.Kind == JurisdictionKind.Ecclesiastical
                                 && shire.Seats.Any(seat => seat.SettlementId == villageId));

    private IReadOnlyList<Shire> DrawAll()
    {
        IReadOnlyList<ShireSketch> sketches = _shireLayout.Execute();
        var villageClaims = new VillageClaims(sketches);
        List<Shire> shires = sketches
            .Select(sketch => sketch.VillageIds.Count > 0 ? DrawLiberty(sketch) : Draw(sketch, villageClaims))
            .Where(shire => shire.Seats.Count > 0)
            .ToList();

        // With nothing drawn the map is not loaded yet, and nothing can be said to be missing from it.
        if (shires.Count > 0)
        {
            WarnOnce(Complaints(sketches));
        }

        return shires;
    }

    private Shire Draw(ShireSketch sketch, VillageClaims villageClaims)
    {
        Title principal = sketch.SeatedTitles
            .OrderByDescending(title => title.Rank)
            .ThenBy(title => title.Id, StringComparer.Ordinal)
            .First();
        Clan? seatOwner = Settlement.Find(principal.SeatSettlementId)?.OwnerClan;

        return new Shire(
            sketch.Id,
            sketch.Name,
            sketch.Kind,
            sketch.SeatedTitles.SelectMany(title => SeatsOf(title.SeatSettlementId, villageClaims)).ToList(),
            seatOwner?.Kingdom?.RulingClan?.StringId,
            sketch.Kind == JurisdictionKind.Palatine ? _genealogy.GetHolderClanOf(principal) ?? seatOwner?.StringId : null,
            sketch.SeeId,
            sketch.SeeName,
            sketch.IsMarch,
            sketch.IsPalatinate);
    }

    /// <summary>
    /// A village liberty has no seated title: its seats are its villages, and its Crown is that of
    /// the realm the lord of its first village belongs to.
    /// </summary>
    private Shire DrawLiberty(ShireSketch sketch)
    {
        List<Settlement> villages = sketch.VillageIds.Select(Settlement.Find).Where(IsVillage).ToList();

        return new Shire(
            sketch.Id,
            sketch.Name,
            sketch.Kind,
            villages.Select(village => new ShireSeat(village.StringId, SeatKind.Village)).ToList(),
            villages.FirstOrDefault()?.OwnerClan?.Kingdom?.RulingClan?.StringId,
            null,
            sketch.SeeId,
            sketch.SeeName,
            sketch.IsMarch,
            sketch.IsPalatinate);
    }

    private IEnumerable<ShireSeat> SeatsOf(string settlementId, VillageClaims villageClaims)
    {
        Settlement? settlement = Settlement.Find(settlementId);

        if (settlement is null)
        {
            yield break;
        }

        yield return new ShireSeat(
            settlementId,
            settlement.IsTown ? SeatKind.Town : settlement.IsVillage ? SeatKind.Village : SeatKind.Castle);

        // A village that a liberty has claimed is a seat of that liberty alone.
        foreach (string villageId in villageClaims.Unclaimed(
                     settlement.BoundVillages.Select(village => village.Settlement.StringId)))
        {
            yield return new ShireSeat(villageId, SeatKind.Village);
        }
    }

    private bool IsVillage(Settlement? settlement) => settlement is not null && settlement.IsVillage;

    /// <summary>What the configured liberties ask for that the titles or the map cannot give.</summary>
    private IEnumerable<string> Complaints(IReadOnlyList<ShireSketch> sketches)
    {
        foreach (string libertyId in _shireLayout.RefusedLibertyIds())
        {
            yield return $"Village liberty '{libertyId}' is not drawn: a title already has that id";
        }

        foreach (ShireSketch sketch in sketches)
        {
            foreach (string villageId in sketch.VillageIds.Where(villageId => !IsVillage(Settlement.Find(villageId))))
            {
                yield return $"Village liberty '{sketch.Id}' names '{villageId}', "
                             + "which is not a village of the map: it is left out";
            }
        }
    }

    private void WarnOnce(IEnumerable<string> complaints)
    {
        foreach (string complaint in complaints.Where(_warnings.Add))
        {
            _logger.Warn(complaint);
        }
    }
}
