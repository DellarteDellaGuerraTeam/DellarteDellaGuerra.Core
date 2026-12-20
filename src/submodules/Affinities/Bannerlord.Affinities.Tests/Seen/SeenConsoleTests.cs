using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.DI;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Bannerlord.Affinities.Tests.SeenTests;

public class SeenConsoleTests
{
    private readonly SeenConsole _seenConsole = new AffinitiesServiceContainer().Build().GetRequiredService<SeenConsole>();

    [Fact]
    public void EachCommand_GivesItsUsage_WithoutAnId()
    {
        Assert.Equal("Usage: affinities.party_lines <partyId|clanId>", _seenConsole.PartyLines(new List<string>()));
        Assert.Equal("Usage: affinities.seat_lines <settlementId>", _seenConsole.SeatLines(new List<string>()));
        Assert.Equal("Usage: affinities.who_holds <settlementId>", _seenConsole.WhoHolds(new List<string>()));
    }

    [Fact]
    public void SeatCommands_RefuseAnIdThatNamesNoSettlement()
    {
        Assert.Equal("No settlement called 'nowhere'.", _seenConsole.SeatLines(new List<string> { "nowhere" }));
        Assert.Equal("No settlement called 'nowhere'.", _seenConsole.WhoHolds(new List<string> { "nowhere" }));
    }
}
