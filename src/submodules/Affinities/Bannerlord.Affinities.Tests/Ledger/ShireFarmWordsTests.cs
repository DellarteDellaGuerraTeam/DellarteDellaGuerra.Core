using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Ledger;
using Xunit;

namespace Bannerlord.Affinities.Tests.LedgerTests;

public class ShireFarmWordsTests
{
    private readonly ShireFarmWords _shireFarmWords = new(new PowerRules());

    [Fact]
    public void For_NamesOnePlaceAndSaysItsTaxes()
    {
        Assert.Equal(
            "As lord of Evershot you pay the Crown the farm of the shire: 15 in the 100 of its taxes.",
            _shireFarmWords.For("the Crown", new[] { "Evershot" }));
    }

    [Fact]
    public void For_NamesTwoPlacesWithAnAnd()
    {
        Assert.Equal(
            "As lord of Evershot and Sherborne you pay Percy the farm of the shire: 15 in the 100 of their taxes.",
            _shireFarmWords.For("Percy", new[] { "Evershot", "Sherborne" }));
    }

    [Fact]
    public void For_NamesThreePlacesInFull()
    {
        string words = _shireFarmWords.For("Percy", new[] { "Evershot", "Sherborne", "Yeovil" });

        Assert.StartsWith("As lord of Evershot, Sherborne and Yeovil you pay", words);
    }

    [Fact]
    public void For_NamesThreePlacesThenCountsTheRest()
    {
        string words = _shireFarmWords.For("Percy", new[] { "A", "B", "C", "D", "E", "F" });

        Assert.StartsWith("As lord of A, B, C and 3 more you pay", words);
    }

    [Fact]
    public void For_TakesThePercentageFromTheRule()
    {
        var words = new ShireFarmWords(new PowerRules(FarmRate: 0.2f));

        Assert.Contains("20 in the 100", words.For("Percy", new[] { "Evershot" }));
    }

    [Fact]
    public void For_FitsTwoLinesOfTheLedger_WhenSixPlacesAndALongNameAreGiven()
    {
        string words = _shireFarmWords.For("the Bishop of Winchester", new[] { "Evershot", "Sherborne", "Yeovil", "D", "E", "F" });

        Assert.True(words.Length <= 140, words.Length + ": " + words);
    }

    [Fact]
    public void Rows_AreLeftOut_WhenThePlayerPaysNoFarm()
    {
        Assert.Empty(_shireFarmWords.Rows(new List<FarmShare>()));
    }

    [Fact]
    public void Rows_OpenWithAHeading_AndHaveOneRowForEachShare()
    {
        var shares = new List<FarmShare>
        {
            new("Essex", "the Crown", new[] { "Evershot" }),
            new("Kent", "Percy", new[] { "Yeovil", "Sherborne" })
        };

        IReadOnlyList<LedgerRow> rows = _shireFarmWords.Rows(shares);

        Assert.Equal(("The farm you pay", true), (rows[0].Title, rows[0].IsHeading));
        Assert.Equal(new[] { "Essex", "Kent" }, rows.Skip(1).Select(row => row.Title));
        Assert.Equal(_shireFarmWords.For("Percy", new[] { "Yeovil", "Sherborne" }), rows[2].Detail);
    }
}
