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
}
