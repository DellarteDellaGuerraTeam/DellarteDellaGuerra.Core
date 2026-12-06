using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class GiveWordUseCaseTests
{
    private readonly Rig _rig = new();

    public GiveWordUseCaseTests()
    {
        var houses = new HouseBuilder(_rig);
        houses.House("patron", Dignity.Baron);
        houses.House("knight", Dignity.Knight);
        houses.Retain("knight", "patron");
        _rig.World.AddFeud("patron", new Feud("war-1", "enemy"));
        _rig.World.PromisableBaronies[("patron", "enemy")] = "barony-1";
    }

    [Fact]
    public void Execute_SavesAnOpenPromiseForTheHeadOfTheHouse_WhenTheLordGivesHisWord()
    {
        GiveWordResult result = _rig.GiveWord.Execute("patron", "knight", 12f);

        Assert.Equal(GiveWordResult.Given, result);
        Assert.Equal(
            new Promise("war-1:knight-head", "patron", "knight-head", "knight", "barony-1", "war-1", 12f),
            Assert.Single(_rig.Promises.GetAll()));
    }

    [Fact]
    public void Execute_AsksNoFavourOfTheHouse_WhenTheLordGivesHisWord()
    {
        GiveWordResult result = _rig.GiveWord.Execute("patron", "knight", 12f);

        Assert.Equal(GiveWordResult.Given, result);
        Assert.Equal(0, _rig.Favour.FavourWith("knight-head", "patron"));
    }

    [Fact]
    public void Execute_LeavesTheLordsGoodLordshipAsItWas_WhenHeGivesHisWord()
    {
        _rig.GiveWord.Execute("patron", "knight", 12f);

        Assert.Null(_rig.GoodLordshipLedger.Find("patron"));
    }

    [Fact]
    public void Execute_RefusesAsNotAtWar_WhenTheLordLeadsNoPrivateWar()
    {
        _rig.World.Feuds.Clear();

        GiveWordResult result = _rig.GiveWord.Execute("patron", "knight", 12f);

        Assert.Equal(GiveWordResult.NotAtWar, result);
        Assert.Empty(_rig.Promises.GetAll());
    }

    [Fact]
    public void Execute_RefusesAsNotRetained_WhenTheHouseServesNobody()
    {
        _rig.Indentures.Remove("knight");

        GiveWordResult result = _rig.GiveWord.Execute("patron", "knight", 12f);

        Assert.Equal(GiveWordResult.NotRetained, result);
        Assert.Empty(_rig.Promises.GetAll());
    }

    [Fact]
    public void Execute_RefusesAsNotRetained_WhenTheHouseWearsAnotherLordsLivery()
    {
        new HouseBuilder(_rig).Retain("knight", "other-lord");

        GiveWordResult result = _rig.GiveWord.Execute("patron", "knight", 12f);

        Assert.Equal(GiveWordResult.NotRetained, result);
    }

    [Theory]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Esquire)]
    [InlineData(Dignity.Baron)]
    [InlineData(Dignity.Earl)]
    public void Execute_RefusesAsNotAKnightsHouse_WhenTheHouseIsOfAnotherDegree(Dignity dignity)
    {
        var houses = new HouseBuilder(_rig);
        houses.House("other", dignity);
        houses.Retain("other", "patron");

        GiveWordResult result = _rig.GiveWord.Execute("patron", "other", 12f);

        Assert.Equal(GiveWordResult.NotAKnightsHouse, result);
        Assert.Empty(_rig.Promises.GetAll());
    }

    [Fact]
    public void Execute_RefusesAsAlreadyPromised_WhenTheHeadHoldsAnOpenPromise()
    {
        _rig.Promises.Save(new Promise("war-9:knight-head", "other-lord", "knight-head", "knight", "barony-9", "war-9", 3f));

        GiveWordResult result = _rig.GiveWord.Execute("patron", "knight", 12f);

        Assert.Equal(GiveWordResult.AlreadyPromised, result);
        Assert.Single(_rig.Promises.GetAll());
    }

    [Theory]
    [InlineData(PromiseStatus.Kept)]
    [InlineData(PromiseStatus.Broken)]
    [InlineData(PromiseStatus.Void)]
    public void Execute_GivesTheWord_WhenTheHeadsEarlierPromiseIsSettled(PromiseStatus status)
    {
        _rig.Promises.Save(
            new Promise("war-9:knight-head", "other-lord", "knight-head", "knight", "barony-9", "war-9", 3f, status));

        GiveWordResult result = _rig.GiveWord.Execute("patron", "knight", 12f);

        Assert.Equal(GiveWordResult.Given, result);
    }

    [Fact]
    public void Execute_RefusesAsNothingToPromise_WhenTheEnemyHoldsNoBaronyHeCouldAward()
    {
        _rig.World.PromisableBaronies.Clear();

        GiveWordResult result = _rig.GiveWord.Execute("patron", "knight", 12f);

        Assert.Equal(GiveWordResult.NothingToPromise, result);
        Assert.Empty(_rig.Promises.GetAll());
    }

    [Fact]
    public void Execute_RefusesAsNothingToPromise_WhenTheBaronyIsPromisedToAnotherHouseOnThisWar()
    {
        ArrangeSecondKnight();
        _rig.GiveWord.Execute("patron", "knight", 12f);

        GiveWordResult result = _rig.GiveWord.Execute("patron", "second", 13f);

        Assert.Equal(GiveWordResult.NothingToPromise, result);
        Assert.Equal("knight", Assert.Single(_rig.Promises.GetAll()).ClanId);
    }

    [Fact]
    public void Execute_PromisesTheBaronyToAnotherHouse_WhenTheFirstWordWasTakenBack()
    {
        ArrangeSecondKnight();
        _rig.GiveWord.Execute("patron", "knight", 12f);
        _rig.BreakWord.Execute("patron", "knight");

        GiveWordResult result = _rig.GiveWord.Execute("patron", "second", 13f);

        Assert.Equal(GiveWordResult.Given, result);
        Assert.Contains(
            _rig.Promises.GetAll(),
            promise => promise.ClanId == "second" && promise.Status == PromiseStatus.Open && promise.TitleId == "barony-1");
    }

    [Fact]
    public void Refusal_IsNull_WhenTheLordCouldGiveTheHouseHisWord()
    {
        GiveWordResult? refusal = _rig.GiveWord.Refusal("patron", "knight");

        Assert.Null(refusal);
    }

    [Fact]
    public void Execute_RefusesAsNoHead_WhenTheHouseHasNoHeadToHoldTheWord()
    {
        _rig.World.HeadByClan.Remove("knight");

        GiveWordResult result = _rig.GiveWord.Execute("patron", "knight", 12f);

        Assert.Equal(GiveWordResult.NoHead, result);
        Assert.Empty(_rig.Promises.GetAll());
    }

    [Fact]
    public void BaronyToPromise_IsTheBaronyOfTheEnemyTheLordCouldAward()
    {
        string? titleId = _rig.GiveWord.BaronyToPromise("patron");

        Assert.Equal("barony-1", titleId);
    }

    [Fact]
    public void BaronyToPromise_IsNull_WhenTheLordLeadsNoPrivateWar()
    {
        _rig.World.Feuds.Clear();

        string? titleId = _rig.GiveWord.BaronyToPromise("patron");

        Assert.Null(titleId);
    }

    [Fact]
    public void BaronyToPromise_IsNull_WhenTheLordsWordForItStands()
    {
        _rig.GiveWord.Execute("patron", "knight", 12f);

        string? titleId = _rig.GiveWord.BaronyToPromise("patron");

        Assert.Null(titleId);
    }

    [Fact]
    public void BaronyToPromise_IsTheBaronyStill_WhenItWasPromisedOnAnEarlierWar()
    {
        _rig.Promises.Save(new Promise("war-0:old-head", "patron", "old-head", "old", "barony-1", "war-0", 1f));

        string? titleId = _rig.GiveWord.BaronyToPromise("patron");

        Assert.Equal("barony-1", titleId);
    }

    [Fact]
    public void Execute_RefusesAsWordBroken_WhenTheLordTookBackHisWordToTheHouseOnThisWar()
    {
        _rig.GiveWord.Execute("patron", "knight", 12f);
        _rig.BreakWord.Execute("patron", "knight");

        GiveWordResult result = _rig.GiveWord.Execute("patron", "knight", 13f);

        Assert.Equal(GiveWordResult.WordBroken, result);
        Assert.Equal(PromiseStatus.Broken, Assert.Single(_rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_GivesTheWord_WhenTheLordBrokeHisWordToTheHeadOnAnEarlierWar()
    {
        _rig.Promises.Save(new Promise(
            "war-0:knight-head", "patron", "knight-head", "knight", "barony-0", "war-0", 1f, PromiseStatus.Broken));

        GiveWordResult result = _rig.GiveWord.Execute("patron", "knight", 12f);

        Assert.Equal(GiveWordResult.Given, result);
    }

    [Fact]
    public void HasPromisedHisBarony_IsTrue_WhenHisWordForTheEnemysBaronyStands()
    {
        _rig.GiveWord.Execute("patron", "knight", 12f);

        bool promised = _rig.GiveWord.HasPromisedHisBarony("patron");

        Assert.True(promised);
    }

    [Fact]
    public void HasPromisedHisBarony_IsFalse_WhenTheEnemyHoldsNoBaronyHeCouldAward()
    {
        _rig.World.PromisableBaronies.Clear();

        bool promised = _rig.GiveWord.HasPromisedHisBarony("patron");

        Assert.False(promised);
    }

    [Fact]
    public void HasPromisedHisBarony_IsFalse_WhenTheBaronyIsStillHisToPromise()
    {
        bool promised = _rig.GiveWord.HasPromisedHisBarony("patron");

        Assert.False(promised);
    }

    [Fact]
    public void HasPromisedHisBarony_IsFalse_WhenTheLordLeadsNoPrivateWar()
    {
        _rig.GiveWord.Execute("patron", "knight", 12f);
        _rig.World.Feuds.Clear();

        bool promised = _rig.GiveWord.HasPromisedHisBarony("patron");

        Assert.False(promised);
    }

    [Fact]
    public void BaronyToPromise_IsNull_WhenTheEnemysBaronyLiesInAnotherRealm()
    {
        _rig.World.SeatHolders["barony-1"] = "enemy";
        _rig.World.RealmByClan["patron"] = "scotland";
        _rig.World.RealmByClan["enemy"] = "england";

        Assert.Null(_rig.GiveWord.BaronyToPromise("patron"));
        Assert.Equal(GiveWordResult.NothingToPromise, _rig.GiveWord.Execute("patron", "knight", 3f));
        Assert.Empty(_rig.Promises.GetAll());
    }

    [Fact]
    public void Execute_GivesTheWordOnTheSecondWar_WhenTheFirstEnemyHoldsNoBarony()
    {
        _rig.World.Feuds.Clear();
        _rig.World.AddFeud("patron", new Feud("war-1", "kennedy")).AddFeud("patron", new Feud("war-2", "enemy"));

        GiveWordResult result = _rig.GiveWord.Execute("patron", "knight", 12f);

        Assert.Equal(GiveWordResult.Given, result);
        Assert.Equal(
            new Promise("war-2:knight-head", "patron", "knight-head", "knight", "barony-1", "war-2", 12f),
            Assert.Single(_rig.Promises.GetAll()));
    }

    [Fact]
    public void BaronyToPromise_IsTheNextWarsBarony_WhenTheFirstWarsBaronyIsPromised()
    {
        _rig.World.AddFeud("patron", new Feud("war-2", "maxwell"));
        _rig.World.PromisableBaronies[("patron", "maxwell")] = "barony-2";
        _rig.GiveWord.Execute("patron", "knight", 12f);

        string? titleId = _rig.GiveWord.BaronyToPromise("patron");

        Assert.Equal("barony-2", titleId);
    }

    private void ArrangeSecondKnight()
    {
        var houses = new HouseBuilder(_rig);
        houses.House("second", Dignity.Knight);
        houses.Retain("second", "patron");
    }
}
