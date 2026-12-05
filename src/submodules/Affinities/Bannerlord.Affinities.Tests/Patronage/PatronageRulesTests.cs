using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Xunit;

namespace Bannerlord.Affinities.Tests.PatronageTests;

public class PatronageRulesTests
{
    [Fact]
    public void Defaults_HoldTheDocumentedNumbers()
    {
        var rules = new PatronageRules();

        Assert.Equal((20, 60, 40), (rules.FavourForIndenture, rules.FavourForManor, rules.FavourSpentOnManor));
        Assert.Equal((50, 30, 40), (rules.FavourForPromise, rules.FavourSpentOnPromise, rules.GoodLordshipToKeepPromise));
    }

    [Theory]
    [InlineData(Dignity.Esquire)]
    [InlineData(Dignity.Knight)]
    public void PromiseIsAheadOf_IsTrue_ForAnEsquireAndAKnight(Dignity rank)
    {
        var rules = new PatronageRules();

        Assert.True(rules.PromiseIsAheadOf(rank));
    }

    [Theory]
    [InlineData(Dignity.Commoner)]
    [InlineData(Dignity.Gentleman)]
    public void PromiseIsAheadOf_IsFalse_BelowAnEsquire(Dignity rank)
    {
        var rules = new PatronageRules();

        Assert.False(rules.PromiseIsAheadOf(rank));
    }

    [Theory]
    [InlineData(Dignity.Baron)]
    [InlineData(Dignity.Earl)]
    [InlineData(Dignity.Duke)]
    [InlineData(Dignity.King)]
    public void PromiseIsAheadOf_IsFalse_ForABaronOrGreater(Dignity rank)
    {
        var rules = new PatronageRules();

        Assert.False(rules.PromiseIsAheadOf(rank));
    }
}
