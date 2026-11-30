using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class ReRateFeesUseCaseTests
{
    private readonly Rig _rig = new();
    private readonly HouseBuilder _houses;

    public ReRateFeesUseCaseTests()
    {
        _houses = new HouseBuilder(_rig);
        _houses.House("lord", Dignity.Earl);
        _houses.House("knight", Dignity.Knight);
        _rig.Indentures.Save(new Indenture("knight", "lord", 3500, 6f));
    }

    [Fact]
    public void Execute_RaisesTheFeeToABarons_WhenAKnightsHouseHasBecomeABaronsHouse()
    {
        _rig.StandingLadder.Place("knight-head", Dignity.Baron, 20f);

        IReadOnlyList<Indenture> reRated = _rig.ReRateFees.Execute();

        Assert.Equal(new Indenture("knight", "lord", 5000, 6f), Assert.Single(reRated));
        Assert.Equal(new Indenture("knight", "lord", 5000, 6f), _rig.Indentures.FindByRetainer("knight"));
    }

    [Fact]
    public void Execute_LowersTheFee_WhenTheHouseHasFallenInDegree()
    {
        _rig.StandingLadder.Place("knight-head", Dignity.Esquire, 20f);

        IReadOnlyList<Indenture> reRated = _rig.ReRateFees.Execute();

        Assert.Equal(2000, Assert.Single(reRated).AnnualFee);
        Assert.Equal(2000, _rig.Indentures.FindByRetainer("knight")!.AnnualFee);
    }

    [Fact]
    public void Execute_LeavesTheIndentureAlone_WhenItsFeeIsTheFeeOfTheHousesDegree()
    {
        IReadOnlyList<Indenture> reRated = _rig.ReRateFees.Execute();

        Assert.Empty(reRated);
        Assert.Equal(new Indenture("knight", "lord", 3500, 6f), _rig.Indentures.FindByRetainer("knight"));
    }

    [Fact]
    public void Execute_ReRatesTheRetainersOfEveryLord()
    {
        _houses.House("other-lord", Dignity.Earl);
        _houses.House("gentleman", Dignity.Gentleman);
        _houses.Retain("gentleman", "other-lord", 3500);
        _rig.StandingLadder.Place("knight-head", Dignity.Baron, 20f);

        IReadOnlyList<Indenture> reRated = _rig.ReRateFees.Execute();

        Assert.Equal(2, reRated.Count);
        Assert.Equal(5000, _rig.Indentures.FindByRetainer("knight")!.AnnualFee);
        Assert.Equal(1000, _rig.Indentures.FindByRetainer("gentleman")!.AnnualFee);
    }

    [Fact]
    public void Execute_ReRatesAHouseOnce_AndFindsNothingToDoTheWeekAfter()
    {
        _rig.StandingLadder.Place("knight-head", Dignity.Baron, 20f);
        _rig.ReRateFees.Execute();

        IReadOnlyList<Indenture> reRated = _rig.ReRateFees.Execute();

        Assert.Empty(reRated);
    }

    [Fact]
    public void Execute_GivesAKnightABaronsFee_WhenHisLordsKeptPromiseMadeHimABaron()
    {
        _rig.Promises.Save(new Promise("war-1:knight-head", "lord", "knight-head", "knight", "barony-1", "war-1", 5f));
        _rig.SettlePromises.Execute("war-1", new[] { "lord" }, 30f, "lord");

        IReadOnlyList<Indenture> reRated = _rig.ReRateFees.Execute();

        Assert.Equal(new Indenture("knight", "lord", 5000, 6f), Assert.Single(reRated));
    }
}
