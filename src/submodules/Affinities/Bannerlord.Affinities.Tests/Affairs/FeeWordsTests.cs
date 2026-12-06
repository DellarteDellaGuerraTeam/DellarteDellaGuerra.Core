using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class FeeWordsTests
{
    private readonly FeeWords _feeWords = new(new AffairsParts(new Rig()).Names);

    [Fact]
    public void ToTheRetainer_SaysTheLordRaisesHisFee_WhenHeHasRisen()
    {
        Assert.Equal(
            "basset raises your fee to 5000 denars a year, as befits a baron.",
            _feeWords.ToTheRetainer(new Indenture("player", "basset", 5000, 6f), 3500, Dignity.Baron));
    }

    [Fact]
    public void ToTheRetainer_SaysTheLordLowersHisFee_WhenHeHasFallen()
    {
        Assert.Equal(
            "basset lowers your fee to 3500 denars a year, as befits a knight.",
            _feeWords.ToTheRetainer(new Indenture("player", "basset", 3500, 6f), 5000, Dignity.Knight));
    }

    [Fact]
    public void ToTheRetainer_SaysNothing_WhenTheFeeIsUnchanged()
    {
        Assert.Null(_feeWords.ToTheRetainer(new Indenture("player", "basset", 3500, 6f), 3500, Dignity.Knight));
    }
}
