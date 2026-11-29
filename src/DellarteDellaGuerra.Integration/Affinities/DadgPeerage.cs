using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using DellarteDellaGuerra.Domain.Titles;
using DellarteDellaGuerra.Domain.Titles.Model;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>A house's peerage is the rank of the highest title it holds; a house with no title has none.</summary>
public sealed class DadgPeerage : IPeerage
{
    private readonly SuzeraintyPolicy _suzeraintyPolicy;

    public DadgPeerage(SuzeraintyPolicy suzeraintyPolicy)
    {
        _suzeraintyPolicy = suzeraintyPolicy;
    }

    public Dignity? PeerageOf(string clanId)
    {
        TitleRank? rank = _suzeraintyPolicy.GetPrimaryTitle(clanId)?.Rank;

        return rank is null ? null
            : rank == TitleRank.Baron ? Dignity.Baron
            : rank == TitleRank.Earl ? Dignity.Earl
            : rank == TitleRank.Duke ? Dignity.Duke
            : Dignity.King;
    }
}
