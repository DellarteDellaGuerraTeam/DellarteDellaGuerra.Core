using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Domain.Standing;

/// <summary>
/// The degree of a whole house: the higher of its head's place on the gentry ladder and the
/// peerage its titles give it. A house whose head never climbed the ladder is a lord born, so it
/// counts as a knight's house when it holds no title.
/// </summary>
public sealed class DignityRoll
{
    private readonly IStandingRepository _standingRepository;
    private readonly IHouseholds _households;
    private readonly IPeerage _peerage;

    public DignityRoll(IStandingRepository standingRepository, IHouseholds households, IPeerage peerage)
    {
        _standingRepository = standingRepository;
        _households = households;
        _peerage = peerage;
    }

    public Dignity Of(string clanId)
    {
        string? headId = _households.HeadOf(clanId);
        GentryStanding? standing = headId is null ? null : _standingRepository.Find(headId);
        Dignity gentry = standing?.Rank ?? Dignity.Knight;
        Dignity? peerage = _peerage.PeerageOf(clanId);

        return peerage is not null && peerage > gentry ? peerage.Value : gentry;
    }
}
