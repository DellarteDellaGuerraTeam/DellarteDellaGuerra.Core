using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Domain.Estates;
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
        // The offers and the tidings play no part in granting a manor.
        _fixtureConsole = new FixtureConsole(
            new CampaignLookup(), _rig.StandingLadder, _rig.Favour, _rig.GoodLordshipLedger, _rig.Manors, _rig.RecordDeed,
            null!, null!, _rig.CloseDay, _rig.AccountBook, _rig.SettlePromises, _rig.Succession);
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
    public void GrantManor_AnswersWithItsUsage_WhenThereIsNoSuchManor()
    {
        string answer = _fixtureConsole.GrantManor(new List<string> { "nowhere" });

        Assert.StartsWith("Usage: affinities.grant_manor", answer);
    }
}
