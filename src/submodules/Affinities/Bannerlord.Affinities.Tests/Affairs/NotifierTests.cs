using Bannerlord.Affinities.Affairs;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class NotifierTests
{
    private sealed class WrittenLines : ILogger<Notifier>
    {
        public List<(LogLevel Level, string Text)> Lines { get; } = new();

        public IDisposable BeginScope<TState>(TState state) => null!;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Lines.Add((logLevel, formatter(state, exception)));
    }

    private readonly WrittenLines _writtenLines = new();
    private readonly Notifier _notifier;

    public NotifierTests()
    {
        _notifier = new Notifier(_writtenLines);
    }

    [Fact]
    public void Log_WritesTheTidingToTheModulesLog_AtInformationLevel()
    {
        _notifier.Log("You are a knight again.");

        Assert.Equal((LogLevel.Information, "Affinities tiding: You are a knight again."), Assert.Single(_writtenLines.Lines));
    }

    [Fact]
    public void Announce_WritesTheTidingOnce_ThoughItIsShownTwice()
    {
        _notifier.Announce("Your indenture is ended.");

        Assert.Equal("Affinities tiding: Your indenture is ended.", Assert.Single(_writtenLines.Lines).Text);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Show_WritesTheOutcome_WhetherItSucceededOrNot(bool succeeded)
    {
        _notifier.Show(new Outcome(succeeded, "The company lets you go."));

        Assert.Equal("Affinities tiding: The company lets you go.", Assert.Single(_writtenLines.Lines).Text);
    }

    [Fact]
    public void AnnounceConsequence_IsToldAfterTheCauseThatFollowsIt()
    {
        _notifier.AnnounceConsequence("You have risen from esquire to knight.");
        _notifier.Show(new Outcome(true, "You pay the fees and are knighted by distraint."));

        Assert.Equal(
            new[]
            {
                "Affinities tiding: You pay the fees and are knighted by distraint.",
                "Affinities tiding: You have risen from esquire to knight."
            },
            _writtenLines.Lines.Select(line => line.Text));
    }

    [Fact]
    public void AnnounceConsequence_WaitsUntilTheConsequencesAreTold_WhenNoCauseIsTold()
    {
        _notifier.AnnounceConsequence("You have risen from knight to baron.");

        Assert.Empty(_writtenLines.Lines);

        _notifier.TellConsequences();
        _notifier.TellConsequences();

        Assert.Equal("Affinities tiding: You have risen from knight to baron.", Assert.Single(_writtenLines.Lines).Text);
    }

    [Fact]
    public void AnnounceConsequence_KeepsTheOrderOfSeveralConsequences()
    {
        _notifier.AnnounceConsequence("You have risen from knight to baron.");
        _notifier.AnnounceConsequence("You have risen from baron to earl.");
        _notifier.Announce("Basset keeps his word: Barony of Hedingham is yours.");

        Assert.Equal(
            new[]
            {
                "Affinities tiding: Basset keeps his word: Barony of Hedingham is yours.",
                "Affinities tiding: You have risen from knight to baron.",
                "Affinities tiding: You have risen from baron to earl."
            },
            _writtenLines.Lines.Select(line => line.Text));
    }

    [Fact]
    public void Ask_WritesTheQuestionWithItsTitle()
    {
        _notifier.Ask("Knighthood", "Will you take it?", "Yes", "No", () => { }, () => { });

        Assert.Equal("Affinities tiding: Knighthood: Will you take it?", Assert.Single(_writtenLines.Lines).Text);
    }
}
