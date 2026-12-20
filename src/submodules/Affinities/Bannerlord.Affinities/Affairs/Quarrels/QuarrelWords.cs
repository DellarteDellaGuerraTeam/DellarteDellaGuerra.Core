using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What a messenger says of a quarrel, and each choice with what it costs and what decides it,
/// before the player picks: "Your man Beaumont is at law with Clinton, who wears Willoughby's
/// badge, over the mill at Stoneleigh. Beaumont asks your maintenance." and "Willoughby holds the
/// sheriff's place in Warwickshire; the weight is with Clinton." Lords and houses are named, never
/// "he" or "she", so the words fit a lady as well as a lord.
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

    /// <summary>
    /// The quarrel as the messenger tells it, with the weight of the law in the shire: over the
    /// player's holding, what is withheld so far and what becomes of it; before his bench, whether
    /// judging it serves as the court of his office that is due.
    /// </summary>
    public string Text(Quarrel quarrel, QuarrelScales scales, string? benchName, int withheld = 0, DutyKind? servesAs = null, string? playerClanId = null)
    {
        string other = _names.Patron(quarrel.SecondHouseId) + Badge(quarrel.SecondHouseId);
        string first = _names.Patron(quarrel.FirstHouseId);
        string until = " It lasts until " + _calendar.Date(quarrel.LapseDay) + " at most.";

        string told = quarrel.Part switch
        {
            QuarrelPart.HisMan => "Your man " + first + " is at law with " + other + ", over " + Thing(quarrel) + ". " + first + " asks your maintenance.",
            QuarrelPart.HisHolding => Capitalised(other) + ", disputes your right to " + Thing(quarrel) + ". " + Withheld(quarrel, withheld),
            _ => first + Badge(quarrel.FirstHouseId) + ", and " + other + ", bring their quarrel over " + Thing(quarrel)
                 + " before you, as " + (benchName ?? "a judge of the shire") + ". The right seems to lie with "
                 + _names.Patron(quarrel.RightWithFirst ? quarrel.FirstHouseId : quarrel.SecondHouseId) + ". " + Serves(servesAs)
        };

        return told + until + " " + Law(quarrel, scales, playerClanId);
    }

    /// <summary>
    /// Who holds the law of the shire, and to whose side the weight leans, by house:
    /// "Willoughby holds the sheriff's place in Warwickshire; the weight is with Clinton." The
    /// player is "you" only as the holder of a place, or when his own house or his man is the side
    /// the weight leans to; a quarrel he is no party to never speaks of him.
    /// </summary>
    public string Law(Quarrel quarrel, QuarrelScales scales, string? playerClanId = null)
    {
        string shire = _names.Shire(quarrel.ShireId);
        var holders = new List<string>();

        if (scales.SheriffId is not null)
        {
            holders.Add(scales.SheriffId == playerClanId
                ? "You hold the sheriff's place in " + shire
                : _names.Patron(scales.SheriffId) + " holds the sheriff's place in " + shire);
        }

        if (scales.JusticeId is not null)
        {
            holders.Add(scales.JusticeId == playerClanId ? "you the justice's" : _names.Patron(scales.JusticeId) + " the justice's");
        }

        string law = holders.Count == 0 ? "The sheriff's and the justice's places in " + shire + " stand empty" : string.Join(", and ", holders);

        return law + "; " + Leaning(quarrel, scales.FirstChance) + ".";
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
            QuarrelChoice.LoveDay => "Send them to a love-day (" + stakes.Cost + " denars): half of what maintaining costs; they are made friends "
                                     + "and nobody loses, but " + first + " takes it as half a loaf, and your name for good lordship "
                                     + "neither rises nor falls",
            QuarrelChoice.LeaveToTheLaw => "Leave " + first + " to the law: " + first + " goes alone, " + Odds(stakes.Chance) + "; your name falls by "
                                           + -_quarrelRules.LeftToTheLawLordship + ", and " + first + " will not forget it",
            QuarrelChoice.AskLord => "Ask " + lord + "'s maintenance (" + stakes.Favour + " favour with " + lord + "): " + lord + "'s weight goes with yours, "
                                     + Odds(stakes.Chance) + ". Ride to " + lord + " and ask in person",
            QuarrelChoice.Sue => "Sue at the sessions yourself (" + stakes.Cost + " denars): the weight of your own house and offices "
                                 + "against " + otherLord + "'s, " + Odds(stakes.Chance),
            QuarrelChoice.LetItLie => "Let it lie: " + other + " has the better of it, what was withheld is forfeit, " + other
                                      + " keeps the " + _quarrelThingWords.IncomeOf(quarrel.HoldingId) + " a further season, and you lose "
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
        refusal == QuarrelRefusal.LordCaptive ? _names.Patron(_affinity.LordOf(playerClanId)) + " is held a prisoner, and can maintain nobody." :
        refusal == QuarrelRefusal.TooLittleFavour ? "Your favour with " + _names.Patron(_affinity.LordOf(playerClanId))
                                                    + " is below the " + _quarrelRules.MaintenanceFavour + " the maintenance spends." :
        refusal == QuarrelRefusal.NotYourCourt ? "You no longer hold the sheriff's or the justice's place there." :
        "That quarrel is not yours to answer.";

    /// <summary>Why a choice is closed, in a few words for brackets after it: "not gold enough".</summary>
    public string ShortRefusal(Quarrel quarrel, QuarrelRefusal refusal) =>
        refusal == QuarrelRefusal.CannotPay ? "not gold enough" :
        refusal == QuarrelRefusal.OtherLordDislikesYou ? _names.Patron(_affinity.LordOf(quarrel.SecondHouseId) ?? quarrel.SecondHouseId) + " will not come" :
        refusal == QuarrelRefusal.NoLord ? "you wear no livery" :
        refusal == QuarrelRefusal.LordCaptive ? "your lord is a prisoner" :
        refusal == QuarrelRefusal.TooLittleFavour ? "too little favour" :
        refusal == QuarrelRefusal.NotYourCourt ? "no longer your court" :
        "not yours to answer";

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
               + (caseStakes.LordFavour > 0 ? "; your lord sees a man of the livery win" :
                   caseStakes.LordFavour < 0 ? "; your lord sees a man of the livery lose" : "");
    }

    /// <summary>
    /// What became of the income withheld from the player's holding, as the end of the quarrel tells
    /// it; empty when the quarrel was not over his holding.
    /// </summary>
    public string IncomeTold(QuarrelEnd end)
    {
        if (end.Income is not { } income)
        {
            return "";
        }

        string what = _quarrelThingWords.IncomeOf(end.Quarrel.HoldingId);

        if (income.Forfeit)
        {
            return " The " + income.Withheld + " denars withheld are forfeit, and " + _names.Patron(end.Quarrel.SecondHouseId)
                   + " keeps the " + what + " until " + _calendar.Date(income.KeptUntil ?? 0f) + ".";
        }

        string again = what + (what == "fee" ? " comes" : " come") + " to you again.";

        return income.Withheld > 0 ? " The " + income.Withheld + " denars withheld are paid to you, and the " + again : " The " + again;
    }

    private string Withheld(Quarrel quarrel, int withheld)
    {
        string what = _quarrelThingWords.IncomeOf(quarrel.HoldingId);
        string other = _names.Patron(quarrel.SecondHouseId);

        return "Its " + what + " " + (what == "fee" ? "is" : "are") + " withheld while the quarrel lasts: " + withheld
               + " denars so far. Win, and what was withheld is paid to you; lose, let it lie or leave it unanswered, and it is "
               + "forfeit, and " + other + " keeps the " + what + " a further " + _quarrelRules.ForfeitSeasonDays.ToString("0") + " days.";
    }

    private static string Serves(DutyKind? servesAs) =>
        servesAs == DutyKind.HoldCountyCourt ? "This will serve as your county court." :
        servesAs == DutyKind.HoldSessions ? "This will serve as your sessions." :
        servesAs == DutyKind.HoldManorCourt ? "This will serve as your manor court." :
        "It earns you nothing but their regard.";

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

    // The first side is the player's own only when it is his man or his holding at law.
    private string Leaning(Quarrel quarrel, int chance)
    {
        if (chance > 40 && chance < 60)
        {
            return "the weight is even";
        }

        bool firstFavoured = chance >= 60;
        bool playersSide = firstFavoured && (quarrel.Part is QuarrelPart.HisMan or QuarrelPart.HisHolding);

        return playersSide ? "the weight is with you" : "the weight is with " + _names.Patron(firstFavoured ? quarrel.FirstHouseId : quarrel.SecondHouseId);
    }

    private static string Capitalised(string text) => char.ToUpperInvariant(text[0]) + text.Substring(1);
}
