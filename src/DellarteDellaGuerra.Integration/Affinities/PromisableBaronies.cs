using System;
using System.Linq;
using DellarteDellaGuerra.Domain.Titles;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Domain.Titles.Port;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// Picks the barony a lord can promise a follower out of his enemy's lands: one of the enemy's
/// lesser baronies, never the title the enemy's house is known by, and never one the lord claims
/// for himself.
/// </summary>
public sealed class PromisableBaronies
{
    private readonly ITitleRepository _titleRepository;
    private readonly IClaimRepository _claimRepository;
    private readonly SuzeraintyPolicy _suzeraintyPolicy;

    public PromisableBaronies(
        ITitleRepository titleRepository, IClaimRepository claimRepository, SuzeraintyPolicy suzeraintyPolicy)
    {
        _titleRepository = titleRepository;
        _claimRepository = claimRepository;
        _suzeraintyPolicy = suzeraintyPolicy;
    }

    public string? Find(string patronClanId, string enemyClanId)
    {
        string? primaryTitleId = _suzeraintyPolicy.GetPrimaryTitle(enemyClanId)?.Id;
        var claimedByPatron = _claimRepository.GetClaimsFor(patronClanId).Select(claim => claim.TitleId).ToList();

        return _titleRepository.GetTitlesByClan(enemyClanId)
            .Where(title => title.Rank == TitleRank.Baron
                            && !string.IsNullOrEmpty(title.SeatSettlementId)
                            && title.Id != primaryTitleId
                            && !claimedByPatron.Contains(title.Id))
            .OrderBy(title => title.Id, StringComparer.Ordinal)
            .FirstOrDefault()
            ?.Id;
    }

    /// <summary>
    /// Whether the title the enemy's house is known by, the one title never promised, is the only
    /// title he holds.
    /// </summary>
    public bool HoldsOnlyHouseTitle(string enemyClanId)
    {
        string? primaryTitleId = _suzeraintyPolicy.GetPrimaryTitle(enemyClanId)?.Id;

        return primaryTitleId is not null
               && _titleRepository.GetTitlesByClan(enemyClanId).All(title => title.Id == primaryTitleId);
    }
}
