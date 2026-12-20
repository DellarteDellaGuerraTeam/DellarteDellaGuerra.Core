using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Cheats;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Bannerlord.Affinities.Tests.CheatsTests;

public class WindowConsoleTests
{
    private readonly Notifier _notifier = new(NullLogger<Notifier>.Instance);
    private readonly WindowConsole _windowConsole;
    private readonly List<string> _chosen = new();
    private bool _left;

    public WindowConsoleTests()
    {
        _windowConsole = new WindowConsole(_notifier);
    }

    private void Raise() =>
        _notifier.Choose(
            "A messenger", "Beaumont asks your help.",
            new[]
            {
                new WindowChoice("maintain", "Maintain beaumont (500 denars): your weight goes with beaumont's", false,
                    "You have not 500 denars to spend.", "not gold enough"),
                new WindowChoice("leave", "Leave beaumont to the law: beaumont goes alone", true)
            },
            "Answer", "Not now", _chosen.Add, () => _left = true);

    [Fact]
    public void Window_SaysNoWindowIsOpen_WhenNoneIs()
    {
        Assert.Equal("No window is open.", _windowConsole.Window());
        Assert.Equal("No window is open.", _windowConsole.Answer(new List<string> { "1" }));
    }

    [Fact]
    public void Window_ReadsTheTitleTheTextAndTheNumberedChoices()
    {
        Raise();

        Assert.Equal(
            "A messenger\nBeaumont asks your help.\n\n- Maintain beaumont (500 denars): your weight goes with beaumont's.\n"
            + "- Leave beaumont to the law: beaumont goes alone.\n"
            + "1. Maintain beaumont (500 denars) (not gold enough) [closed] | Your weight goes with beaumont's. You have not 500 denars to spend.\n"
            + "2. Leave beaumont to the law | Beaumont goes alone.",
            _windowConsole.Window());
    }

    [Fact]
    public void Answer_TakesAnOpenChoice_AndRefusesAClosedOneOrOneNotThere()
    {
        Raise();

        Assert.StartsWith("That choice is closed to you: ", _windowConsole.Answer(new List<string> { "1" }));
        Assert.Equal("The window has no choice 3; it has 2.", _windowConsole.Answer(new List<string> { "3" }));
        Assert.Equal("You choose: Leave beaumont to the law.", _windowConsole.Answer(new List<string> { "2" }));
        Assert.Equal(new[] { "leave" }, _chosen);
    }

    [Fact]
    public void Answer_Cancel_LeavesTheWindowAsEscWould()
    {
        Raise();

        Assert.Equal("You leave the window: A messenger.", _windowConsole.Answer(new List<string> { "cancel" }));
        Assert.True(_left);
        Assert.Null(_notifier.Window);
    }

    [Theory]
    [InlineData]
    [InlineData("first")]
    public void Answer_GivesTheUsage_WhenNoNumberIsGiven(params string[] args)
    {
        Raise();

        Assert.Equal("Usage: affinities.window_answer <number|cancel>", _windowConsole.Answer(args.ToList()));
    }
}
