using System.Globalization;
using Bannerlord.Affinities.Domain.Duties;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the player is told on the map of his duties: a duty laid, near its day, laid again while
/// he is captive, set aside because its place could not be reached or no band was abroad,
/// neglected, and the office lost for neglect. A lord is spoken of as "he";
/// whoever shows the words turns it for a lady.
/// </summary>
public sealed class DutyTidingWords
{
    private readonly Names _names;
    private readonly DutyWords _dutyWords;
    private readonly DutyRules _dutyRules;

    public DutyTidingWords(Names names, DutyWords dutyWords, DutyRules dutyRules)
    {
        _names = names;
        _dutyWords = dutyWords;
        _dutyRules = dutyRules;
    }

    public string Of(DutyEvent dutyEvent)
    {
        string office = _names.Office(dutyEvent.Office);
        string task = _dutyWords.Task(dutyEvent.Duty, dutyEvent.Office);
        string patron = _names.Patron(dutyEvent.PatronId);

        return dutyEvent.Kind switch
        {
            DutyEventKind.Laid => "Your duty as " + office + ": " + task + ", " + _dutyWords.Before(dutyEvent.Duty) + ". "
                                  + How(dutyEvent.Duty) + " " + _dutyWords.Stakes(dutyEvent.Office, dutyEvent.PatronId)
                                  + (dutyEvent.Duty.Kind == DutyKind.SeeToWalls
                                      ? " Paying for the repair yourself costs " + dutyEvent.Duty.Amount.ToString("N0", CultureInfo.InvariantCulture) + " denars."
                                      : ""),
            DutyEventKind.Warned => _dutyRules.WarningDaysBefore + " days remain to " + task + ", your duty as " + office + ".",
            DutyEventKind.Hindered => Hindrance(dutyEvent) + ", so your duty as " + office + " is laid on you again: " + task
                                      + ", " + _dutyWords.Before(dutyEvent.Duty) + ".",
            DutyEventKind.SetAside when dutyEvent.Hindrance == DutyHindrance.NoOutlaws =>
                "No outlaws" + (dutyEvent.Duty.Kind == DutyKind.RideTheMarch ? " or enemies" : "") + " were to be found in "
                + _names.Shire(dutyEvent.Office.ShireId) + "; your duty as " + office
                + " is discharged without blame, and without its perquisites.",
            DutyEventKind.SetAside => Hindrance(dutyEvent) + ", so your duty as " + office + " (" + task
                                      + ") is set aside without blame. Another will be laid in its turn.",
            DutyEventKind.Neglected => "You did not " + task + ", and your duty as " + office + " has lapsed."
                                       + Favour(dutyEvent, patron)
                                       + " Leave the next one undone and you will be turned out of the office.",
            _ => "You did not " + task + ". " + (dutyEvent.PatronId is null ? "You are" : patron + " has")
                 + " turned you out of the office of " + office + " for neglect." + Favour(dutyEvent, patron)
        };
    }

    /// <summary>"Beauchamp lets you know that Beaumont, who wears the same badge as you, should win at the county court."</summary>
    public string LordLeans(Duty duty) =>
        duty.Case?.LordsManId is null ? "" :
        duty.Case.LordsManId == duty.Case.LordId
            ? _names.Patron(duty.Case.LordId) + " lets you know that his own house is at law at " + Court(duty.Kind)
              + ", and he would see it win."
            : _names.Patron(duty.Case.LordId) + " lets you know that " + _names.Patron(duty.Case.LordsManId)
              + ", who wears the same badge as you, should win at " + Court(duty.Kind) + ".";

    /// <summary>Where and how the duty is taken up: "Ride there and take it up from the town's menu."</summary>
    private string How(Duty duty) =>
        duty.PlaceId is null
            ? "Find a band in the shire and beat it."
            : "Ride there and take it up from the " + _names.KindOfPlace(duty.PlaceId) + "'s menu.";

    private string Hindrance(DutyEvent dutyEvent)
    {
        string place = dutyEvent.Duty.PlaceId is null ? "" : _names.Settlement(dutyEvent.Duty.PlaceId);

        return dutyEvent.Hindrance switch
        {
            DutyHindrance.Captive => "You were held captive",
            DutyHindrance.Besieged => place + " was under siege",
            DutyHindrance.Raided => place + " was raided",
            _ => place + " was held by your enemies"
        };
    }

    private static string Favour(DutyEvent dutyEvent, string patron) =>
        dutyEvent.FavourAfter is null ? "" : " Your favour with " + patron + " falls to " + dutyEvent.FavourAfter + ".";

    private static string Court(DutyKind kind) =>
        kind == DutyKind.HoldManorCourt ? "the manor court" :
        kind == DutyKind.HoldSessions ? "the sessions" :
        "the county court";
}
