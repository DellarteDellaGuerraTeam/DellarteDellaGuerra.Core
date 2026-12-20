using System.Collections.Generic;
using System.Linq;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Whose land a settlement is, as a headman or a townsman knows it. Lord is the lay lord, or null;
/// See is the see when the land is the Church's. ManorHolders is null for a town or castle, which
/// has no manors, and otherwise names the holders, three at most and the rest counted, or is
/// empty. Officer is the office of the place by name; its Holder null when it stands empty, and
/// then Patron is whose gift it is. Sheriff is null when the shire's place stands empty. Yours is
/// what the player holds there himself, worded. The player's own house is never named to his
/// face: LordIsYou, OfficerIsYou and SheriffIsYou say he is the one, and ManorHolders names only
/// the other houses.
/// </summary>
public record LandFacts(
    string Place,
    string? Lord,
    string? See,
    string? ManorHolders,
    string? Officer,
    string? OfficerHolder,
    string? OfficerPatron,
    string? ShireName,
    string? Sheriff,
    IReadOnlyList<string> Yours,
    bool LordIsYou = false,
    bool OfficerIsYou = false,
    bool SheriffIsYou = false,
    bool YouHoldAManor = false);

/// <summary>The answer to "Whose land is this?": what the player holds there first, then the lord, the manors, the officer of the place and the sheriff.</summary>
public sealed class LandWords
{
    public string Answer(LandFacts facts)
    {
        var sentences = new List<string>(facts.Yours.Select(yours => "You hold " + yours + " here yourself."))
        {
            Lord(facts)
        };

        if (facts.ManorHolders is not null)
        {
            sentences.Add(
                facts.ManorHolders.Length > 0 ? (facts.YouHoldAManor ? "Its other manors are held by " : "Its manors are held by ") + facts.ManorHolders + "." :
                facts.YouHoldAManor ? "No other house holds a manor here." :
                "Its manors are in nobody's hands.");
        }

        if (facts.Officer is not null && !facts.OfficerIsYou)
        {
            sentences.Add(facts.OfficerHolder is not null
                ? facts.OfficerHolder + " is " + facts.Officer + "."
                : "There is no " + facts.Officer + " now; the place is " + (facts.OfficerPatron ?? "nobody") + "'s to give.");
        }

        if (facts.ShireName is not null)
        {
            sentences.Add(
                facts.SheriffIsYou ? "You are the sheriff of " + facts.ShireName + "." :
                facts.Sheriff is not null ? "The sheriff of " + facts.ShireName + " is " + facts.Sheriff + "." :
                "The sheriff's place of " + facts.ShireName + " stands empty.");
        }

        return string.Join(" ", sentences);
    }

    private static string Lord(LandFacts facts) =>
        facts.See is not null ? facts.Place + " is church land, " + facts.See + "'s." :
        facts.LordIsYou ? facts.Place + " is your own land." :
        facts.Lord is not null ? facts.Place + " is " + facts.Lord + "'s land." :
        facts.Place + " has no lord now.";
}
