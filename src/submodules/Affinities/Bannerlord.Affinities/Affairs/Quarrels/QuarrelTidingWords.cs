using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// How a quarrel the player had a part in ended, as the map tells it: "You maintain Beaumont at
/// law, and Clinton gives way over the mill at Stoneleigh. Your name for good lordship is now 53."
/// A quarrel between other houses is not told on the map; the talk of the shire hears of it. One
/// over the player's holding says what he got back or lost of the income withheld; a judgement
/// says whether it served as his court.
/// </summary>
public sealed class QuarrelTidingWords
{
    private readonly Names _names;
    private readonly QuarrelWords _quarrelWords;
    private readonly Affinity _affinity;

    public QuarrelTidingWords(Names names, QuarrelWords quarrelWords, Affinity affinity)
    {
        _names = names;
        _quarrelWords = quarrelWords;
        _affinity = affinity;
    }

    /// <summary>The tiding of an outcome, or null when it is nothing the player need be told.</summary>
    public string? Of(QuarrelOutcome outcome, string playerClanId)
    {
        if (outcome.End is not { } end)
        {
            return null;
        }

        Quarrel quarrel = end.Quarrel;
        string first = _names.Patron(quarrel.FirstHouseId);
        string second = _names.Patron(quarrel.SecondHouseId);
        string thing = _quarrelWords.Thing(quarrel);
        bool firstWon = end.WinnerId == quarrel.FirstHouseId;
        string income = _quarrelWords.IncomeTold(end);

        return end.Kind switch
        {
            QuarrelEndKind.Dropped when quarrel.TouchesThePlayer => "The quarrel between " + first + " and " + second + " over " + thing + " is dropped." + income,
            QuarrelEndKind.LoveDay => "At a love-day " + first + " and " + second + " are made friends over " + thing + ". Nobody loses.",
            QuarrelEndKind.Maintained when quarrel.Part == QuarrelPart.HisMan =>
                "You maintain " + first + " at law, and " + (firstWon ? second + " gives way over " : second + " has the better of it over ")
                + thing + "." + Lordship(outcome),
            QuarrelEndKind.Maintained => _names.Patron(_affinity.LordOf(playerClanId)) + " maintains you against " + second + " over " + thing
                                         + (firstWon ? ", and you have your right." : ", but " + second + " has the better of it.")
                                         + income + Favour(outcome, playerClanId),
            QuarrelEndKind.LeftAlone when quarrel.Part == QuarrelPart.HisMan =>
                first + " goes to law without you over " + thing + (firstWon ? ", and wins." : ", and loses.") + Lordship(outcome),
            QuarrelEndKind.LeftAlone => "You let " + second + " have the better of you over " + thing + "." + income + " You lose "
                                        + outcome.RenownLost.ToString("0") + " renown.",
            QuarrelEndKind.Sued => "You sue " + second + " at the sessions over " + thing + (firstWon ? ", and win." : ", and lose.") + income,
            QuarrelEndKind.Judged => "You find for " + _names.Patron(end.WinnerId) + " in the quarrel over " + thing + "." + Douceur(outcome)
                                     + Served(outcome),
            QuarrelEndKind.ByWeight when quarrel.Part == QuarrelPart.HisCourt =>
                "You give no judgement, and the weight of their lords decides the quarrel over " + thing + ": " + _names.Patron(end.WinnerId) + " wins.",
            _ => null
        };
    }

    private static string Lordship(QuarrelOutcome outcome) =>
        outcome.LordshipAfter is null ? "" : " Your name for good lordship is now " + outcome.LordshipAfter + ".";

    private string Favour(QuarrelOutcome outcome, string playerClanId) =>
        outcome.FavourAfter is null ? "" : " Your favour with " + _names.Patron(_affinity.LordOf(playerClanId)) + " is now " + outcome.FavourAfter + ".";

    private static string Served(QuarrelOutcome outcome) =>
        outcome.ServedAs == DutyKind.HoldCountyCourt ? " It served as your county court." :
        outcome.ServedAs == DutyKind.HoldSessions ? " It served as your sessions." :
        outcome.ServedAs == DutyKind.HoldManorCourt ? " It served as your manor court." :
        "";

    private static string Douceur(QuarrelOutcome outcome) =>
        outcome.CaseStakes is { IsSold: true, Douceur: > 0 } stakes ? " The winner pays you " + stakes.Douceur + " denars." : "";
}
