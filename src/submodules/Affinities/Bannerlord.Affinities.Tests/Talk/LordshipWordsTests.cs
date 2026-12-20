using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Talk;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class LordshipWordsTests
{
    private readonly LordshipWords _lordshipWords = new();

    [Theory]
    [InlineData(LordshipName.Excellent, "warwick is spoken of as the best of lords: he rewards his men and keeps his word.")]
    [InlineData(LordshipName.Good, "warwick is held a good lord to his men.")]
    [InlineData(LordshipName.Fair, "warwick is held a fair lord, no better and no worse than most.")]
    [InlineData(LordshipName.Poor, "warwick is thought a poor lord to his men.")]
    [InlineData(LordshipName.Ill, "warwick is an ill lord to his men, and they are leaving him.")]
    public void Answer_SpeaksOfHisLordsNameInWords_NeverTheNumber(LordshipName band, string name)
    {
        string said = _lordshipWords.Answer(new LordshipFacts("warwick", band, true, 2000));

        Assert.Equal(name + " His livery has room for another house. He gives a man of your degree 2000 denars a year.", said);
    }

    [Fact]
    public void Answer_SpeaksOfHimselfInTheFirstPerson_WhenHeHasNoLord()
    {
        string said = _lordshipWords.Answer(new LordshipFacts(null, LordshipName.Good, false, 3500));

        Assert.Equal("I am held a good lord to my men. My livery is full. I give a man of your degree 3500 denars a year.", said);
    }

    [Fact]
    public void Answer_SaysHeRetainsNoManOfTheDegree_WhenThePlayerIsBelowAGentleman()
    {
        Assert.EndsWith("He retains no man of your degree.", _lordshipWords.Answer(new LordshipFacts("warwick", LordshipName.Fair, true, null)));
    }
}
