using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;

namespace Bannerlord.Affinities.Domain.Standing;

/// <summary>
/// The top of the ladder: a hero whose house has come to hold a feudal title, by whatever road,
/// is a baron.
/// </summary>
public sealed class EnnobleUseCase
{
    private readonly StandingLadder _standingLadder;
    private readonly IPeerage _peerage;

    public EnnobleUseCase(StandingLadder standingLadder, IPeerage peerage)
    {
        _standingLadder = standingLadder;
        _peerage = peerage;
    }

    /// <summary>Returns whether the hero was raised to baron just now.</summary>
    public bool Execute(string heroId, string clanId, float day)
    {
        if (_peerage.PeerageOf(clanId) is null)
        {
            return false;
        }

        return _standingLadder.Raise(heroId, Dignity.Baron, day);
    }
}
