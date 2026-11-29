using Bannerlord.Affinities.Domain.Common;
using DellarteDellaGuerra.Domain.Titles;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class DadgPeerageTests
{
    private const string ClanId = "clan_house";

    private readonly FakeTitleRepository _fakeTitleRepository = new();

    [Fact]
    public void PeerageOf_ReturnsNull_WhenClanHoldsNoTitle()
    {
        Assert.Null(NewPeerage().PeerageOf(ClanId));
    }

    [Theory]
    [InlineData(TitleRank.Baron, Dignity.Baron)]
    [InlineData(TitleRank.Earl, Dignity.Earl)]
    [InlineData(TitleRank.Duke, Dignity.Duke)]
    [InlineData(TitleRank.King, Dignity.King)]
    [InlineData(TitleRank.Emperor, Dignity.King)]
    public void PeerageOf_MapsTheTitleRank_WhenClanHoldsOneTitle(TitleRank rank, Dignity expected)
    {
        _fakeTitleRepository.Add(new Title("title_a", "A", rank, "settlement_a", null), ClanId);

        Assert.Equal(expected, NewPeerage().PeerageOf(ClanId));
    }

    [Fact]
    public void PeerageOf_UsesTheHighestTitle_WhenClanHoldsSeveral()
    {
        _fakeTitleRepository.Add(new Title("title_a", "A", TitleRank.Baron, "settlement_a", null), ClanId);
        _fakeTitleRepository.Add(new Title("title_b", "B", TitleRank.Duke, "settlement_b", null), ClanId);
        _fakeTitleRepository.Add(new Title("title_c", "C", TitleRank.Earl, "settlement_c", null), ClanId);

        Assert.Equal(Dignity.Duke, NewPeerage().PeerageOf(ClanId));
    }

    private DadgPeerage NewPeerage() =>
        new(new SuzeraintyPolicy(_fakeTitleRepository, new FakeFeudalStructure(), new FakeGenealogy()));
}
