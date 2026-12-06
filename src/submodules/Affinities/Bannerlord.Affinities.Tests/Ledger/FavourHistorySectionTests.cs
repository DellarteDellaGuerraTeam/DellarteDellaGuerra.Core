using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Ledger;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.LedgerTests;

public class FavourHistorySectionTests
{
    private readonly Rig _rig = new();
    private readonly FavourHistorySection _favourHistorySection;

    public FavourHistorySectionTests()
    {
        var names = new Names(new CampaignLookup(), _rig.ShireMap, new PlaceNames());
        _favourHistorySection = new FavourHistorySection(_rig.FavourHistory, new DeedWords(), names, new FakeCalendar());
    }

    private void Remember(int before, int after, FavourCause cause, DeedKind? deed = null, float day = 1f) =>
        _rig.FavourHistory.Record(new FavourChange("hero", "lord", before, after, cause, deed, day));

    private List<LedgerRow> Entries() => _favourHistorySection.Rows("hero").Where(row => !row.IsHeading).ToList();

    [Fact]
    public void Rows_AreLeftOut_WhenNothingIsRemembered()
    {
        Assert.Empty(_favourHistorySection.Rows("hero"));
    }

    [Fact]
    public void Rows_OpenWithTheHeading_WhenAChangeIsRemembered()
    {
        Remember(0, 8, FavourCause.Deed, DeedKind.BattleWon);

        LedgerRow heading = _favourHistorySection.Rows("hero")[0];

        Assert.Equal(("Favour won and spent", true), (heading.Title, heading.IsHeading));
    }

    [Fact]
    public void Rows_ShowTheNewestEightChanges_NewestFirst()
    {
        for (int day = 1; day <= 10; day++)
        {
            Remember(day, day + 1, FavourCause.Console, day: day);
        }

        IEnumerable<string> values = Entries().Select(row => row.Detail.Substring(row.Detail.LastIndexOf("From")));

        Assert.Equal(
            new[] { 10, 9, 8, 7, 6, 5, 4, 3 }.Select(before => "From " + before + " to " + (before + 1) + "."),
            values);
    }

    [Fact]
    public void Rows_NameTheCauseThePatronTheDayAndTheChange()
    {
        Remember(60, 35, FavourCause.Deed, DeedKind.Desertion, 12f);

        LedgerRow row = Assert.Single(Entries());

        Assert.Equal("Desertion", row.Title);
        Assert.Equal("With lord, day 12. From 60 to 35.", row.Detail);
        Assert.Equal("-25", row.Value);
    }

    [Fact]
    public void Rows_SignAGainWithAPlus()
    {
        Remember(0, 8, FavourCause.Deed, DeedKind.BattleWon);

        Assert.Equal("+8", Assert.Single(Entries()).Value);
    }

    [Theory]
    [InlineData(DeedKind.BattleWon)]
    [InlineData(DeedKind.Offering)]
    [InlineData(DeedKind.EarlyDischarge)]
    public void Rows_NameADeedInTheWordsOfTheRecentDeeds(DeedKind kind)
    {
        Remember(10, 20, FavourCause.Deed, kind);

        Assert.Equal(new DeedWords().Describe(kind), Assert.Single(Entries()).Title);
    }

    [Theory]
    [InlineData(FavourCause.Knighthood, "Knighthood at his hand")]
    [InlineData(FavourCause.Office, "An office asked and given")]
    [InlineData(FavourCause.Manor, "A manor asked and given")]
    [InlineData(FavourCause.Promise, "A barony promised")]
    [InlineData(FavourCause.IndentureBroken, "Your indenture broken")]
    [InlineData(FavourCause.ReleaseGranted, "Released from your indenture at your asking")]
    [InlineData(FavourCause.Inheritance, "Inherited from the last head of your house")]
    [InlineData(FavourCause.Console, "Set by console")]
    public void Rows_NameEveryOtherCauseInPlainWords(FavourCause cause, string words)
    {
        Remember(60, 40, cause);

        Assert.Equal(words, Assert.Single(Entries()).Title);
    }

    [Fact]
    public void Rows_ShowOnlyTheHerosOwnChanges()
    {
        _rig.FavourHistory.Record(new FavourChange("someone", "lord", 0, 8, FavourCause.Deed, DeedKind.BattleWon, 1f));

        Assert.Empty(_favourHistorySection.Rows("hero"));
    }
}
