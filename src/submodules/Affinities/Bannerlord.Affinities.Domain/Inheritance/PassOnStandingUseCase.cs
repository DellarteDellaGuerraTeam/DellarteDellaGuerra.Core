using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Domain.Inheritance;

/// <summary>
/// When the head of a house dies or gives way, the new head takes his place on the ladder as any
/// heir does: gentle blood is inherited, knighthood is not. A head who was never placed on the
/// ladder is a lord born and leaves nothing to pass on, and a new head who already has a place
/// keeps it.
/// </summary>
public sealed class PassOnStandingUseCase
{
    private readonly IStandingRepository _standingRepository;
    private readonly StandingLadder _standingLadder;
    private readonly InheritanceRules _inheritanceRules;

    public PassOnStandingUseCase(
        IStandingRepository standingRepository, StandingLadder standingLadder, InheritanceRules inheritanceRules)
    {
        _standingRepository = standingRepository;
        _standingLadder = standingLadder;
        _inheritanceRules = inheritanceRules;
    }

    /// <summary>Returns the degree the new head was placed at, or null when nothing was passed on.</summary>
    public Dignity? Execute(string formerHeadId, string newHeadId, float day)
    {
        GentryStanding? former = _standingRepository.Find(formerHeadId);

        if (former is null || _standingRepository.Find(newHeadId) is not null)
        {
            return null;
        }

        Dignity heirRank = _inheritanceRules.HeirRankFor(former.Rank);
        _standingLadder.Place(newHeadId, heirRank, day);

        return heirRank;
    }
}
