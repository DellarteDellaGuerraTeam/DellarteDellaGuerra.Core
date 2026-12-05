using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Tests.EstatesTests;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.CheatsTests;

public class FixtureConsoleTests
{
    private readonly Rig _rig = ManorScene.Create();
    private readonly FixtureConsole _fixtureConsole;

    public FixtureConsoleTests()
    {
        var campaignLookup = new CampaignLookup();

        // The tidings play no part in granting a manor or in refusing a war's winners.
        _fixtureConsole = new FixtureConsole(
            campaignLookup, _rig.StandingLadder, _rig.Manors, null!, _rig.CloseDay, _rig.AccountBook,
            _rig.SettlePromises, _rig.Succession, new KnownIds(campaignLookup, _rig.World, _rig.ShireMap));
    }

    [Fact]
    public void GrantManor_RefusesTheLordsDemesne()
    {
        Manor demesne = ManorScene.Demesne("d1", ManorScene.Lord);
        _rig.Manors.Save(demesne);

        string answer = _fixtureConsole.GrantManor(new List<string> { "d1" });

        Assert.Equal("d1 is the lord's demesne: it cannot be granted.", answer);
        Assert.Equal(demesne, _rig.Manors.Find("d1"));
    }

    [Fact]
    public void GrantManor_RefusesChurchLand()
    {
        Manor glebe = ManorScene.Lesser("c1", null) with { IsChurchLand = true };
        _rig.Manors.Save(glebe);

        string answer = _fixtureConsole.GrantManor(new List<string> { "c1" });

        Assert.Equal("c1 is church land: it cannot be granted.", answer);
        Assert.Equal(glebe, _rig.Manors.Find("c1"));
    }

    [Fact]
    public void SettleWar_RefusesAWinnerThatNamesNoHouse_AndSettlesNothing()
    {
        _rig.World.AddHouse("patron", "patron-head");
        _rig.World.AddHouse("knight-house", "knight");
        var promise = new Promise("war-1:knight", "patron", "knight", "knight-house", "barony-1", "war-1", 1f);
        _rig.Promises.Save(promise);

        string answer = _fixtureConsole.SettleWar(new List<string> { "war-1", "patron", "player" });

        Assert.Equal("No house called 'player'.", answer);
        Assert.Equal(promise, Assert.Single(_rig.Promises.GetAll()));
    }

    [Fact]
    public void GrantManor_AnswersWithItsUsage_WhenThereIsNoSuchManor()
    {
        string answer = _fixtureConsole.GrantManor(new List<string> { "nowhere" });

        Assert.StartsWith("Usage: affinities.grant_manor", answer);
    }
}
