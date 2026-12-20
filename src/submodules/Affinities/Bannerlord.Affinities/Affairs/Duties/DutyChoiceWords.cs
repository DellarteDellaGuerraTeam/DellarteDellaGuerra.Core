using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The ways of doing a duty as the window offers them: each as one line, the act and then, after a
/// colon, what it costs and what it earns (the window shows the act as the choice and the rest in its
/// text and hint); why a way is closed, at length and in brackets; and what the player is told once
/// it is done, every change it made named.
/// </summary>
public sealed class DutyChoiceWords
{
    private readonly Names _names;
    private readonly CaseWords _caseWords;
    private readonly DutyWords _dutyWords;
    private readonly DutyDoneWords _dutyDoneWords;

    public DutyChoiceWords(Names names, CaseWords caseWords, DutyWords dutyWords, DutyDoneWords dutyDoneWords)
    {
        _names = names;
        _caseWords = caseWords;
        _dutyWords = dutyWords;
        _dutyDoneWords = dutyDoneWords;
    }

    public string Title(Office office, Duty duty) => _names.Office(office) + ": " + _dutyWords.Short(duty.Kind);

    /// <summary>The duty and its case; the lord's wish is said only while he still leans in it.</summary>
    public string Text(Office office, Duty duty, bool lordLeans = true) =>
        "Your duty as " + _names.Office(office) + " is to " + _dutyWords.Task(duty, office) + ", "
        + _dutyWords.Before(duty) + "."
        + (duty.Kind == DutyKind.AuditAccounts ? " The accounts are short." : "")
        + (duty.Case is null ? "" : " " + _caseWords.Describe(duty.Case, lordLeans))
        + " What will you do?";

    /// <summary>The way as one line: "Make good the shortfall yourself: ...".</summary>
    public string Label(DutyOption option, Duty duty, string? patronId)
    {
        if (option.Stakes is not null && duty.Case is not null)
        {
            return _caseWords.Judgement(duty.Case, option.Stakes.Value, patronId, option.Perquisites);
        }

        string patron = _names.Patron(patronId);
        string favour = patronId is null ? "" : ", " + Signed(option.PatronFavour) + " favour with " + patron;
        string noFavour = patronId is null ? "" : ", no favour with " + patron;
        string habit = patronId is null ? "" : option.PatronFavour < 0
            ? ", and you will be known to be corrupt in this office: " + option.PatronFavour + " favour with " + patron
            : ", no favour with " + patron + "; take them often and you will be known to be corrupt";
        string folk = Folk(option);

        return option.Choice switch
        {
            DutyChoice.Faithfully => "Gather all the rents due: " + option.Perquisites + " denars" + favour + ".",
            DutyChoice.TakePickings => "Take your pickings from the rolls: " + (option.Perquisites + option.Gain) + " denars" + habit + ".",
            DutyChoice.MakeGood => "Make good the shortfall yourself: you pay " + option.Cost + " denars; " + option.Perquisites
                                   + " denars from the office" + favour + ".",
            DutyChoice.NameTheClerk => "Name the clerk who took it: " + option.Perquisites + " denars" + favour
                                       + (folk.Length == 0 ? "" : "; " + folk + " thinks the less of you") + ".",
            DutyChoice.RemitRents => "Remit the rents of the poor: " + option.Perquisites + " denars" + favour
                                     + (folk.Length == 0 ? "" : "; " + folk + " thinks the better of you") + ".",
            DutyChoice.HandOver when duty.Kind == DutyKind.VictualHousehold =>
                "Hand over " + option.Needs + " measures of food: " + option.Perquisites + " denars" + favour + ".",
            DutyChoice.HandOver =>
                "Leave your " + option.Needs + " least seasoned men: " + option.Perquisites + " denars" + favour + ".",
            DutyChoice.Pay => "Pay for the repair yourself: " + option.Cost + " denars, which go to the works of " + Place(duty) + "; "
                              + option.Perquisites + " denars from the office" + favour + ".",
            DutyChoice.Report => "Report the cost to " + patron + ": the walls are left as they are; " + option.Perquisites + " denars"
                                 + noFavour + ".",
            _ => "Beat a band in the field: " + option.Perquisites + " denars" + favour + "."
        };
    }

    /// <summary>The one of the place the way touches, by name: a notable, or the head of a house.</summary>
    public string Folk(DutyOption option) =>
        option.FolkHeroId is not null ? _names.Hero(option.FolkHeroId) :
        option.FolkClanId is not null ? _names.Patron(option.FolkClanId) :
        "";

    private string Place(Duty duty) => duty.PlaceId is null ? "the place" : _names.Settlement(duty.PlaceId);

    /// <summary>Why a way is closed, or an empty string when it is open.</summary>
    public string Hint(DutyOption option, Duty duty) =>
        option.IsOpen ? "" :
        option.Choice == DutyChoice.Pay ? "The repair costs " + option.Needs + " denars, and you have " + option.Has + "." :
        option.Choice == DutyChoice.MakeGood ? "The shortfall is " + option.Needs + " denars, and you have " + option.Has + "." :
        duty.Kind == DutyKind.VictualHousehold ? "You carry " + option.Has + " measures of food; " + option.Needs + " are asked." :
        "You have " + option.Has + " common soldiers to spare, and " + option.Needs + " are asked. Your companions, the wounded and prisoners are not given.";

    /// <summary>Why a way is closed, short enough to stand in brackets after it: "you carry 0".</summary>
    public string ShortReason(DutyOption option, Duty duty) =>
        option.IsOpen ? "" :
        option.Choice == DutyChoice.Pay || option.Choice == DutyChoice.MakeGood ? "you have " + option.Has + " denars" :
        duty.Kind == DutyKind.VictualHousehold ? "you carry " + option.Has :
        "you have " + option.Has + " to spare";

    public string Done(DutyResult result) => _dutyDoneWords.Of(result);

    public string Refusal(DutyResult result) =>
        result.Kind == DutyResultKind.NoDuty ? "You have no duty of that office to do." :
        result.Kind == DutyResultKind.NoSuchChoice ? "That duty is not done that way." :
        Hint(result.Option!.Value, result.Duty!);

    private static string Signed(int number) => number > 0 ? "+" + number : number.ToString();
}
