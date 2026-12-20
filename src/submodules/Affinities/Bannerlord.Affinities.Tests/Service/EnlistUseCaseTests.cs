using Xunit;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.ServiceTests;

public class EnlistUseCaseTests
{
    [Fact]
    public void Execute_ReturnsEnlistedAndSavesTheEnlistment_WhenTheHeroJoinsALordsCompany()
    {
        Rig rig = TwoHouses();

        EnlistResult result = rig.Enlist.Execute("hero", "lord", "lord-house", 15f);

        Assert.Equal(EnlistResult.Enlisted, result);
        Assert.Equal(new Enlistment("hero", "lord", "lord-house", 15f, 15f, 0), rig.Enlistments.Find("hero"));
    }

    [Fact]
    public void Execute_ReturnsEnlisted_WhenTheHeroBelongsToNoHouse()
    {
        var rig = new Rig();
        rig.World.AddHouse("lord-house", "lord");

        EnlistResult result = rig.Enlist.Execute("wanderer", "lord", "lord-house", 15f);

        Assert.Equal(EnlistResult.Enlisted, result);
    }

    [Fact]
    public void Execute_ReturnsEnlisted_WhenTheTwoHousesAreAtPeace()
    {
        Rig rig = TwoHouses();
        rig.World.SetAtWar("hero-house", "lord-house");
        rig.World.SetAtPeace("hero-house", "lord-house");

        EnlistResult result = rig.Enlist.Execute("hero", "lord", "lord-house", 15f);

        Assert.Equal(EnlistResult.Enlisted, result);
    }

    [Theory]
    [InlineData(Dignity.Commoner)]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Esquire)]
    [InlineData(Dignity.Knight)]
    public void Execute_ReturnsEnlisted_WhenTheHeroIsBelowBaron(Dignity rank)
    {
        Rig rig = TwoHouses();
        rig.StandingLadder.Place("hero", rank, 1f);

        EnlistResult result = rig.Enlist.Execute("hero", "lord", "lord-house", 15f);

        Assert.Equal(EnlistResult.Enlisted, result);
    }

    [Theory]
    [InlineData(Dignity.Baron)]
    [InlineData(Dignity.Earl)]
    [InlineData(Dignity.Duke)]
    [InlineData(Dignity.King)]
    public void Execute_ReturnsTooGreatAndSavesNothing_WhenTheHeroIsABaronOrHigher(Dignity rank)
    {
        Rig rig = TwoHouses();
        rig.StandingLadder.Place("hero", rank, 1f);

        EnlistResult result = rig.Enlist.Execute("hero", "lord", "lord-house", 15f);

        Assert.Equal(EnlistResult.TooGreat, result);
        Assert.Null(rig.Enlistments.Find("hero"));
    }

    [Fact]
    public void Execute_ReturnsAlreadyEnlistedAndKeepsTheFirstEnlistment_WhenTheHeroServesAnotherLord()
    {
        Rig rig = TwoHouses();
        rig.Enlist.Execute("hero", "lord", "lord-house", 15f);

        EnlistResult result = rig.Enlist.Execute("hero", "other-lord", "other-house", 40f);

        Assert.Equal(EnlistResult.AlreadyEnlisted, result);
        Assert.Equal("lord-house", rig.Enlistments.Find("hero")!.LordClanId);
        Assert.Equal(15f, rig.Enlistments.Find("hero")!.SinceDay);
    }

    [Fact]
    public void Execute_ReturnsOwnHouseAndSavesNothing_WhenTheLordIsOfTheHerosOwnHouse()
    {
        Rig rig = TwoHouses();

        EnlistResult result = rig.Enlist.Execute("hero", "head", "hero-house", 15f);

        Assert.Equal(EnlistResult.OwnHouse, result);
        Assert.Null(rig.Enlistments.Find("hero"));
    }

    [Theory]
    [InlineData("hero-house", "lord-house")]
    [InlineData("lord-house", "hero-house")]
    public void Execute_ReturnsHostileAndSavesNothing_WhenTheHousesAreAtWarEitherWay(string warrior, string enemy)
    {
        Rig rig = TwoHouses();
        rig.World.SetAtWar(warrior, enemy);

        EnlistResult result = rig.Enlist.Execute("hero", "lord", "lord-house", 15f);

        Assert.Equal(EnlistResult.Hostile, result);
        Assert.Null(rig.Enlistments.Find("hero"));
    }

    [Fact]
    public void Execute_ReturnsAlreadyEnlisted_BeforeAnyOtherCheck_WhenTheHeroIsEnlistedAndAlsoTooGreat()
    {
        Rig rig = TwoHouses();
        rig.Enlist.Execute("hero", "lord", "lord-house", 15f);
        rig.StandingLadder.Place("hero", Dignity.Baron, 20f);

        EnlistResult result = rig.Enlist.Execute("hero", "lord", "lord-house", 25f);

        Assert.Equal(EnlistResult.AlreadyEnlisted, result);
    }

    [Fact]
    public void Execute_ReturnsOwnHouse_BeforeTooGreat_WhenABaronOffersToServeHisOwnHouse()
    {
        Rig rig = TwoHouses();
        rig.StandingLadder.Place("hero", Dignity.Baron, 1f);

        EnlistResult result = rig.Enlist.Execute("hero", "head", "hero-house", 15f);

        Assert.Equal(EnlistResult.OwnHouse, result);
    }

    [Fact]
    public void Execute_ReturnsHostile_BeforeTooGreat_WhenABaronOffersToServeAnEnemy()
    {
        Rig rig = TwoHouses();
        rig.StandingLadder.Place("hero", Dignity.Baron, 1f);
        rig.World.SetAtWar("hero-house", "lord-house");

        EnlistResult result = rig.Enlist.Execute("hero", "lord", "lord-house", 15f);

        Assert.Equal(EnlistResult.Hostile, result);
    }

    [Fact]
    public void Execute_ReturnsNoCompanyAndSavesNothing_WhenTheLordKeepsNoCompany()
    {
        Rig rig = TwoHouses();
        rig.World.LordsWithoutCompany.Add("lord");

        EnlistResult result = rig.Enlist.Execute("hero", "lord", "lord-house", 15f);

        Assert.Equal(EnlistResult.NoCompany, result);
        Assert.Null(rig.Enlistments.Find("hero"));
    }

    [Fact]
    public void Execute_ReturnsEnlisted_WhenAnotherLordKeepsNoCompany()
    {
        Rig rig = TwoHouses();
        rig.World.LordsWithoutCompany.Add("other-lord");

        EnlistResult result = rig.Enlist.Execute("hero", "lord", "lord-house", 15f);

        Assert.Equal(EnlistResult.Enlisted, result);
    }

    [Fact]
    public void Execute_ReturnsTooGreat_BeforeNoCompany_WhenABaronOffersToServeALordWithoutCompany()
    {
        Rig rig = TwoHouses();
        rig.StandingLadder.Place("hero", Dignity.Baron, 1f);
        rig.World.LordsWithoutCompany.Add("lord");

        EnlistResult result = rig.Enlist.Execute("hero", "lord", "lord-house", 15f);

        Assert.Equal(EnlistResult.TooGreat, result);
    }

    [Fact]
    public void Execute_ReturnsHostile_BeforeNoCompany_WhenTheHousesAreAtWar()
    {
        Rig rig = TwoHouses();
        rig.World.SetAtWar("hero-house", "lord-house");
        rig.World.LordsWithoutCompany.Add("lord");

        EnlistResult result = rig.Enlist.Execute("hero", "lord", "lord-house", 15f);

        Assert.Equal(EnlistResult.Hostile, result);
    }

    [Fact]
    public void Execute_ReturnsOwnHouse_BeforeNoCompany_WhenTheLordIsOfTheHerosOwnHouse()
    {
        Rig rig = TwoHouses();
        rig.World.LordsWithoutCompany.Add("head");

        EnlistResult result = rig.Enlist.Execute("hero", "head", "hero-house", 15f);

        Assert.Equal(EnlistResult.OwnHouse, result);
    }

    [Fact]
    public void Execute_ReturnsAlreadyEnlisted_BeforeNoCompany_WhenTheHeroServesAnotherLord()
    {
        Rig rig = TwoHouses();
        rig.Enlist.Execute("hero", "lord", "lord-house", 15f);
        rig.World.LordsWithoutCompany.Add("other-lord");

        EnlistResult result = rig.Enlist.Execute("hero", "other-lord", "other-house", 40f);

        Assert.Equal(EnlistResult.AlreadyEnlisted, result);
    }

    [Fact]
    public void Refusal_IsEnlisted_AndSavesNothing_WhenNothingBarsTheHero()
    {
        Rig rig = TwoHouses();

        Assert.Equal(EnlistResult.Enlisted, rig.Enlist.Refusal("hero", "lord", "lord-house"));
        Assert.Null(rig.Enlistments.Find("hero"));
    }

    [Fact]
    public void Refusal_GivesTheSameBarAsExecute_WhenTheLordKeepsNoCompany()
    {
        Rig rig = TwoHouses();
        rig.World.LordsWithoutCompany.Add("lord");

        Assert.Equal(EnlistResult.NoCompany, rig.Enlist.Refusal("hero", "lord", "lord-house"));
        Assert.Equal(EnlistResult.NoCompany, rig.Enlist.Execute("hero", "lord", "lord-house", 15f));
    }

    private static Rig TwoHouses()
    {
        var rig = new Rig();
        rig.World.AddHouse("hero-house", "head");
        rig.World.ClanByHero["hero"] = "hero-house";
        rig.World.AddHouse("lord-house", "lord");

        return rig;
    }
}
