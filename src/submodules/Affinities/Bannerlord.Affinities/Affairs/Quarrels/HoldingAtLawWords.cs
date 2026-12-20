using Bannerlord.Affinities.Domain.Quarrels.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// How a manor or office of the player's stands at law, as the Estates and Offices pages tell it:
/// disputed, with its rents or fee withheld while the quarrel lasts; or lost, with another house
/// keeping them until a day. Null when neither.
/// </summary>
public sealed class HoldingAtLawWords
{
    private readonly IContestedHoldings _contestedHoldings;
    private readonly QuarrelThingWords _quarrelThingWords;
    private readonly ICalendar _calendar;
    private readonly Names _names;

    public HoldingAtLawWords(IContestedHoldings contestedHoldings, QuarrelThingWords quarrelThingWords, ICalendar calendar, Names names)
    {
        _contestedHoldings = contestedHoldings;
        _quarrelThingWords = quarrelThingWords;
        _calendar = calendar;
        _names = names;
    }

    /// <summary>"a neighbour disputes it at law, and its rents are withheld while the quarrel lasts", or null.</summary>
    public string? StandingOf(string holdingId)
    {
        string what = _quarrelThingWords.IncomeOf(holdingId);
        string verb = what == "fee" ? "is" : "are";

        if (_contestedHoldings.IsContested(holdingId))
        {
            return "a neighbour disputes it at law, and its " + what + " " + verb + " withheld while the quarrel lasts";
        }

        ForfeitSeason? season = _contestedHoldings.SeasonOf(holdingId);

        return season is null
            ? null
            : "you lost it at law, and its " + what + " " + verb + " withheld until " + _calendar.Date(season.UntilDay) + ": "
              + _names.Patron(season.KeeperId) + " keeps " + (what == "fee" ? "it" : "them") + " till then";
    }

    /// <summary>"withheld" while disputed, "withheld until 3 March" while another house keeps it, or null.</summary>
    public string? Withheld(string holdingId)
    {
        if (_contestedHoldings.IsContested(holdingId))
        {
            return "withheld";
        }

        ForfeitSeason? season = _contestedHoldings.SeasonOf(holdingId);

        return season is null ? null : "withheld until " + _calendar.Date(season.UntilDay);
    }
}
