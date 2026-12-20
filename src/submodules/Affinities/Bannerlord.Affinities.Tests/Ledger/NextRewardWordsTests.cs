using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Ledger;
using Xunit;

namespace Bannerlord.Affinities.Tests.LedgerTests;

public class NextRewardWordsTests
{
    private const string Offices = " Favour also opens the offices in his gift.";

    private readonly NextRewardWords _nextRewardWords = new(new PatronageRules(), new StandingRules());

    [Theory]
    [InlineData(Dignity.Baron)]
    [InlineData(Dignity.Earl)]
    public void For_SpeaksOfAManorAndTheOfficesAndNotOfAPromise_ToABaronOrGreater(Dignity rank)
    {
        Assert.Equal("At 60 favour he would grant a manor." + Offices, _nextRewardWords.For(rank, 50, false));
        Assert.Equal("Would hear a petition for a manor." + Offices, _nextRewardWords.For(rank, 60, false));
    }

    [Fact]
    public void For_NamesBothTheManorAndThePromise_ToAKnightAtTheManorsFavour()
    {
        Assert.Equal(
            "Would hear a petition for a manor, or promise you a barony in his feud.",
            _nextRewardWords.For(Dignity.Knight, 60, false));
    }

    [Fact]
    public void For_SpeaksOfThePromiseAndThenTheManor_ToAKnightBelowTheManorsFavour()
    {
        Assert.Equal(
            "Would promise you a barony in his feud. At 60 he would grant a manor.",
            _nextRewardWords.For(Dignity.Knight, 50, false));
        Assert.Equal(
            "At 50 favour he would promise you a barony in his feud, at 60 grant a manor.",
            _nextRewardWords.For(Dignity.Knight, 49, false));
    }

    [Fact]
    public void For_PromisesABaronyInAFeudShouldOneCome_WhenTheLordIsAtNoPrivateWar()
    {
        Assert.Equal(
            "Would promise you a barony in a feud, should one come. At 60 he would grant a manor.",
            _nextRewardWords.For(Dignity.Knight, 50, false, atFeud: false));
        Assert.DoesNotContain("in his feud", _nextRewardWords.For(Dignity.Knight, 60, false, atFeud: false));
    }

    [Fact]
    public void For_SpeaksOfKnighthood_ToAnEsquire()
    {
        Assert.Equal(
            "At 40 favour he would dub you after a battle won at his side against another lord's men.",
            _nextRewardWords.For(Dignity.Esquire, 39, false));
        Assert.Equal(
            "Would dub you now: you won a battle at his side against another lord's men.",
            _nextRewardWords.For(Dignity.Esquire, 45, true));
    }

    [Fact]
    public void For_SpeaksOfAManorAndTheOffices_ToARetainedGentleman()
    {
        Assert.Equal("At 60 favour he would grant a manor." + Offices, _nextRewardWords.For(Dignity.Gentleman, 20, false));
    }
}
