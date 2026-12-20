using Bannerlord.Affinities.Domain.Retaining;
using Xunit;

namespace Bannerlord.Affinities.Tests.SeenTests;

public class ReputeBandsTests
{
    private readonly ReputeBands _reputeBands = new(new RetainingRules());

    [Theory]
    [InlineData(0, Repute.Ill)]
    [InlineData(24, Repute.Ill)]
    [InlineData(25, Repute.Poor)]
    [InlineData(39, Repute.Poor)]
    [InlineData(40, Repute.Middling)]
    [InlineData(59, Repute.Middling)]
    [InlineData(60, Repute.Good)]
    [InlineData(79, Repute.Good)]
    [InlineData(80, Repute.Great)]
    [InlineData(100, Repute.Great)]
    public void Of_SortsANameIntoItsBand_TheLowestStartingWhereRetainersLeave(int goodLordship, Repute expected)
    {
        Assert.Equal(expected, _reputeBands.Of(goodLordship));
    }
}
