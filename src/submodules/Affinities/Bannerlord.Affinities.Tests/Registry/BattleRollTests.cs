using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class BattleRollTests
{
    private readonly object _battle = new();
    private readonly object _otherBattle = new();

    [Fact]
    public void HousesOn_ReturnsNone_ForABattleNobodyWasNotedIn()
    {
        var roll = new BattleRoll();

        Assert.Empty(roll.HousesOn(_battle, attacking: true));
        Assert.Empty(roll.HousesOn(_battle, attacking: false));
    }

    [Fact]
    public void Note_KeepsEachSideOfABattleApart()
    {
        var roll = new BattleRoll();

        roll.Note(_battle, attacking: true, "attacker");
        roll.Note(_battle, attacking: false, "defender");

        Assert.Equal(new[] { "attacker" }, roll.HousesOn(_battle, attacking: true));
        Assert.Equal(new[] { "defender" }, roll.HousesOn(_battle, attacking: false));
    }

    [Fact]
    public void Note_KeepsAHouseOnce_WhenTwoOfItsPartiesJoinTheSameSide()
    {
        var roll = new BattleRoll();

        roll.Note(_battle, attacking: true, "house");
        roll.Note(_battle, attacking: true, "house");

        Assert.Single(roll.HousesOn(_battle, attacking: true));
    }

    [Fact]
    public void Note_KeepsBattlesApart()
    {
        var roll = new BattleRoll();

        roll.Note(_battle, attacking: true, "here");
        roll.Note(_otherBattle, attacking: true, "there");

        Assert.Equal(new[] { "here" }, roll.HousesOn(_battle, attacking: true));
        Assert.Equal(new[] { "there" }, roll.HousesOn(_otherBattle, attacking: true));
    }

    [Fact]
    public void Close_ForgetsBothSidesOfThatBattleOnly()
    {
        var roll = new BattleRoll();
        roll.Note(_battle, attacking: true, "attacker");
        roll.Note(_battle, attacking: false, "defender");
        roll.Note(_otherBattle, attacking: true, "there");

        roll.Close(_battle);

        Assert.Empty(roll.HousesOn(_battle, attacking: true));
        Assert.Empty(roll.HousesOn(_battle, attacking: false));
        Assert.Equal(new[] { "there" }, roll.HousesOn(_otherBattle, attacking: true));
    }

    [Fact]
    public void Clear_ForgetsEveryBattle()
    {
        var roll = new BattleRoll();
        roll.Note(_battle, attacking: true, "here");
        roll.Note(_otherBattle, attacking: false, "there");

        roll.Clear();

        Assert.Empty(roll.HousesOn(_battle, attacking: true));
        Assert.Empty(roll.HousesOn(_otherBattle, attacking: false));
    }
}
