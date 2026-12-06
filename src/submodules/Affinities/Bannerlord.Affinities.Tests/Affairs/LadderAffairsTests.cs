using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class LadderAffairsTests
{
    private readonly AffairsParts _affairsParts = new(new Rig());

    [Fact]
    public void CannotPayKnighthood_SaysWhenTheOfficersComeAgainAndWhatAFineBuys()
    {
        _affairsParts.DistraintSummons.Called(10.3f);

        Assert.Equal(
            "You cannot pay the 30000 denars knighthood costs. The king's officers come again in 7 days. "
            + "A fine keeps them away for a year.",
            _affairsParts.LadderAffairs.CannotPayKnighthood(10.3f));
    }

    [Fact]
    public void CannotPayFine_SaysWhenTheOfficersComeAgainAndWhatAFineBuys()
    {
        _affairsParts.DistraintSummons.Called(10.3f);

        Assert.Equal(
            "You cannot pay the fine of 15000 denars. The king's officers come again in 7 days. "
            + "A fine keeps them away for a year.",
            _affairsParts.LadderAffairs.CannotPayFine(10.3f));
    }
}
