using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.ServiceTests;

public class RecordBattleDeedUseCaseTests
{
    private static readonly string[] AHouseOfTheMap = { "enemy" };
    private static readonly string[] NoHouse = { };

    private readonly Rig _rig = new();
    private readonly RecordBattleDeedUseCase _recordBattleDeedUseCase;

    public RecordBattleDeedUseCaseTests()
    {
        _recordBattleDeedUseCase = new RecordBattleDeedUseCase(_rig.RecordDeed);
    }

    [Fact]
    public void Execute_WritesDownABattleWon_WhenAHouseOfTheMapWasBeaten()
    {
        _recordBattleDeedUseCase.Execute("hero", "lord", true, AHouseOfTheMap, 12f);

        Assert.Equal(new Deed("hero", "lord", DeedKind.BattleWon, 12f), Assert.Single(_rig.DeedLog.DeedsOf("hero")));
    }

    [Fact]
    public void Execute_WritesDownASkirmishWon_WhenNoHouseOfTheMapWasBeaten()
    {
        _recordBattleDeedUseCase.Execute("hero", "lord", true, NoHouse, 12f);

        Assert.Equal(new Deed("hero", "lord", DeedKind.SkirmishWon, 12f), Assert.Single(_rig.DeedLog.DeedsOf("hero")));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Execute_EarnsEightFavourForAFightWon_WhetherAHouseWasBeatenOrNot(bool aHouseWasBeaten)
    {
        int favour = _recordBattleDeedUseCase.Execute(
            "hero", "lord", true, aHouseWasBeaten ? AHouseOfTheMap : NoHouse, 12f);

        Assert.Equal(8, favour);
        Assert.Equal(8, _rig.Favour.FavourWith("hero", "lord"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Execute_WritesDownABattleLost_WhoeverTheEnemyWas(bool aHouseWasAgainstHim)
    {
        int favour = _recordBattleDeedUseCase.Execute(
            "hero", "lord", false, aHouseWasAgainstHim ? AHouseOfTheMap : NoHouse, 12f);

        Assert.Equal(DeedKind.BattleLost, Assert.Single(_rig.DeedLog.DeedsOf("hero")).Kind);
        Assert.Equal(3, favour);
    }

    [Fact]
    public void Execute_OpensKnighthood_WhenAHouseOfTheMapWasBeaten()
    {
        _rig.StandingLadder.Place("hero", Dignity.Esquire, 1f);
        _rig.Favour.Set("hero", "lord", 60);

        _recordBattleDeedUseCase.Execute("hero", "lord", true, AHouseOfTheMap, 95f);

        Assert.Equal(DubbingResult.Dubbed, _rig.DubKnight.Execute("hero", "lord", 100f));
    }

    [Fact]
    public void Execute_OpensNoKnighthood_WhenOnlyBanditsWereBeaten()
    {
        _rig.StandingLadder.Place("hero", Dignity.Esquire, 1f);
        _rig.Favour.Set("hero", "lord", 60);

        _recordBattleDeedUseCase.Execute("hero", "lord", true, NoHouse, 95f);

        Assert.Equal(DubbingResult.NoRecentVictory, _rig.DubKnight.Execute("hero", "lord", 100f));
        Assert.Equal(Dignity.Esquire, _rig.StandingLadder.RankOf("hero"));
    }
}
