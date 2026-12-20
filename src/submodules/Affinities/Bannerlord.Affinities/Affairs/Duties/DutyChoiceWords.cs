using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The ways of doing a duty as the window offers them, each saying what it costs and what it
/// earns; why a way is closed; and what the player is told once it is done.
/// </summary>
public sealed class DutyChoiceWords
{
    private readonly Names _names;
    private readonly CaseWords _caseWords;
    private readonly DutyWords _dutyWords;

    public DutyChoiceWords(Names names, CaseWords caseWords, DutyWords dutyWords)
    {
        _names = names;
        _caseWords = caseWords;
        _dutyWords = dutyWords;
    }

    public string Title(Office office, Duty duty) => _names.Office(office) + ": " + _dutyWords.Short(duty.Kind);

    public string Text(Office office, Duty duty) =>
        "Your duty as " + _names.Office(office) + " is to " + _dutyWords.Task(duty, office) + ", "
        + _dutyWords.Before(duty) + "."
        + (duty.Case is null ? "" : " " + _caseWords.Describe(duty.Case))
        + " What will you do?";

    public string Label(DutyOption option, Duty duty, string? patronId)
    {
        if (option.Stakes is not null && duty.Case is not null)
        {
            return _caseWords.Judgement(duty.Case, option.Stakes.Value, patronId, option.Perquisites);
        }

        string patron = _names.Patron(patronId);
        string favour = patronId is null ? "" : ", +" + option.PatronFavour + " favour with " + patron;
        string noFavour = patronId is null ? "" : ", no favour with " + patron;

        return option.Choice switch
        {
            DutyChoice.Faithfully => "Keep the rolls true: " + option.Perquisites + " denars" + favour + ".",
            DutyChoice.TakePickings => "Take your pickings from the rolls: " + (option.Perquisites + option.Gain) + " denars" + noFavour + ".",
            DutyChoice.HandOver when duty.Kind == DutyKind.VictualHousehold =>
                "Hand over " + option.Needs + " measures of food (you have " + option.Has + "): " + option.Perquisites + " denars" + favour + ".",
            DutyChoice.HandOver =>
                "Leave " + option.Needs + " men (you have " + option.Has + " to spare): " + option.Perquisites + " denars" + favour + ".",
            DutyChoice.Pay => "Pay the " + option.Cost + " denars of the repair yourself: " + option.Perquisites + " denars from the office" + favour + ".",
            DutyChoice.Report => "Report the cost to " + patron + ": " + option.Perquisites + " denars" + noFavour + ".",
            _ => "Beat a band in the field: " + option.Perquisites + " denars" + favour + "."
        };
    }

    /// <summary>Why a way is closed, or an empty string when it is open.</summary>
    public string Hint(DutyOption option, Duty duty) =>
        option.IsOpen ? "" :
        option.Choice == DutyChoice.Pay ? "The repair costs " + option.Needs + " denars, and you have " + option.Has + "." :
        duty.Kind == DutyKind.VictualHousehold ? "You carry " + option.Has + " measures of food; " + option.Needs + " are asked." :
        "You have " + option.Has + " common soldiers to spare, and " + option.Needs + " are asked. Your companions are not given.";

    public string Done(DutyResult result)
    {
        DutyOption option = result.Option!.Value;
        string done = "Your duty as " + _names.Office(result.Office!) + " is done";
        string judged = option.Stakes is null || result.Duty?.Case is null
            ? ""
            : ": you find for " + _caseWords.Party(result.Duty.Case, option.Stakes.Value.WinnerId);
        string paid = option.Cost > 0 ? " You pay " + option.Cost + " denars." : "";
        string received = " You receive " + (option.Perquisites + option.Gain) + " denars.";
        string favour = result.PatronId is null || result.FavourAfter is null
            ? ""
            : " Your favour with " + _names.Patron(result.PatronId) + " is now " + result.FavourAfter + ".";

        return done + judged + "." + paid + received + favour;
    }

    public string Refusal(DutyResult result) =>
        result.Kind == DutyResultKind.NoDuty ? "You have no duty of that office to do." :
        result.Kind == DutyResultKind.NoSuchChoice ? "That duty is not done that way." :
        Hint(result.Option!.Value, result.Duty!);
}
