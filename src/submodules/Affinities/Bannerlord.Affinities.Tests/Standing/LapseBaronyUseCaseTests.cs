using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.StandingTests;

public class LapseBaronyUseCaseTests
{
    private readonly Rig _rig = new();
    private readonly LapseBaronyUseCase _lapseBarony;

    public LapseBaronyUseCaseTests()
    {
        _rig.World.AddHouse("house", "hero");
        _lapseBarony = new LapseBaronyUseCase(_rig.Standings, _rig.World, _rig.World, _rig.StandingLadder);
    }

    [Fact]
    public void Execute_MakesABaronAKnightAgain_WhenHisHouseHoldsNoTitle()
    {
        _rig.StandingLadder.Place("hero", Dignity.Baron, 1f);

        IReadOnlyList<string> lowered = _lapseBarony.Execute(20f);

        Assert.Equal("hero", Assert.Single(lowered));
        Assert.Equal(Dignity.Knight, _rig.StandingLadder.RankOf("hero"));
        Assert.Equal(20f, _rig.Standings.Find("hero")!.SinceDay);
    }

    [Fact]
    public void Execute_LeavesABaron_WhileHisHouseHoldsATitle()
    {
        _rig.StandingLadder.Place("hero", Dignity.Baron, 1f);
        _rig.World.PeerageByClan["house"] = Dignity.Baron;

        IReadOnlyList<string> lowered = _lapseBarony.Execute(20f);

        Assert.Empty(lowered);
        Assert.Equal(Dignity.Baron, _rig.StandingLadder.RankOf("hero"));
    }

    [Theory]
    [InlineData(Dignity.Commoner)]
    [InlineData(Dignity.Gentleman)]
    [InlineData(Dignity.Esquire)]
    [InlineData(Dignity.Knight)]
    public void Execute_LeavesTheLowerRungsAlone_WhenTheHouseHoldsNoTitle(Dignity rank)
    {
        _rig.StandingLadder.Place("hero", rank, 1f);

        _lapseBarony.Execute(20f);

        Assert.Equal(rank, _rig.StandingLadder.RankOf("hero"));
        Assert.Equal(1f, _rig.Standings.Find("hero")!.SinceDay);
    }

    [Fact]
    public void Execute_LowersARankAboveBaronToo_WhenTheHouseHoldsNoTitle()
    {
        _rig.StandingLadder.Place("hero", Dignity.Earl, 1f);

        _lapseBarony.Execute(20f);

        Assert.Equal(Dignity.Knight, _rig.StandingLadder.RankOf("hero"));
    }

    [Fact]
    public void Execute_LeavesABaronOfNoHouseAsHeIs()
    {
        _rig.StandingLadder.Place("wanderer", Dignity.Baron, 1f);

        IReadOnlyList<string> lowered = _lapseBarony.Execute(20f);

        Assert.Empty(lowered);
        Assert.Equal(Dignity.Baron, _rig.StandingLadder.RankOf("wanderer"));
    }

    [Fact]
    public void Execute_ProclaimsNothing_WhenABaronyLapses()
    {
        _rig.StandingLadder.Place("hero", Dignity.Baron, 1f);

        _lapseBarony.Execute(20f);

        Assert.Empty(_rig.World.Proclamations);
    }

    [Fact]
    public void Execute_MakesTheHouseReadAsAKnights_OnceItsBaronyHasLapsed()
    {
        _rig.StandingLadder.Place("hero", Dignity.Baron, 1f);

        _lapseBarony.Execute(20f);

        Assert.Equal(Dignity.Knight, _rig.DignityRoll.Of("house"));
    }

    [Fact]
    public void Execute_LeavesTheBaronAKeptPromiseJustMade_BecauseTheBaronyCameWithItsTitle()
    {
        _rig.StandingLadder.Place("hero", Dignity.Knight, 1f);
        _rig.World.PeerageByClan["house"] = Dignity.Baron;
        _rig.StandingLadder.Raise("hero", Dignity.Baron, 20f);

        IReadOnlyList<string> lowered = _lapseBarony.Execute(20f);

        Assert.Empty(lowered);
    }
}
