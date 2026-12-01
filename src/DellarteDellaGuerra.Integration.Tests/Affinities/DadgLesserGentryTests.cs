using DellarteDellaGuerra.Domain.Titles;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class DadgLesserGentryTests
{
    private readonly FakeTitleRepository _fakeTitleRepository = new();
    private readonly FakeHouseSeats _fakeHouseSeats = new();

    [Fact]
    public void GetEsquireHouses_ListsAHouse_WhenItHoldsNoTitleAndNoTownOrCastle()
    {
        _fakeHouseSeats.Add("clan_stourton", 0);

        Assert.Equal(new[] { "clan_stourton" }, NewLesserGentry().GetEsquireHouses());
    }

    [Fact]
    public void GetEsquireHouses_LeavesOutAHouse_WhenItHoldsATitle()
    {
        _fakeHouseSeats.Add("clan_titled", 0);
        _fakeTitleRepository.Add(new Title("barony_a", "A", TitleRank.Baron, "settlement_a", null), "clan_titled");

        Assert.Empty(NewLesserGentry().GetEsquireHouses());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void GetEsquireHouses_LeavesOutAHouse_WhenItHoldsATownOrCastle(int seats)
    {
        _fakeHouseSeats.Add("clan_landed", seats);

        Assert.Empty(NewLesserGentry().GetEsquireHouses());
    }

    [Fact]
    public void GetEsquireHouses_ListsOnlyTheLesserHouses_WhenTheRealmsHaveBothKinds()
    {
        _fakeHouseSeats.Add("clan_york", 8);
        _fakeHouseSeats.Add("clan_berkeley", 0);
        _fakeHouseSeats.Add("clan_percy", 2);
        _fakeHouseSeats.Add("clan_home", 0);
        _fakeTitleRepository.Add(new Title("kingdom_a", "A", TitleRank.King, "settlement_a", null), "clan_york");
        _fakeTitleRepository.Add(new Title("county_b", "B", TitleRank.Earl, "settlement_b", null), "clan_percy");

        Assert.Equal(new[] { "clan_berkeley", "clan_home" }, NewLesserGentry().GetEsquireHouses());
    }

    [Fact]
    public void GetEsquireHouses_IsEmpty_WhenTheCampaignKnowsNoHouses()
    {
        Assert.Empty(NewLesserGentry().GetEsquireHouses());
    }

    private DadgLesserGentry NewLesserGentry() =>
        new(new SuzeraintyPolicy(_fakeTitleRepository, new FakeFeudalStructure(), new FakeGenealogy()), _fakeHouseSeats);
}
