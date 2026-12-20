using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Affairs;

/// <summary>Turns ids and kinds into the names the player reads.</summary>
public sealed class Names : ICalendar
{
    private readonly CampaignLookup _campaignLookup;
    private readonly ShireMap _shireMap;
    private readonly PlaceNames _placeNames;

    public Names(CampaignLookup campaignLookup, ShireMap shireMap, PlaceNames placeNames)
    {
        _campaignLookup = campaignLookup;
        _shireMap = shireMap;
        _placeNames = placeNames;
    }

    /// <summary>A house by its clan name, or a bishop's see by the name the host gave it.</summary>
    public string Patron(string? patronId)
    {
        if (patronId is null)
        {
            return "nobody";
        }

        return _campaignLookup.Clan(patronId)?.Name.ToString() ?? _shireMap.SeeNameOf(patronId) ?? patronId;
    }

    /// <summary>
    /// Houses as a sentence names them: "Percy", "Percy and Neville", "Percy, Neville and Grey",
    /// and past the most named, the rest counted: "Percy, Neville, Grey and 2 more".
    /// </summary>
    public string Patrons(IReadOnlyList<string> patronIds, int mostNamed)
    {
        List<string> named = patronIds.Take(mostNamed).Select(Patron).ToList();
        int rest = patronIds.Count - named.Count;

        if (rest > 0)
        {
            return string.Join(", ", named) + " and " + rest + " more";
        }

        return named.Count <= 1
            ? string.Join("", named)
            : string.Join(", ", named.Take(named.Count - 1)) + " and " + named[named.Count - 1];
    }

    public bool IsSee(string patronId) => _shireMap.IsSee(patronId);

    /// <summary>A campaign day as the calendar date the player knows it by.</summary>
    public string Date(float day) => TaleWorlds.CampaignSystem.CampaignTime.Days(day).ToString();

    /// <summary>A settlement by its plain name: a host may dress the map label with dots, which a sentence does not want.</summary>
    public string Settlement(string settlementId) =>
        _campaignLookup.Settlement(settlementId)?.Name.ToString().Replace("·", "").Trim() ?? settlementId;

    /// <summary>The town or castle a village is bound to, by its plain name, or null when it is bound to none.</summary>
    public string? SeatOf(string villageId)
    {
        string? seatId = _campaignLookup.Settlement(villageId)?.Village?.Bound?.StringId;

        return seatId is null ? null : Settlement(seatId);
    }

    public string Shire(string shireId) => _shireMap.Find(shireId)?.Name ?? shireId;

    /// <summary>What manner of place a settlement is, as its menu is called: "town", "castle" or "village".</summary>
    public string KindOfPlace(string settlementId)
    {
        SeatKind? kind = _shireMap.ShireOf(settlementId)?.Seats
            .Where(seat => seat.SettlementId == settlementId)
            .Select(seat => (SeatKind?)seat.Kind)
            .FirstOrDefault();

        return kind == SeatKind.Castle ? "castle" : kind == SeatKind.Village ? "village" : "town";
    }

    public string Hero(string heroId) => _campaignLookup.Hero(heroId)?.Name.ToString() ?? heroId;

    public string Degree(Dignity dignity) => dignity.ToString();

    /// <summary>A degree as it stands in a sentence: "a knight", "an esquire".</summary>
    public string ADegree(Dignity dignity) =>
        (dignity == Dignity.Esquire || dignity == Dignity.Earl ? "an " : "a ") + Degree(dignity).ToLowerInvariant();

    public string Office(OfficeKind kind) =>
        kind == OfficeKind.JusticeOfThePeace ? "Justice of the Peace" :
        kind == OfficeKind.WardenOfTheMarches ? "Warden of the Marches" :
        kind.ToString();

    /// <summary>
    /// An office with its place, such as "Sheriff of Kent", "Constable of Dover" or "Warden of the
    /// East March".
    /// </summary>
    public string Office(Office office)
    {
        if (office.Kind == OfficeKind.WardenOfTheMarches)
        {
            return "Warden of " + _placeNames.MarchOf(Shire(office.ShireId));
        }

        return Office(office.Kind) + " of "
               + (office.SeatId == office.ShireId ? _placeNames.Of(Shire(office.ShireId)) : Settlement(office.SeatId));
    }

    public string Government(Shire shire) =>
        shire.Kind == JurisdictionKind.Ecclesiastical && shire.IsPalatinate ? "Palatinate of the Church" :
        shire.Kind == JurisdictionKind.Ecclesiastical ? "Liberty of the Church" :
        shire.Kind == JurisdictionKind.Palatine ? "County palatine" :
        "Royal shire";
}
