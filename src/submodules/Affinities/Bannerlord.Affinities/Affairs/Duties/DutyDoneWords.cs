using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Duties;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the player is told once a duty is done, naming every change the way made: what he handed
/// over or paid, what he received and from whom, each favour that moved and with whom, and who
/// thinks the better or the less of him for it.
/// </summary>
public sealed class DutyDoneWords
{
    private readonly Names _names;
    private readonly CaseWords _caseWords;
    private readonly DutyRules _dutyRules;

    public DutyDoneWords(Names names, CaseWords caseWords, DutyRules dutyRules)
    {
        _names = names;
        _caseWords = caseWords;
        _dutyRules = dutyRules;
    }

    public string Of(DutyResult result)
    {
        DutyOption option = result.Option!.Value;
        CourtCase? courtCase = option.Stakes is null ? null : result.Duty?.Case;
        var sentences = new List<string>
        {
            "Your duty as " + _names.Office(result.Office!) + " is done"
            + (courtCase is null ? "" : ": you find for " + _caseWords.Side(courtCase, option.Stakes!.Value.ForFirst)) + "."
        };

        sentences.AddRange(Given(result, option));
        sentences.Add(Received(option, courtCase));
        sentences.AddRange(Favour(result, option, courtCase));
        sentences.AddRange(Regard(option, courtCase));

        return string.Join(" ", sentences);
    }

    private IEnumerable<string> Given(DutyResult result, DutyOption option)
    {
        string place = result.Duty?.PlaceId is null ? "the place" : _names.Settlement(result.Duty.PlaceId);

        if (option.Choice == DutyChoice.HandOver && result.Duty?.Kind == DutyKind.VictualHousehold)
        {
            yield return "You hand over " + option.Needs + " measures of food to the stores of " + place + ".";
        }
        else if (option.Choice == DutyChoice.HandOver)
        {
            yield return "You leave " + option.Needs + " men in the garrison of " + place + ".";
        }

        if (option.Choice == DutyChoice.Pay)
        {
            yield return "You pay " + option.Cost + " denars toward the works of " + place + ".";
        }
        else if (option.Choice == DutyChoice.MakeGood)
        {
            yield return "You make good the shortfall of " + option.Cost + " denars from your own purse.";
        }
        else if (option.Cost > 0)
        {
            yield return "You pay " + option.Cost + " denars.";
        }
    }

    private string Received(DutyOption option, CourtCase? courtCase)
    {
        int total = option.Perquisites + option.Gain;

        if (option.Gain <= 0)
        {
            return "You receive " + total + " denars.";
        }

        string from =
            option.Choice == DutyChoice.TakePickings ? "in pickings" :
            courtCase is null ? "besides" :
            courtCase.BetweenTenants ? "in kind from " + _caseWords.Side(courtCase, option.Stakes!.Value.ForFirst) :
            "from " + _caseWords.Side(courtCase, option.Stakes!.Value.ForFirst);

        return "You receive " + total + " denars: " + option.Perquisites + " from the office and " + option.Gain + " " + from + ".";
    }

    private IEnumerable<string> Favour(DutyResult result, DutyOption option, CourtCase? courtCase)
    {
        if (result.PatronId is not null)
        {
            string patron = _names.Patron(result.PatronId);
            string after = result.FavourAfter is null ? "" : ", to " + result.FavourAfter;

            yield return option.PatronFavour > 0 ? "Your favour with " + patron + " rises by " + option.PatronFavour + after + "." :
                option.PatronFavour < 0 ? "Your favour with " + patron + " falls by " + -option.PatronFavour + after + "." :
                "Your favour with " + patron + " does not move" + (result.FavourAfter is null ? "" : "; it stands at " + result.FavourAfter) + ".";
        }

        int lordFavour = option.Stakes?.LordFavour ?? 0;

        if (courtCase?.LordId is not null && lordFavour != 0)
        {
            yield return "Your favour with " + _names.Patron(courtCase.LordId) + (lordFavour > 0 ? " rises by " : " falls by ")
                         + System.Math.Abs(lordFavour) + ".";
        }
    }

    private IEnumerable<string> Regard(DutyOption option, CourtCase? courtCase)
    {
        if (option.Stakes is { } stakes && courtCase is not null)
        {
            if (stakes.IsSold && stakes.WinnerId is not null)
            {
                yield return Capitalised(_names.Patron(stakes.WinnerId)) + " thinks the better of you (+" + _dutyRules.RegardWon + ").";
            }

            if (stakes.LoserId is not null)
            {
                yield return Capitalised(_names.Patron(stakes.LoserId)) + " thinks the less of you (" + _dutyRules.RegardLost + ").";
            }
        }

        string folk = option.FolkHeroId is not null ? _names.Hero(option.FolkHeroId) :
            option.FolkClanId is not null ? _names.Patron(option.FolkClanId) : "";

        if (folk.Length > 0 && option.FolkRegard != 0)
        {
            yield return Capitalised(folk) + (option.FolkRegard > 0 ? " thinks the better of you (+" : " thinks the less of you (")
                         + option.FolkRegard + ").";
        }
    }

    private static string Capitalised(string text) => text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text.Substring(1);
}
