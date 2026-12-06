using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.CheatsTests;

public class LordConsoleTests
{
    private readonly LordConsole _lordConsole;

    public LordConsoleTests()
    {
        var rig = new Rig();
        var campaignLookup = new CampaignLookup();

        // Nothing is asked of a lord who is not there, so the player's affairs play no part.
        _lordConsole = new LordConsole(
            campaignLookup, null!, null!, null!, new KnownIds(campaignLookup, rig.World, rig.ShireMap));
    }

    [Theory]
    [InlineData("enlist")]
    [InlineData("indenture")]
    [InlineData("dubbing")]
    [InlineData("manor")]
    [InlineData("promise")]
    public void Ask_SaysTheIdNamesNoHouse_WhenTheLordsClanIsUnknown(string verb)
    {
        string answer = _lordConsole.Ask(new List<string> { verb, "player" });

        Assert.Equal("No house called 'player'.", answer);
    }

    [Theory]
    [InlineData("enlist")]
    [InlineData("promise")]
    public void Ask_AnswersWithItsUsage_WhenNoClanIsGiven(string verb)
    {
        string answer = _lordConsole.Ask(new List<string> { verb });

        Assert.StartsWith("Usage: affinities.lord", answer);
    }
}
