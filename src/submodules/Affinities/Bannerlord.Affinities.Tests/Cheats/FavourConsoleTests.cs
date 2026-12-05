using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.CheatsTests;

public class FavourConsoleTests
{
    private readonly Rig _rig = new();
    private readonly FavourConsole _favourConsole;

    public FavourConsoleTests()
    {
        var campaignLookup = new CampaignLookup();
        _rig.World.AddHouse("clan_percy", "percy");

        // The offers play no part in refusing an id or in setting a lord's name.
        _favourConsole = new FavourConsole(
            campaignLookup, _rig.Favour, _rig.FavourBook, _rig.GoodLordshipLedger, _rig.RecordDeed, null!,
            new KnownIds(campaignLookup, _rig.World, _rig.ShireMap));
    }

    [Fact]
    public void SetGoodLordship_RefusesAnIdThatNamesNoHouse_AndWritesNoScore()
    {
        string answer = _favourConsole.SetGoodLordship(new List<string> { "player", "90" });

        Assert.Equal("No house called 'player'.", answer);
        Assert.Null(_rig.GoodLordshipLedger.Find("player"));
    }

    [Fact]
    public void SetGoodLordship_SetsTheScore_WhenTheIdNamesAHouse()
    {
        string answer = _favourConsole.SetGoodLordship(new List<string> { "clan_percy", "90" });

        Assert.Equal("Good lordship of clan_percy is now 90.", answer);
        Assert.Equal(90, _rig.GoodLordshipLedger.Find("clan_percy"));
    }

    [Fact]
    public void SetGoodLordship_AnswersWithItsUsage_WhenTheScoreIsNoNumber()
    {
        string answer = _favourConsole.SetGoodLordship(new List<string> { "clan_percy", "high" });

        Assert.Equal("Usage: affinities.set_good_lordship <clanId> <0-100>", answer);
    }

    [Fact]
    public void SetFavour_RefusesAnIdThatNamesNeitherAHouseNorASee()
    {
        string answer = _favourConsole.SetFavour(new List<string> { "player", "60" });

        Assert.Equal("No house or see called 'player'.", answer);
    }

    [Fact]
    public void Deed_RefusesAnIdThatNamesNeitherAHouseNorASee_AndRecordsNoDeed()
    {
        string answer = _favourConsole.Deed(new List<string> { "BattleWon", "player" });

        Assert.Equal("No house or see called 'player'.", answer);
        Assert.Empty(_rig.DeedLog.Deeds);
    }

    [Fact]
    public void Victory_RefusesAnIdThatNamesNoHouse_AndRecordsNoDeed()
    {
        string answer = _favourConsole.Victory(new List<string> { "player" });

        Assert.Equal("No house called 'player'.", answer);
        Assert.Empty(_rig.DeedLog.Deeds);
    }

    [Fact]
    public void Victory_AnswersWithItsUsage_WhenNoLordIsNamed()
    {
        string answer = _favourConsole.Victory(new List<string>());

        Assert.Equal("Usage: affinities.victory <lordClanId>", answer);
    }
}
