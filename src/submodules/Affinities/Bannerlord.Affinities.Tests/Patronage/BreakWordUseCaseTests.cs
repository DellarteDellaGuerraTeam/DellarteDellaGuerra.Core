using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class BreakWordUseCaseTests
{
    private readonly Rig _rig = new();

    public BreakWordUseCaseTests()
    {
        var houses = new HouseBuilder(_rig);
        houses.House("patron", Dignity.Baron);
        houses.House("knight", Dignity.Knight);
        houses.Retain("knight", "patron");
        _rig.Promises.Save(new Promise("war-1:knight-head", "patron", "knight-head", "knight", "barony-1", "war-1", 5f));
    }

    [Fact]
    public void Execute_BreaksThePromise_WhenTheLordTakesBackHisWord()
    {
        BreakWordResult result = _rig.BreakWord.Execute("patron", "knight");

        Assert.Equal(BreakWordResult.Broken, result);
        Assert.Equal(PromiseStatus.Broken, Assert.Single(_rig.Promises.GetAll()).Status);
    }

    [Fact]
    public void Execute_LeavesTheHouseAClaimToTheBarony_WhenTheLordTakesBackHisWord()
    {
        _rig.BreakWord.Execute("patron", "knight");

        Assert.Equal(("barony-1", "knight", "knight-head"), Assert.Single(_rig.World.PromiseClaims));
        Assert.Empty(_rig.World.Grants);
    }

    [Fact]
    public void Execute_LowersTheLordsGoodLordshipByFifteen_WhenHeTakesBackHisWord()
    {
        _rig.BreakWord.Execute("patron", "knight");

        Assert.Equal(35, _rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_RefusesAsNoWordGiven_WhenTheLordPromisedTheHouseNothing()
    {
        new HouseBuilder(_rig).House("other", Dignity.Knight);

        BreakWordResult result = _rig.BreakWord.Execute("patron", "other");

        Assert.Equal(BreakWordResult.NoWordGiven, result);
        Assert.Equal(PromiseStatus.Open, Assert.Single(_rig.Promises.GetAll()).Status);
        Assert.Empty(_rig.World.PromiseClaims);
        Assert.Equal(50, _rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_RefusesAsNoWordGiven_WhenThePromiseIsAnotherLords()
    {
        BreakWordResult result = _rig.BreakWord.Execute("other-lord", "knight");

        Assert.Equal(BreakWordResult.NoWordGiven, result);
        Assert.Equal(PromiseStatus.Open, Assert.Single(_rig.Promises.GetAll()).Status);
    }

    [Theory]
    [InlineData(PromiseStatus.Kept)]
    [InlineData(PromiseStatus.Broken)]
    [InlineData(PromiseStatus.Void)]
    public void Execute_RefusesAsNoWordGiven_WhenThePromiseIsSettledAlready(PromiseStatus status)
    {
        _rig.Promises.Save(
            new Promise("war-1:knight-head", "patron", "knight-head", "knight", "barony-1", "war-1", 5f, status));

        BreakWordResult result = _rig.BreakWord.Execute("patron", "knight");

        Assert.Equal(BreakWordResult.NoWordGiven, result);
        Assert.Empty(_rig.World.PromiseClaims);
        Assert.Equal(50, _rig.GoodLordship.ScoreOf("patron"));
    }

    [Fact]
    public void Execute_FreesTheHouseToLeave_WhenTheLordTakesBackHisWord()
    {
        _rig.GoodLordshipLedger.Set("patron", 39);

        _rig.BreakWord.Execute("patron", "knight");
        var ended = _rig.ReviewAffinities.Execute(null).NameSunk;

        Assert.Equal("knight", Assert.Single(ended).RetainerClanId);
        Assert.Null(_rig.Affinity.LordOf("knight"));
    }
}
