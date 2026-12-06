using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class GoodLordshipAffairsTests
{
    private const string HowANameRises =
        " A name rises with battles and wars won, a seat taken, a word kept and your own men rewarded.";

    private readonly Rig _rig = new();
    private readonly GoodLordshipAffairs _goodLordshipAffairs;

    public GoodLordshipAffairsTests()
    {
        var campaignLookup = new CampaignLookup();
        var names = new Names(campaignLookup, _rig.ShireMap, new PlaceNames());
        _goodLordshipAffairs = new GoodLordshipAffairs(
            campaignLookup, _rig.World, _rig.Suitors, _rig.GoodLordship, _rig.DignityRoll, _rig.RetainingRules, names);
        ArrangeRealm("baron", Dignity.Baron);
    }

    [Fact]
    public void WhyNoSuitorsOf_SaysWhereTheNameStandsAndTheNameThatWouldWinAHouse_WhenOnlyALordsBetterNameKeepsItAway()
    {
        ArrangeRealm("old-lord", Dignity.Earl);
        ArrangeRealm("gentleman", Dignity.Gentleman);
        new HouseBuilder(_rig).Retain("gentleman", "old-lord");
        _rig.GoodLordshipLedger.Set("old-lord", 52);

        string why = _goodLordshipAffairs.WhyNoSuitorsOf("baron");

        Assert.Equal(
            "Your name for good lordship stands at 50: a house that serves a lord would leave him for you at 62."
            + HowANameRises,
            why);
    }

    [Fact]
    public void WhyNoSuitorsOf_SaysWhereTheNameStandsAndHowANameRises_WhenNoNameWouldWinAHouseToday()
    {
        _rig.GoodLordshipLedger.Set("baron", 57);

        string why = _goodLordshipAffairs.WhyNoSuitorsOf("baron");

        Assert.Equal(
            "No house of lesser degree in your realm would take your fee today. Your name for good lordship stands at 57."
            + HowANameRises,
            why);
    }

    [Fact]
    public void WhyNoSuitorsOf_StillGivesTheNearerReasonFirst_WhenTheNameIsBelowTwentyFive()
    {
        _rig.GoodLordshipLedger.Set("baron", 24);

        string why = _goodLordshipAffairs.WhyNoSuitorsOf("baron");

        Assert.Equal(
            "Your name for good lordship stands at 24. No house takes the fee of a lord whose name is below 25.", why);
    }

    [Fact]
    public void WhyNoSuitorsOf_NamesTheHouseAndWhatWouldMendIt_WhenOneHouseThinksTooIllOfHim()
    {
        ArrangeRealm("percy", Dignity.Gentleman);
        _rig.World.Relations[("percy", "baron")] = -1;

        string why = _goodLordshipAffairs.WhyNoSuitorsOf("baron");

        Assert.Equal("percy thinks too ill of you: their head's relation with you must rise to 0 or more.", why);
    }

    [Fact]
    public void WhyNoSuitorsOf_NamesThreeHousesAndCountsTheRest_WhenMoreThanThreeThinkTooIllOfHim()
    {
        foreach (string clanId in new[] { "percy", "neville", "grey", "stanley", "talbot" })
        {
            ArrangeRealm(clanId, Dignity.Gentleman);
            _rig.World.Relations[(clanId, "baron")] = -1;
        }

        string why = _goodLordshipAffairs.WhyNoSuitorsOf("baron");

        Assert.Equal(
            "percy, neville, grey and 2 more think too ill of you: their heads' relation with you must rise to 0 or more.",
            why);
    }

    [Fact]
    public void WhyNoSuitorsOf_SaysWhoMayRetainAndNothingOfHisName_WhenNoHouseOfHisRealmStandsBelowAnEsquire()
    {
        ArrangeRealm("esquire", Dignity.Esquire);
        ArrangeRealm("percy", Dignity.Knight);

        string why = _goodLordshipAffairs.WhyNoSuitorsOf("esquire");

        Assert.Equal(
            "A lord retains gentle houses of lesser degree than his own, and no house of your realm stands below "
            + "an esquire's. A knight may retain an esquire's house.",
            why);
    }

    [Fact]
    public void WhyNoSuitorsOf_SaysWhoMayRetain_ToAGentleman()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);

        string why = _goodLordshipAffairs.WhyNoSuitorsOf("gentleman");

        Assert.Equal(
            "A lord retains gentle houses of lesser degree than his own, and no house of your realm stands below "
            + "a gentleman's. A knight may retain an esquire's house.",
            why);
    }

    [Fact]
    public void WhyNoSuitorsOf_GivesAnEsquireTheUsualReason_WhenAGentlemansHouseOfHisRealmStandsBelowHim()
    {
        ArrangeRealm("esquire", Dignity.Esquire);
        ArrangeRealm("percy", Dignity.Gentleman);
        _rig.World.Relations[("percy", "esquire")] = -1;

        string why = _goodLordshipAffairs.WhyNoSuitorsOf("esquire");

        Assert.Equal("percy thinks too ill of you: their head's relation with you must rise to 0 or more.", why);
    }

    [Fact]
    public void NameForGoodLordshipOf_SaysWhatMovesTheName_ForAHouseThatCanRetain()
    {
        Assert.Equal(
            "Houses weigh it before they take your fee." + HowANameRises
            + " It falls with battles lost, captivity, a broken word, an office taken back and fees unpaid.",
            _goodLordshipAffairs.NameForGoodLordshipOf("baron"));
    }

    [Fact]
    public void NameForGoodLordshipOf_IsNull_ForAHouseThatCouldRetainNobody()
    {
        ArrangeRealm("gentleman", Dignity.Gentleman);

        Assert.Null(_goodLordshipAffairs.NameForGoodLordshipOf("gentleman"));
    }

    private void ArrangeRealm(string clanId, Dignity dignity)
    {
        new HouseBuilder(_rig).House(clanId, dignity);
        _rig.World.RealmByClan[clanId] = "realm";
    }
}
