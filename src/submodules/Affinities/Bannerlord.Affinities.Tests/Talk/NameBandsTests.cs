using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class NameBandsTests
{
    [Theory]
    [InlineData(0, LordshipName.Ill)]
    [InlineData(24, LordshipName.Ill)]
    [InlineData(25, LordshipName.Poor)]
    [InlineData(39, LordshipName.Poor)]
    [InlineData(40, LordshipName.Fair)]
    [InlineData(59, LordshipName.Fair)]
    [InlineData(60, LordshipName.Good)]
    [InlineData(79, LordshipName.Good)]
    [InlineData(80, LordshipName.Excellent)]
    [InlineData(100, LordshipName.Excellent)]
    public void Of_SortsANameIntoFiveBands_TheLowestBelowTheLeavingMark(int score, LordshipName band)
    {
        Assert.Equal(band, new Rig().NameBands.Of(score));
    }
}
