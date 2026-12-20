using Bannerlord.Affinities.Affairs;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class DistraintPromptTests
{
    private readonly DistraintPrompt _distraintPrompt = new();

    [Fact]
    public void NotNowLabel_IsAFreeRefusal_NotThePayingOfTheFine()
    {
        Assert.Equal("Not now", _distraintPrompt.NotNowLabel);
        Assert.DoesNotContain("fine", _distraintPrompt.NotNowLabel);
    }

    [Fact]
    public void Question_GivesTheFeesAndTheFine_AndSendsTheFineToTheStandingPage()
    {
        string question = _distraintPrompt.Question(30000, 15000);

        Assert.Contains("30000 denars", question);
        Assert.Contains("15000 denars", question);
        Assert.Contains("Standing page", question);
    }
}
