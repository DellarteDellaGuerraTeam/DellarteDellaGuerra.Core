using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class AddressWordsTests
{
    private readonly AddressWords _addressWords = new();

    [Theory]
    [InlineData(Dignity.Commoner, "fellow")]
    [InlineData(Dignity.Gentleman, "Master Harry")]
    [InlineData(Dignity.Esquire, "Harry")]
    [InlineData(Dignity.Knight, "Sir Harry")]
    [InlineData(Dignity.Baron, "my lord")]
    [InlineData(Dignity.Earl, "my lord")]
    public void Hail_CallsThePlayerByWhatHeIs(Dignity rank, string hail)
    {
        Assert.Equal(hail, _addressWords.Hail(rank, "Harry", isFemale: false));
    }

    [Theory]
    [InlineData(Dignity.Commoner, "good woman")]
    [InlineData(Dignity.Gentleman, "Mistress Joan")]
    [InlineData(Dignity.Esquire, "Joan")]
    [InlineData(Dignity.Knight, "Dame Joan")]
    [InlineData(Dignity.Baron, "my lady")]
    [InlineData(Dignity.Earl, "my lady")]
    public void Hail_CallsAWomanByWhatSheIs_NeverMyLordNorSir(Dignity rank, string hail)
    {
        Assert.Equal(hail, _addressWords.Hail(rank, "Joan", isFemale: true));
    }

    [Fact]
    public void Hail_IsMyMan_FromHisOwnLord_AndMyLord_FromHisOwnRetainer()
    {
        Assert.Equal("my man", _addressWords.Hail(Dignity.Knight, "Harry", isFemale: false, fromHisLord: true));
        Assert.Equal("my lord", _addressWords.Hail(Dignity.Esquire, "Harry", isFemale: false, fromHisMan: true));
    }

    [Fact]
    public void Hail_IsByHerDegree_FromHerOwnLord_AndMyLady_FromHerOwnRetainer()
    {
        Assert.Equal("Dame Joan", _addressWords.Hail(Dignity.Knight, "Joan", isFemale: true, fromHisLord: true));
        Assert.Equal("my lady", _addressWords.Hail(Dignity.Esquire, "Joan", isFemale: true, fromHisMan: true));
    }

    [Fact]
    public void Lordly_IsMyLady_ForALady_AndMyLord_ForALord()
    {
        Assert.Equal("my lady", _addressWords.Lordly(isFemale: true));
        Assert.Equal("my lord", _addressWords.Lordly(isFemale: false));
    }

    [Fact]
    public void Address_HailsThePlayerAtTheEndOfTheFirstSentence()
    {
        string said = _addressWords.Address("I wear Beauchamp's livery. My house holds no office.", "Sir Harry");

        Assert.Equal("I wear Beauchamp's livery, Sir Harry. My house holds no office.", said);
    }

    [Fact]
    public void Address_HailsThePlayerAtTheEnd_WhenTheAnswerHasNoFullStop()
    {
        Assert.Equal("None that I know, fellow.", _addressWords.Address("None that I know", "fellow"));
    }
}
