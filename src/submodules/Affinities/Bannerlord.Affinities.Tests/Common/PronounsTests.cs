using Bannerlord.Affinities.Domain.Common;
using Xunit;

namespace Bannerlord.Affinities.Tests.CommonTests;

public class PronounsTests
{
    private readonly Pronouns _pronouns = new();

    [Fact]
    public void For_LeavesTheTextAsWritten_WhenTheLordIsAMan()
    {
        string text = _pronouns.For(false, "He leads no company. Your favour with him: 0.");

        Assert.Equal("He leads no company. Your favour with him: 0.", text);
    }

    [Theory]
    [InlineData("He leads no company in the field just now.", "She leads no company in the field just now.")]
    [InlineData("Not before he dubs you.", "Not before she dubs you.")]
    [InlineData("His enemy holds no barony.", "Her enemy holds no barony.")]
    [InlineData("You are at war with his house.", "You are at war with her house.")]
    [InlineData("Your favour with him: 12.", "Your favour with her: 12.")]
    public void For_SpeaksOfALady_WhenTheLordIsAWoman(string written, string said)
    {
        Assert.Equal(said, _pronouns.For(true, written));
    }

    [Fact]
    public void For_TurnsEveryPronounInTheText_WhenSeveralAreWritten()
    {
        string text = _pronouns.For(true, "He wants favour of 40 before he gives his word. Your favour with him: 3.");

        Assert.Equal("She wants favour of 40 before she gives her word. Your favour with her: 3.", text);
    }

    [Theory]
    [InlineData("The sheriff holds this shire.")]
    [InlineData("History is written here; Henry is king.")]
    [InlineData("This hermit keeps a chapel.")]
    public void For_LeavesWordsThatOnlyContainAPronounAlone_WhenTheLordIsAWoman(string written)
    {
        Assert.Equal(written, _pronouns.For(true, written));
    }
}
