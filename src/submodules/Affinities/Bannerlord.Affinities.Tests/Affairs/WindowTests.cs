using Bannerlord.Affinities.Affairs;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class WindowTests
{
    private readonly Notifier _notifier = new(NullLogger<Notifier>.Instance);
    private readonly ChoiceLayout _choiceLayout = new();
    private readonly List<string> _chosen = new();

    private static readonly WindowChoice Food = new(
        "food", "Hand over 20 measures of food: 400 denars, +4 favour with york.", false,
        "You carry 7 measures of food; 20 are asked.", "you carry 7");

    private static readonly WindowChoice Rolls = new("rolls", "Keep the rolls true: 400 denars, +4 favour with york.", true);

    private void ChooseDuty(Action? onLeave = null) =>
        _notifier.Choose("Steward of warwick", "What will you do?", new[] { Food, Rolls }, "Do it", "Leave it", _chosen.Add, onLeave,
            WindowMatters.DutyOf + "warwick:Steward");

    [Fact]
    public void Label_IsTheActAlone_WithTheShortReasonInBrackets_WhenTheChoiceIsClosed()
    {
        Assert.Equal("Hand over 20 measures of food (you carry 7)", _choiceLayout.Label(Food));
        Assert.Equal("Keep the rolls true", _choiceLayout.Label(Rolls));
        Assert.True(_choiceLayout.Label(Food).Length < 60);
    }

    [Fact]
    public void Hint_SaysWhatTheChoiceCostsAndEarns_AndTheFullReasonWhenClosed()
    {
        Assert.Equal("400 denars, +4 favour with york. You carry 7 measures of food; 20 are asked.", _choiceLayout.Hint(Food));
        Assert.Equal("400 denars, +4 favour with york.", _choiceLayout.Hint(Rolls));
    }

    [Fact]
    public void Text_SetsOutWhatEachChoiceCostsAndEarns_OneLineEach()
    {
        Assert.Equal(
            "What will you do?\n\n- Hand over 20 measures of food: 400 denars, +4 favour with york.\n"
            + "- Keep the rolls true: 400 denars, +4 favour with york.",
            _choiceLayout.Text("What will you do?", new[] { Food, Rolls }));
    }

    [Fact]
    public void Window_IsTheOpenChoice_WithItsLaidOutTextAndShortLabels()
    {
        ChooseDuty();

        OpenWindow window = _notifier.Window!;

        Assert.Equal("Steward of warwick", window.Title);
        Assert.StartsWith("What will you do?\n\n- Hand over", window.Text);
        Assert.Equal(new[] { "Hand over 20 measures of food (you carry 7)", "Keep the rolls true" }, window.Choices.Select(choice => choice.Label));
        Assert.Equal(new[] { false, true }, window.Choices.Select(choice => choice.IsOpen));
    }

    [Fact]
    public void AnswerWindow_TakesTheChoiceByItsPlace_AndTheWindowIsGone()
    {
        ChooseDuty();

        Assert.True(_notifier.AnswerWindow(2));

        Assert.Equal(new[] { "rolls" }, _chosen);
        Assert.Null(_notifier.Window);
        Assert.False(_notifier.AnswerWindow(2));
    }

    [Fact]
    public void AnswerWindow_RefusesAClosedChoice_OrAPlaceThatIsNotThere()
    {
        ChooseDuty();

        Assert.False(_notifier.AnswerWindow(1));
        Assert.False(_notifier.AnswerWindow(3));
        Assert.Empty(_chosen);
        Assert.NotNull(_notifier.Window);
    }

    [Fact]
    public void LeaveWindow_DoesWhatEscWould()
    {
        bool left = false;
        ChooseDuty(() => left = true);

        Assert.True(_notifier.LeaveWindow());

        Assert.True(left);
        Assert.Null(_notifier.Window);
    }

    [Fact]
    public void Settled_ClosesTheWindowOfThatMatterOnly_WithoutActing()
    {
        ChooseDuty();

        _notifier.Settled(WindowMatters.DutyOf + "kenilworth:Constable");
        Assert.NotNull(_notifier.Window);

        _notifier.Settled(WindowMatters.DutyOf + "warwick:Steward");
        Assert.Null(_notifier.Window);
        Assert.Empty(_chosen);
    }

    [Fact]
    public void ForgetWindows_ClosesTheOpenWindow_AndDropsTheWindowsWaitingToBeRaised()
    {
        bool raised = false;
        ChooseDuty();
        _notifier.AtNextFrame(() => raised = true);

        _notifier.ForgetWindows();
        _notifier.RaiseHeldWindows();

        Assert.Null(_notifier.Window);
        Assert.False(raised);
        Assert.False(_notifier.AnswerWindow(2));
        Assert.Empty(_chosen);
    }

    [Fact]
    public void AWindowForgotten_DoesNothing_WhenItsOwnButtonIsPressedAfterwards()
    {
        var keeper = new WindowKeeper();
        bool taken = false;
        OpenWindow stale = keeper.Keep("Old", "", new[] { new ShownChoice("Yes", true, "", () => taken = true) }, null, null);

        keeper.Forget();

        Assert.False(keeper.Take(stale.Serial, 0));
        Assert.False(taken);
    }

    [Fact]
    public void AWindowReplaced_DoesNothing_WhenItsOwnButtonIsPressed()
    {
        var keeper = new WindowKeeper();
        bool oldTaken = false;
        OpenWindow old = keeper.Keep("Old", "", new[] { new ShownChoice("Yes", true, "", () => oldTaken = true) }, null, null);
        keeper.Keep("New", "", Array.Empty<ShownChoice>(), null, null);

        Assert.False(keeper.Take(old.Serial, 0));
        Assert.False(oldTaken);
        Assert.Equal("New", keeper.Open!.Title);
    }
}
