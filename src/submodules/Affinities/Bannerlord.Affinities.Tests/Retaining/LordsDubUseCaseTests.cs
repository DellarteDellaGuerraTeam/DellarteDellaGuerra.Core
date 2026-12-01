using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.RetainingTests;

public class LordsDubUseCaseTests
{
    private readonly Rig _rig = new();
    private readonly HouseBuilder _houses;

    public LordsDubUseCaseTests()
    {
        _houses = new HouseBuilder(_rig);
        _houses.House("lord", Dignity.Baron);
        _houses.House("esquire", Dignity.Esquire);
        _houses.Retain("esquire", "lord", 2000);
        _rig.VictoryRoll.Save(new SharedVictory("esquire", "lord", 95f));
    }

    [Fact]
    public void Execute_DubsTheEsquireWhoWonABattleAtHisLordsSide()
    {
        IReadOnlyList<Indenture> dubbed = _rig.LordsDub.Execute(null, 100f);

        Assert.Equal("esquire", Assert.Single(dubbed).RetainerClanId);
        Assert.Equal(Dignity.Knight, _rig.DignityRoll.Of("esquire"));
        Assert.Equal(53, _rig.GoodLordship.ScoreOf("lord"));
    }

    [Fact]
    public void Execute_DubsNobody_WhenNoEsquireWonABattleLately()
    {
        IReadOnlyList<Indenture> dubbed = _rig.LordsDub.Execute(null, 200f);

        Assert.Empty(dubbed);
        Assert.Equal(Dignity.Esquire, _rig.DignityRoll.Of("esquire"));
    }

    [Fact]
    public void Execute_DubsTheEsquiresOfEveryLord()
    {
        _houses.House("other-lord", Dignity.Knight);
        _houses.House("second", Dignity.Esquire);
        _houses.Retain("second", "other-lord", 2000);
        _rig.VictoryRoll.Save(new SharedVictory("second", "other-lord", 99f));

        IReadOnlyList<Indenture> dubbed = _rig.LordsDub.Execute(null, 100f);

        Assert.Equal(2, dubbed.Count);
        Assert.Equal(Dignity.Knight, _rig.DignityRoll.Of("second"));
    }

    [Fact]
    public void Execute_LeavesTheRetainersOfTheExemptHouseToItsOwnHand()
    {
        IReadOnlyList<Indenture> dubbed = _rig.LordsDub.Execute("lord", 100f);

        Assert.Empty(dubbed);
        Assert.Equal(Dignity.Esquire, _rig.DignityRoll.Of("esquire"));
        Assert.Null(_rig.GoodLordshipLedger.Find("lord"));
    }

    [Fact]
    public void Execute_DoesNotDubTheExemptHouse()
    {
        IReadOnlyList<Indenture> dubbed = _rig.LordsDub.Execute("esquire", 100f);

        Assert.Empty(dubbed);
        Assert.Equal(Dignity.Esquire, _rig.StandingLadder.RankOf("esquire-head"));
    }

    [Fact]
    public void Execute_DubsAHouseOnce_AndFindsNothingToDoTheWeekAfter()
    {
        _rig.LordsDub.Execute(null, 100f);

        IReadOnlyList<Indenture> dubbed = _rig.LordsDub.Execute(null, 107f);

        Assert.Empty(dubbed);
        Assert.Equal(53, _rig.GoodLordship.ScoreOf("lord"));
    }
}
