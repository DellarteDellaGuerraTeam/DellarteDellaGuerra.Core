using Bannerlord.Affinities.Domain.Duties;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the player is told on the map of his duties: a duty laid, near its day, laid again because
/// something hindered it, neglected, and the office lost for neglect. A lord is spoken of as "he";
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
                                  + _dutyWords.Stakes(dutyEvent.Office, dutyEvent.PatronId),
            DutyEventKind.Warned => _dutyRules.WarningDaysBefore + " days remain to " + task + ", your duty as " + office + ".",
            DutyEventKind.Hindered => Hindrance(dutyEvent) + ", so your duty as " + office + " is laid on you again: " + task
                                      + ", " + _dutyWords.Before(dutyEvent.Duty) + ".",
            DutyEventKind.Neglected => "You did not " + task + ", and your duty as " + office + " has lapsed."
                                       + Favour(dutyEvent, patron)
                                       + " Leave the next one undone and you will be turned out of the office.",
            _ => "You did not " + task + ". " + (dutyEvent.PatronId is null ? "You are" : patron + " has")
                 + " turned you out of the office of " + office + " for neglect." + Favour(dutyEvent, patron)
        };
    }

    /// <summary>"Beauchamp lets you know that Beaumont, who wears the same badge as you, should win at the county court."</summary>
    public string LordLeans(Duty duty) =>
        duty.Case?.LordsManId is null
            ? ""
            : _names.Patron(duty.Case.LordId) + " lets you know that " + _names.Patron(duty.Case.LordsManId)
              + ", who wears the same badge as you, should win at " + Court(duty.Kind) + ".";

    private string Hindrance(DutyEvent dutyEvent)
    {
        string place = dutyEvent.Duty.PlaceId is null ? "" : _names.Settlement(dutyEvent.Duty.PlaceId);

        return dutyEvent.Hindrance switch
        {
            DutyHindrance.Captive => "You were held captive",
            DutyHindrance.Besieged => place + " was under siege",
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
