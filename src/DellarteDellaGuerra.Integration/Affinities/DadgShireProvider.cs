using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Domain.Titles.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// DADG's shires for the affinities module: the title tree's shires, filled in from the campaign
/// with their towns, castles and villages and with who governs them today. Redrawn once a day,
/// since holders and owners change.
/// </summary>
public sealed class DadgShireProvider : IShireProvider
{
    private static readonly IReadOnlyList<Shire> NoShires = Array.Empty<Shire>();

    private readonly ShireLayout _shireLayout;
    private readonly IGenealogy _genealogy;

    private IReadOnlyList<Shire> _shires = NoShires;
    private int _drawnOnDay = int.MinValue;

    public DadgShireProvider(ShireLayout shireLayout, IGenealogy genealogy)
    {
        _shireLayout = shireLayout;
        _genealogy = genealogy;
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
            _shires = _shireLayout.Execute().Select(Draw).Where(shire => shire.Seats.Count > 0).ToList();
            _drawnOnDay = today;
        }

        return _shires;
    }

    /// <summary>A village is church land when a bishop governs its shire.</summary>
    public bool IsChurchLand(string villageId) =>
        GetShires().Any(shire => shire.Kind == JurisdictionKind.Ecclesiastical
                                 && shire.Seats.Any(seat => seat.SettlementId == villageId));

    private Shire Draw(ShireSketch sketch)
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
            sketch.SeatedTitles.SelectMany(title => SeatsOf(title.SeatSettlementId)).ToList(),
            seatOwner?.Kingdom?.RulingClan?.StringId,
            sketch.Kind == JurisdictionKind.Palatine ? _genealogy.GetHolderClanOf(principal) ?? seatOwner?.StringId : null,
            sketch.SeeId,
            sketch.SeeName,
            sketch.IsMarch,
            sketch.IsPalatinate);
    }

    private IEnumerable<ShireSeat> SeatsOf(string settlementId)
    {
        Settlement? settlement = Settlement.Find(settlementId);

        if (settlement is null)
        {
            yield break;
        }

        yield return new ShireSeat(
            settlementId,
            settlement.IsTown ? SeatKind.Town : settlement.IsVillage ? SeatKind.Village : SeatKind.Castle);

        foreach (Village village in settlement.BoundVillages)
        {
            yield return new ShireSeat(village.Settlement.StringId, SeatKind.Village);
        }
    }
}
