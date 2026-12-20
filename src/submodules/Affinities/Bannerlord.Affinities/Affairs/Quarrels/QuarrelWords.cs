using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What a messenger says of a quarrel, and each choice with what it costs and what decides it,
/// before the player picks: "Your man Beaumont is at law with Clinton, who wears Willoughby's
/// badge, over the mill at Stoneleigh. He asks your maintenance." and "Willoughby holds the
/// sheriff's place in Warwickshire; the weight is against you." A lord spoken of is "he";
/// whoever shows the words turns it for a lady.
/// </summary>
public sealed class QuarrelWords
{
    private readonly Names _names;
    private readonly QuarrelThingWords _quarrelThingWords;
    private readonly ICalendar _calendar;
    private readonly Affinity _affinity;
    private readonly QuarrelRules _quarrelRules;

    public QuarrelWords(Names names, QuarrelThingWords quarrelThingWords, ICalendar calendar, Affinity affinity, QuarrelRules quarrelRules)
    {
        _names = names;
        _quarrelThingWords = quarrelThingWords;
        _calendar = calendar;
        _affinity = affinity;
        _quarrelRules = quarrelRules;
    }

    public string Thing(Quarrel quarrel) => _quarrelThingWords.Of(quarrel.ThingId, quarrel.PlaceId);

    public string Title(Quarrel quarrel) =>
        quarrel.Part == QuarrelPart.HisMan ? "A messenger from " + _names.Patron(quarrel.FirstHouseId) :
        quarrel.Part == QuarrelPart.HisHolding ? "A neighbour at law with you" :
        "A quarrel brought before you";

    /// <summary>The quarrel as the messenger tells it, with the weight of the law in the shire.</summary>
    public string Text(Quarrel quarrel, QuarrelScales scales, string? benchName)
    {
        string other = _names.Patron(quarrel.SecondHouseId) + Badge(quarrel.SecondHouseId);
        string first = _names.Patron(quarrel.FirstHouseId);
        string until = " It lasts until " + _calendar.Date(quarrel.LapseDay) + " at most.";

        string told = quarrel.Part switch
        {
            QuarrelPart.HisMan => "Your man " + first + " is at law with " + other + ", over " + Thing(quarrel) + ". " + first + " asks your maintenance.",
            QuarrelPart.HisHolding => Capitalised(other) + ", disputes your right to " + Thing(quarrel)
                                      + ". Its rents stop coming to you while the quarrel lasts.",
            _ => first + Badge(quarrel.FirstHouseId) + ", and " + other + ", bring their quarrel over " + Thing(quarrel)
                 + " before you, as " + (benchName ?? "a judge of the shire") + ". The right seems to lie with "
                 + _names.Patron(quarrel.RightWithFirst ? quarrel.FirstHouseId : quarrel.SecondHouseId) + "."
        };

        return told + until + " " + Law(quarrel, scales);
    }

    /// <summary>
    /// Who holds the law of the shire, and which way the weight lies for the first side:
    /// "Willoughby holds the sheriff's place in Warwickshire; the weight is against you."
    /// </summary>
    public string Law(Quarrel quarrel, QuarrelScales scales)
    {
        string shire = _names.Shire(quarrel.ShireId);
        var holders = new List<string>();

        if (scales.SheriffId is not null)
        {
            holders.Add(_names.Patron(scales.SheriffId) + " holds the sheriff's place in " + shire);
        }

        if (scales.JusticeId is not null)
        {
            holders.Add(_names.Patron(scales.JusticeId) + " the justice's");
        }

        string law = holders.Count == 0 ? "The sheriff's and the justice's places in " + shire + " stand empty" : string.Join(", and ", holders);
        string side = quarrel.Part == QuarrelPart.HisCourt ? _names.Patron(quarrel.FirstHouseId) : "you";

        return law + "; " + Leaning(scales.FirstChance, side) + ".";
    }

    public string Choice(Quarrel quarrel, ChoiceStakes stakes, string playerClanId)
    {
        string first = _names.Patron(quarrel.FirstHouseId);
        string other = _names.Patron(quarrel.SecondHouseId);
        string lord = _names.Patron(_affinity.LordOf(playerClanId));
        string otherLord = _names.Patron(_affinity.LordOf(quarrel.SecondHouseId) ?? quarrel.SecondHouseId);

        return stakes.Choice switch
        {
            QuarrelChoice.Maintain => "Maintain " + first + " (" + stakes.Cost + " denars): your weight goes with " + first + "'s, " + Odds(stakes.Chance)
                                      + "; your name for good lordship rises by " + _quarrelRules.MaintainedLordship + ", by "
                                      + (_quarrelRules.MaintainedLordship + _quarrelRules.MaintainedAndWonLordship) + " if " + first + " wins; "
                                      + otherLord + " thinks the less of you",
            QuarrelChoice.LoveDay => "Send them to a love-day (" + stakes.Cost + " denars): they are made friends, and nobody loses",
            QuarrelChoice.LeaveToTheLaw => "Leave " + first + " to the law: " + first + " goes alone, " + Odds(stakes.Chance) + "; your name falls by "
                                           + -_quarrelRules.LeftToTheLawLordship + ", and " + first + " will not forget it",
            QuarrelChoice.AskLord => "Ask " + lord + "'s maintenance (" + stakes.Favour + " favour with " + lord + "): " + lord + "'s weight goes with yours, "
                                     + Odds(stakes.Chance) + ". Speak to him",
            QuarrelChoice.Sue => "Sue at the sessions yourself (" + stakes.Cost + " denars): "
                                 + (stakes.Chance == 0 ? "the law of the shire is in " + otherLord + "'s hands, and you will lose" : "your own weight, " + Odds(stakes.Chance)),
            QuarrelChoice.LetItLie => "Let it lie: " + other + " has the better of it, and you lose the rents of these days and "
                                      + _quarrelRules.LetItLieRenown.ToString("0") + " renown",
            QuarrelChoice.ForFirst or QuarrelChoice.ForSecond => Judgement(quarrel, stakes),
            _ => "Give no judgement: the weight of their lords decides it, " + Odds(stakes.Chance) + " for " + first
        };
    }

    public string Refusal(Quarrel quarrel, QuarrelRefusal refusal, string playerClanId) =>
        refusal == QuarrelRefusal.CannotPay ? "You have not the gold." :
        refusal == QuarrelRefusal.OtherLordDislikesYou ? _names.Patron(_affinity.LordOf(quarrel.SecondHouseId) ?? quarrel.SecondHouseId)
                                                         + " thinks too ill of you to sit at a love-day of your making." :
        refusal == QuarrelRefusal.NoLord ? "You wear no lord's livery." :
        refusal == QuarrelRefusal.TooLittleFavour ? "Your favour with " + _names.Patron(_affinity.LordOf(playerClanId))
                                                    + " is below the " + _quarrelRules.MaintenanceFavour + " the maintenance spends." :
        refusal == QuarrelRefusal.NotYourCourt ? "You no longer hold the sheriff's or the justice's place there." :
        "That quarrel is not yours to answer.";

    private string Judgement(Quarrel quarrel, ChoiceStakes stakes)
    {
        if (stakes.CaseStakes is not { } caseStakes)
        {
            return "Find for one of them";
        }

        string winner = _names.Patron(caseStakes.WinnerId);
        string loser = _names.Patron(caseStakes.LoserId);
        string earns = caseStakes.IsJust ? ", with whom the right lies: favour with your patron" :
            ", against the right: " + winner + " pays you " + caseStakes.Douceur + " denars, and the shire will talk of it";

        return "Find for " + winner + earns + "; " + loser + " thinks the less of you"
               + (caseStakes.LordFavour > 0 ? "; your lord sees his man win" : caseStakes.LordFavour < 0 ? "; your lord sees his man lose" : "");
    }

    /// <summary>"about 7 in 10 to win", "no hope of winning".</summary>
    public string Odds(int? chance) =>
        chance is null ? "" :
        chance.Value <= 0 ? "no hope of winning" :
        "about " + System.Math.Max(1, (int)System.Math.Round(chance.Value / 10f)) + " in 10 to win";

    private string Badge(string houseId)
    {
        string? lordId = _affinity.LordOf(houseId);

        return lordId is null ? ", who wears no lord's badge" : ", who wears " + _names.Patron(lordId) + "'s badge";
    }

    private static string Leaning(int chance, string side) =>
        chance >= 60 ? (side == "you" ? "the weight is with you" : "the weight is with " + side) :
        chance <= 40 ? (side == "you" ? "the weight is against you" : "the weight is against " + side) :
        "the weight is even";

    private static string Capitalised(string text) => char.ToUpperInvariant(text[0]) + text.Substring(1);
}
