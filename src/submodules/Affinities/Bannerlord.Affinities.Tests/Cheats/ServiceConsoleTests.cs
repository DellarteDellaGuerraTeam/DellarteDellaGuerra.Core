using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.CheatsTests;

public class ServiceConsoleTests
{
    private readonly ServiceConsole _serviceConsole;

    public ServiceConsoleTests()
    {
        var rig = new Rig();
        var campaignLookup = new CampaignLookup();
        _serviceConsole = new ServiceConsole(
            campaignLookup, rig.ServiceRoll, new ArmsPrice(rig.ServiceRoll, rig.StandingRules),
            new KnownIds(campaignLookup, rig.World, rig.ShireMap));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("1001")]
    [InlineData("ten")]
    [InlineData("2.5")]
    [InlineData("")]
    public void AddDaysServed_AnswersWithItsUsage_WhenTheDaysAreNoWholeNumberFromOneToAThousand(string days)
    {
        string answer = _serviceConsole.AddDaysServed(new List<string> { "house", days });

        Assert.StartsWith("Usage: affinities.add_days_served", answer);
    }

    [Fact]
    public void AddDaysServed_NamesTheHouse_WhenNoSuchHouseIsKnown()
    {
        string answer = _serviceConsole.AddDaysServed(new List<string> { "nobody", "5" });

        Assert.StartsWith("No house called 'nobody'.", answer);
    }

    [Fact]
    public void AddDaysServed_AnswersWithItsUsage_WhenTheDaysAreLeftOut()
    {
        string answer = _serviceConsole.AddDaysServed(new List<string> { "house" });

        Assert.StartsWith("Usage: affinities.add_days_served", answer);
    }
}
