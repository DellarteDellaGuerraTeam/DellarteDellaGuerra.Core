using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class ReviewAffinitiesUseCaseTests
{
    [Fact]
    public void Execute_EndsTheIndenture_WhenTheLordsScoreIsTwentyFour()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.GoodLordshipLedger.Set("lord", 24);

        var ended = rig.ReviewAffinities.Execute(null).NameSunk;

        Assert.Equal("retainer", Assert.Single(ended).RetainerClanId);
        Assert.Null(rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_KeepsTheIndenture_WhenTheLordsScoreIsTwentyFive()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.GoodLordshipLedger.Set("lord", 25);

        var ended = rig.ReviewAffinities.Execute(null).NameSunk;

        Assert.Empty(ended);
        Assert.Equal("lord", rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_KeepsTheIndenture_WhenTheLordHasNeverBeenJudged()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");

        var ended = rig.ReviewAffinities.Execute(null).NameSunk;

        Assert.Empty(ended);
    }

    [Fact]
    public void Execute_EndsEveryIndentureOfALordWhoHasFallen_AndNoOthers()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("one", "fallen");
        houses.Retain("two", "fallen");
        houses.Retain("three", "good");
        rig.GoodLordshipLedger.Set("fallen", 10);

        var ended = rig.ReviewAffinities.Execute(null).NameSunk;

        Assert.Equal(new[] { "one", "two" }, ended.Select(indenture => indenture.RetainerClanId).OrderBy(id => id));
        Assert.Equal("good", rig.Affinity.LordOf("three"));
    }

    [Fact]
    public void Execute_LeavesTheExemptHouseBound_WhenItsLordHasFallen()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.Retain("player", "fallen");
        houses.Retain("other", "fallen");
        rig.GoodLordshipLedger.Set("fallen", 0);

        var ended = rig.ReviewAffinities.Execute("player").NameSunk;

        Assert.Equal("other", Assert.Single(ended).RetainerClanId);
        Assert.Equal("fallen", rig.Affinity.LordOf("player"));
    }

    [Fact]
    public void Execute_ReturnsNothing_WhenNobodyIsRetained()
    {
        var rig = new Rig();

        var ended = rig.ReviewAffinities.Execute(null).NameSunk;

        Assert.Empty(ended);
    }

    [Fact]
    public void Execute_JudgesNobody_WhenARetainerLeaves()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.GoodLordshipLedger.Set("lord", 10);

        rig.ReviewAffinities.Execute(null);

        Assert.Equal(10, rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_GivesBackTheOfficesTheLordGave_WhenARetainerLeavesHim()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.GoodLordshipLedger.Set("lord", 24);
        rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "retainer", "lord"));
        rig.Offices.Save(new Office("s", OfficeKind.Sheriff, "essex", "essex", "retainer", "crown"));

        rig.ReviewAffinities.Execute(null);

        Assert.Equal("s", Assert.Single(rig.Offices.HeldBy("retainer")).Id);
    }

    [Fact]
    public void Execute_LeavesTheOfficesAlone_WhenTheRetainerStays()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.GoodLordshipLedger.Set("lord", 25);
        rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "retainer", "lord"));

        rig.ReviewAffinities.Execute(null);

        Assert.Equal("a", Assert.Single(rig.Offices.HeldBy("retainer")).Id);
    }

    [Fact]
    public void Execute_KeepsTheIndenture_WhenTheFallenLordsWordOfABaronyStands()
    {
        var rig = new Rig();
        ArrangePromisedRetainer(rig, PromiseStatus.Open);
        rig.GoodLordshipLedger.Set("lord", 0);

        var ended = rig.ReviewAffinities.Execute(null).NameSunk;

        Assert.Empty(ended);
        Assert.Equal("lord", rig.Affinity.LordOf("retainer"));
    }

    [Theory]
    [InlineData(PromiseStatus.Kept)]
    [InlineData(PromiseStatus.Broken)]
    [InlineData(PromiseStatus.Void)]
    public void Execute_EndsTheIndenture_WhenTheFallenLordsWordIsSettled(PromiseStatus status)
    {
        var rig = new Rig();
        ArrangePromisedRetainer(rig, status);
        rig.GoodLordshipLedger.Set("lord", 0);

        var ended = rig.ReviewAffinities.Execute(null).NameSunk;

        Assert.Equal("retainer", Assert.Single(ended).RetainerClanId);
    }

    [Fact]
    public void Execute_EndsTheIndenture_WhenTheLordIsOfAnotherRealmThanHisRetainer()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "york", "lancaster");

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Equal("retainer", Assert.Single(review.RealmParted).RetainerClanId);
        Assert.Empty(review.NameSunk);
        Assert.Null(rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_EndsTheIndenture_WhenTheLordOfARetainerWithARealmHasNoRealm()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "york", null);

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Equal("retainer", Assert.Single(review.RealmParted).RetainerClanId);
    }

    [Fact]
    public void Execute_KeepsTheIndenture_WhenTheRetainerHasNoRealm_ThoughHisLordHasOne()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, null, "york");

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Empty(review.RealmParted);
        Assert.Equal("lord", rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_KeepsTheIndenture_WhenLordAndRetainerAreOfOneRealm()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "york", "york");

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Empty(review.RealmParted);
        Assert.Equal("lord", rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_JudgesNobody_WhenARetainerLeavesALordOfAnotherRealm()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "york", "lancaster");

        rig.ReviewAffinities.Execute(null);

        Assert.Null(rig.GoodLordshipLedger.Find("lord"));
    }

    [Fact]
    public void Execute_GivesBackTheOfficesTheLordGave_WhenARetainerLeavesALordOfAnotherRealm()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "york", "lancaster");
        rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "retainer", "lord"));
        rig.Offices.Save(new Office("s", OfficeKind.Sheriff, "essex", "essex", "retainer", "crown"));

        rig.ReviewAffinities.Execute(null);

        Assert.Equal("s", Assert.Single(rig.Offices.HeldBy("retainer")).Id);
    }

    [Fact]
    public void Execute_EndsTheIndentureOfTheHouseThatJudgesItsOwnLord_WhenItsLordIsOfAnotherRealm()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "york", "lancaster");

        AffinityReview review = rig.ReviewAffinities.Execute("retainer");

        Assert.Equal("retainer", Assert.Single(review.RealmParted).RetainerClanId);
        Assert.Null(rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_EndsTheIndentureAcrossRealms_ThoughTheLordsWordOfABaronyStands()
    {
        var rig = new Rig();
        ArrangePromisedRetainer(rig, PromiseStatus.Open);
        rig.World.RealmByClan["retainer"] = "york";
        rig.World.RealmByClan["lord"] = "lancaster";

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Equal("retainer", Assert.Single(review.RealmParted).RetainerClanId);
        Assert.Equal(PromiseStatus.Open, Assert.Single(rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_ReportsTheRealmOnly_WhenTheLordOfAnotherRealmHasAlsoLostHisName()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "york", "lancaster");
        rig.GoodLordshipLedger.Set("lord", 0);

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Single(review.RealmParted);
        Assert.Empty(review.NameSunk);
    }

    [Fact]
    public void Execute_EndsTheIndenture_WhenTheRetainerStandsAboveHisLord()
    {
        var rig = new Rig();
        ArrangeRetainerOfDegrees(rig, Dignity.Baron, Dignity.Knight);

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Equal("retainer", Assert.Single(review.Outgrown).RetainerClanId);
        Assert.Empty(review.NameSunk);
        Assert.Empty(review.RealmParted);
        Assert.Null(rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_KeepsTheIndenture_WhenTheRetainerIsOfHisLordsOwnDegree()
    {
        var rig = new Rig();
        ArrangeRetainerOfDegrees(rig, Dignity.Baron, Dignity.Baron);

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Empty(review.Outgrown);
        Assert.Equal("lord", rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_JudgesNobody_WhenARetainerOutgrowsHisLord()
    {
        var rig = new Rig();
        ArrangeRetainerOfDegrees(rig, Dignity.Baron, Dignity.Knight);

        rig.ReviewAffinities.Execute(null);

        Assert.Null(rig.GoodLordshipLedger.Find("lord"));
        Assert.Null(rig.GoodLordshipLedger.Find("retainer"));
    }

    [Fact]
    public void Execute_GivesBackTheOfficesTheLordGave_WhenARetainerOutgrowsHisLord()
    {
        var rig = new Rig();
        ArrangeRetainerOfDegrees(rig, Dignity.Baron, Dignity.Knight);
        rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "retainer", "lord"));
        rig.Offices.Save(new Office("s", OfficeKind.Sheriff, "essex", "essex", "retainer", "crown"));

        rig.ReviewAffinities.Execute(null);

        Assert.Equal("s", Assert.Single(rig.Offices.HeldBy("retainer")).Id);
    }

    [Fact]
    public void Execute_EndsTheIndentureOfTheHouseThatJudgesItsOwnLord_WhenItStandsAboveItsLord()
    {
        var rig = new Rig();
        ArrangeRetainerOfDegrees(rig, Dignity.Baron, Dignity.Knight);

        AffinityReview review = rig.ReviewAffinities.Execute("retainer");

        Assert.Equal("retainer", Assert.Single(review.Outgrown).RetainerClanId);
        Assert.Null(rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_EndsTheIndentureOfAHouseThatRulesARealm_UnderALordWhoDoesNot()
    {
        var rig = new Rig();
        ArrangeRetainerOfDegrees(rig, Dignity.Knight, Dignity.Knight);
        rig.World.Sovereigns.Add("retainer");
        var underTheRulersPeerage = new ReviewAffinitiesUseCase(
            rig.Indentures, rig.World, rig.World, rig.World,
            new DignityRoll(rig.Standings, rig.World, new SovereignPeerage(rig.World, rig.World)),
            rig.GoodLordship, rig.RetainingRules, rig.OfficeRegister, rig.PromiseBond);

        AffinityReview review = underTheRulersPeerage.Execute("retainer");

        Assert.Equal("retainer", Assert.Single(review.Outgrown).RetainerClanId);
    }

    [Fact]
    public void Execute_EndsTheIndenture_WhenTheRetainersHouseIsNoMore()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.World.FallenHouses.Add("retainer");

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Equal("retainer", Assert.Single(review.HouseGone).RetainerClanId);
        Assert.Empty(rig.Indentures.GetAll());
    }

    [Fact]
    public void Execute_EndsTheIndenture_WhenTheLordsHouseIsNoMore()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.World.FallenHouses.Add("lord");

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Equal("lord", Assert.Single(review.HouseGone).LordClanId);
        Assert.Null(rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_EndsTheIndentureOfTheHouseThatJudgesItsOwnLord_WhenItsLordsHouseIsNoMore()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("player", "lord");
        rig.World.FallenHouses.Add("lord");

        AffinityReview review = rig.ReviewAffinities.Execute("player");

        Assert.Equal("player", Assert.Single(review.HouseGone).RetainerClanId);
    }

    [Fact]
    public void Execute_JudgesNobody_WhenAHouseIsNoMore()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.World.FallenHouses.Add("retainer");

        rig.ReviewAffinities.Execute(null);

        Assert.Null(rig.GoodLordshipLedger.Find("lord"));
        Assert.Null(rig.GoodLordshipLedger.Find("retainer"));
    }

    [Fact]
    public void Execute_GivesBackTheOfficesOfTheLordsGift_WhenTheLordsHouseIsNoMore()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.Offices.Save(new Office("o", OfficeKind.Bailiff, "v1", "essex", "retainer", "lord"));
        rig.World.FallenHouses.Add("lord");

        rig.ReviewAffinities.Execute(null);

        Assert.Null(rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_CountsAHouseThatIsNoMoreOnce_WhenItsLordIsAlsoOfAnotherRealm()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "york", "lancaster");
        rig.World.FallenHouses.Add("retainer");

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Single(review.HouseGone);
        Assert.Empty(review.RealmParted);
    }

    [Fact]
    public void Execute_EndsTheIndenture_WhenTheTwoHousesAreAtWar_ThoughTheRetainerHasNoRealm()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, null, "york");
        rig.World.Wars.Add(("retainer", "lord"));

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Equal("retainer", Assert.Single(review.Hostile).RetainerClanId);
        Assert.Null(rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_KeepsTheIndenture_WhenTheTwoHousesAreNotAtWar()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "york", "york");
        rig.World.Wars.Add(("retainer", "somebody-else"));

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Empty(review.Hostile);
        Assert.Equal("lord", rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_EndsTheIndentureOfTheHouseThatJudgesItsOwnLord_WhenTheyAreAtWar()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("player", "lord");
        rig.World.Wars.Add(("lord", "player"));

        AffinityReview review = rig.ReviewAffinities.Execute("player");

        Assert.Equal("player", Assert.Single(review.Hostile).RetainerClanId);
        Assert.Null(rig.Affinity.LordOf("player"));
    }

    [Fact]
    public void Execute_CountsAnEnemyOnce_WhenHisLordIsAlsoOfAnotherRealm()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "york", "lancaster");
        rig.World.Wars.Add(("retainer", "lord"));

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Single(review.Hostile);
        Assert.Empty(review.RealmParted);
    }

    [Fact]
    public void Execute_GivesBackTheOfficesOfTheLordsGift_WhenTheTwoHousesAreAtWar()
    {
        var rig = new Rig();
        new HouseBuilder(rig).Retain("retainer", "lord");
        rig.Offices.Save(new Office("o", OfficeKind.Bailiff, "v1", "essex", "retainer", "lord"));
        rig.World.Wars.Add(("retainer", "lord"));

        rig.ReviewAffinities.Execute(null);

        Assert.Null(rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_EndsTheIndentureOfARetainerAboveHisLord_ThoughTheLordsWordOfABaronyStands()
    {
        var rig = new Rig();
        ArrangeRetainerOfDegrees(rig, Dignity.Baron, Dignity.Knight);
        rig.Promises.Save(new Promise("war-1:retainer-head", "lord", "retainer-head", "retainer", "barony-1", "war-1", 5f));

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Equal("retainer", Assert.Single(review.Outgrown).RetainerClanId);
        Assert.Equal(PromiseStatus.Open, Assert.Single(rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_KeepsTheIndenture_WhenTheRetainerOnlyServesAnotherRealmForPay()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "lancaster", "york");
        rig.World.Mercenaries.Add("retainer");

        AffinityReview review = rig.ReviewAffinities.Execute("retainer");

        Assert.Empty(review.RealmParted);
        Assert.Equal("lord", rig.Affinity.LordOf("retainer"));
    }

    [Fact]
    public void Execute_LeavesTheOfficesOfTheLordsGift_WhenTheRetainerOnlyServesAnotherRealmForPay()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "lancaster", "york");
        rig.World.Mercenaries.Add("retainer");
        rig.Offices.Save(new Office("a", OfficeKind.Bailiff, "v1", "essex", "retainer", "lord"));

        rig.ReviewAffinities.Execute("retainer");

        Assert.Equal("a", Assert.Single(rig.Offices.HeldBy("retainer")).Id);
    }

    [Fact]
    public void Execute_KeepsTheIndenture_WhenTheLordServesHisRetainersRealmForPay()
    {
        var rig = new Rig();
        ArrangeRetainerOfRealms(rig, "york", "york");
        rig.World.Mercenaries.Add("lord");

        AffinityReview review = rig.ReviewAffinities.Execute(null);

        Assert.Empty(review.RealmParted);
        Assert.Equal("lord", rig.Affinity.LordOf("retainer"));
    }

    private static void ArrangeRetainerOfDegrees(Rig rig, Dignity retainerDegree, Dignity lordDegree)
    {
        var houses = new HouseBuilder(rig);
        houses.House("retainer", retainerDegree);
        houses.House("lord", lordDegree);
        houses.Retain("retainer", "lord");
    }

    private static void ArrangeRetainerOfRealms(Rig rig, string? retainerRealmId, string? lordRealmId)
    {
        new HouseBuilder(rig).Retain("retainer", "lord");

        if (retainerRealmId is not null)
        {
            rig.World.RealmByClan["retainer"] = retainerRealmId;
        }

        if (lordRealmId is not null)
        {
            rig.World.RealmByClan["lord"] = lordRealmId;
        }
    }

    private static void ArrangePromisedRetainer(Rig rig, PromiseStatus status)
    {
        var houses = new HouseBuilder(rig);
        houses.House("retainer", Dignity.Knight);
        houses.Retain("retainer", "lord");
        rig.Promises.Save(
            new Promise("war-1:retainer-head", "lord", "retainer-head", "retainer", "barony-1", "war-1", 5f, status));
    }

    [Fact]
    public void Execute_KeepsHisRetainersAndEndsHisOwnIndentureAsOutgrown_WhenASoldierWhoRoseStaysSwornToTheRealm()
    {
        var rig = new Rig();
        var houses = new HouseBuilder(rig);
        houses.House("player", Dignity.Duke);
        houses.House("neville", Dignity.Earl);
        houses.House("beaumont", Dignity.Knight);
        houses.House("clinton", Dignity.Knight);
        houses.Retain("player", "neville");
        houses.Retain("beaumont", "player");
        houses.Retain("clinton", "player");

        foreach (string clanId in new[] { "player", "neville", "beaumont", "clinton" })
        {
            rig.World.RealmByClan[clanId] = "lancaster";
        }

        AffinityReview review = rig.ReviewAffinities.Execute("player");

        Assert.Empty(review.RealmParted);
        Assert.Equal("player", Assert.Single(review.Outgrown).RetainerClanId);
        Assert.Equal("player", rig.Affinity.LordOf("beaumont"));
        Assert.Equal("player", rig.Affinity.LordOf("clinton"));
    }
}
