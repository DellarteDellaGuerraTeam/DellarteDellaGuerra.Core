using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Ledger;
using Xunit;

namespace Bannerlord.Affinities.Tests.LedgerTests;

public class DeedWordsTests
{
    [Theory]
    [InlineData(DeedKind.BattleWon, "A battle won")]
    [InlineData(DeedKind.SkirmishWon, "A skirmish won, no lord's men beaten")]
    [InlineData(DeedKind.BattleLost, "A battle lost, but fought")]
    [InlineData(DeedKind.TournamentWon, "A tournament won")]
    [InlineData(DeedKind.WeekOfService, "A week of service")]
    [InlineData(DeedKind.OfficeServed, "An office served out")]
    [InlineData(DeedKind.Desertion, "Desertion")]
    [InlineData(DeedKind.EarlyDischarge, "Service cut short")]
    [InlineData(DeedKind.PeaceKept, "The peace kept")]
    [InlineData(DeedKind.Offering, "An offering")]
    [InlineData(DeedKind.MusterAnswered, "A call to arms answered")]
    [InlineData(DeedKind.MusterShirked, "A call to arms not answered")]
    public void Describe_GivesEachKindOfDeedItsWords(DeedKind kind, string words)
    {
        Assert.Equal(words, new DeedWords().Describe(kind));
    }
}
