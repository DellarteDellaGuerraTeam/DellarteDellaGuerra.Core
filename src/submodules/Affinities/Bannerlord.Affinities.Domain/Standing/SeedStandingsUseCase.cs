using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Domain.Standing;

/// <summary>
/// Opens a campaign with the lesser gentry in their place: the head of each house the host names
/// is put on the ladder as an esquire. A head who already has a place keeps it, and the exempt
/// house is left alone, because the player makes his own way up.
/// </summary>
public sealed class SeedStandingsUseCase
{
    private readonly ILesserGentry _lesserGentry;
    private readonly IHouseholds _households;
    private readonly IStandingRepository _standingRepository;
    private readonly StandingLadder _standingLadder;

    public SeedStandingsUseCase(
        ILesserGentry lesserGentry,
        IHouseholds households,
        IStandingRepository standingRepository,
        StandingLadder standingLadder)
    {
        _lesserGentry = lesserGentry;
        _households = households;
        _standingRepository = standingRepository;
        _standingLadder = standingLadder;
    }

    /// <summary>Returns how many heads were placed as esquires.</summary>
    public int Execute(string? exemptClanId, float day)
    {
        int placed = 0;

        foreach (string clanId in _lesserGentry.GetEsquireHouses())
        {
            string? headId = clanId == exemptClanId ? null : _households.HeadOf(clanId);

            if (headId is null || _standingRepository.Find(headId) is not null)
            {
                continue;
            }

            _standingLadder.Place(headId, Dignity.Esquire, day);
            placed++;
        }

        return placed;
    }
}
