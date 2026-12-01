using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Domain.Standing;

/// <summary>
/// A baron's place on the ladder is held with a title. A hero who stands as a baron or greater
/// while his house holds no title any more is a knight again: knighthood was his own, the barony
/// was the land's. A hero of no house is left as he is.
/// </summary>
public sealed class LapseBaronyUseCase
{
    private readonly IStandingRepository _standingRepository;
    private readonly IHouseholds _households;
    private readonly IPeerage _peerage;
    private readonly StandingLadder _standingLadder;

    public LapseBaronyUseCase(
        IStandingRepository standingRepository, IHouseholds households, IPeerage peerage, StandingLadder standingLadder)
    {
        _standingRepository = standingRepository;
        _households = households;
        _peerage = peerage;
        _standingLadder = standingLadder;
    }

    /// <summary>Returns the heroes who are knights again.</summary>
    public IReadOnlyList<string> Execute(float day)
    {
        var lowered = new List<string>();

        foreach (GentryStanding standing in _standingRepository.GetAll().ToArray())
        {
            string? clanId = standing.Rank >= Dignity.Baron ? _households.ClanOf(standing.HeroId) : null;

            if (clanId is null || _peerage.PeerageOf(clanId) is not null)
            {
                continue;
            }

            _standingLadder.Place(standing.HeroId, Dignity.Knight, day);
            lowered.Add(standing.HeroId);
        }

        return lowered;
    }
}
