using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// A duty in words: what it asks, as the middle of a sentence ("hold the county court at
/// Warwick"), as a menu option ("Hold the county court (your duty as Sheriff of Warwickshire)"),
/// and as a row of the Offices page.
/// </summary>
public sealed class DutyWords
{
    private readonly Names _names;
    private readonly ICalendar _calendar;
    private readonly DutyRules _dutyRules;

    public DutyWords(Names names, ICalendar calendar, DutyRules dutyRules)
    {
        _names = names;
        _calendar = calendar;
        _dutyRules = dutyRules;
    }

    /// <summary>What the duty asks, as the middle of a sentence.</summary>
    public string Task(Duty duty, Office office)
    {
        string place = duty.PlaceId is null ? "" : _names.Settlement(duty.PlaceId);
        string shire = _names.Shire(office.ShireId);
        string band = "a band of " + Number(_dutyRules.OutlawBandAtLeast) + " or more";

        return duty.Kind switch
        {
            DutyKind.HoldManorCourt => "hold the manor court at " + place,
            DutyKind.GatherRents => "see the lord's rents gathered at " + place,
            DutyKind.AuditAccounts => "audit the accounts at " + place,
            DutyKind.VictualHousehold => "victual the household at " + place + " with " + duty.Amount + " measures of food",
            DutyKind.StrengthenGarrison => "leave " + duty.Amount + " men in the garrison of " + place,
            DutyKind.SeeToWalls => "see to the walls of " + place,
            DutyKind.HoldSessions => "hold the sessions of the peace at " + place,
            DutyKind.KeepThePeace => "keep the peace of " + shire + " by beating " + band + " outlaws there",
            DutyKind.HoldCountyCourt => "hold the county court at " + place,
            DutyKind.TakeOutlaw => "take an outlaw in " + shire + " by beating " + band + " outlaws there",
            DutyKind.RideTheMarch => "ride the march of " + shire + " and beat " + band + " outlaws or the realm's enemies there",
            _ => "leave " + duty.Amount + " men in the garrison of " + place
        };
    }

    /// <summary>The duty as the name of a deed: "Hold the county court".</summary>
    public string Short(DutyKind kind) => kind switch
    {
        DutyKind.HoldManorCourt => "Hold the manor court",
        DutyKind.GatherRents => "See the rents gathered",
        DutyKind.AuditAccounts => "Audit the accounts",
        DutyKind.VictualHousehold => "Victual the household",
        DutyKind.SeeToWalls => "See to the walls",
        DutyKind.HoldSessions => "Hold the sessions of the peace",
        DutyKind.KeepThePeace => "Keep the peace",
        DutyKind.HoldCountyCourt => "Hold the county court",
        DutyKind.TakeOutlaw => "Take an outlaw",
        DutyKind.RideTheMarch => "Ride the march",
        _ => "Strengthen the garrison"
    };

    public string MenuOption(Duty duty, Office office) => Short(duty.Kind) + " (your duty as " + _names.Office(office) + ")";

    public string Before(Duty duty) => "before " + _calendar.Date(duty.DueDay);

    /// <summary>What doing it earns and what leaving it costs, as a sentence.</summary>
    public string Stakes(Office office, string? patronId)
    {
        int perquisites = _dutyRules.PerquisitesOf(office.Kind);

        return patronId is null
            ? "Done, it pays " + perquisites + " denars."
            : "Done, it earns " + _dutyRules.FavourForDutyDone + " favour with " + _names.Patron(patronId) + " and "
              + perquisites + " denars; left undone, it costs " + -_dutyRules.FavourForNeglect + " favour.";
    }

    /// <summary>
    /// What the patron of the offices says to the player's face when their last duty was left
    /// undone, one sentence; null when nothing was neglected.
    /// </summary>
    public string? Reproach(IReadOnlyList<Office> neglected) =>
        neglected.Count == 0
            ? null
            : "You let your " + (neglected.Count == 1 ? "duty" : "duties") + " as "
              + string.Join(" and as ", neglected.Select(office => _names.Office(office)))
              + " lapse, and I have not forgotten it.";

    public string RowTitle(Duty duty, Office office) => "Duty: " + Task(duty, office);

    public string RowDetail(Duty duty, Office office, string? patronId, int neglectedInARow) =>
        Capitalised(Before(duty)) + ", as " + _names.Office(office) + ". " + Stakes(office, patronId)
        + (neglectedInARow + 1 >= _dutyRules.NeglectsBeforeTurnedOut
            ? " You let the last one lapse: leave this one too and you lose the office."
            : " " + _dutyRules.NeglectsBeforeTurnedOut + " duties left undone in a row lose the office.");

    private static readonly string[] Small =
    {
        "none", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve"
    };

    /// <summary>A small number in words, as a herald would say it; a larger one in figures.</summary>
    private static string Number(int count) => count >= 0 && count < Small.Length ? Small[count] : count.ToString();

    private static string Capitalised(string text) => char.ToUpperInvariant(text[0]) + text.Substring(1);
}
