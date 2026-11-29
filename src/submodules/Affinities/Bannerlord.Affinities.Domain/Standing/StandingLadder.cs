using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Domain.Standing;

/// <summary>
/// Reads and moves a hero's place on the gentry ladder. A hero without a record is a commoner.
/// </summary>
public sealed class StandingLadder
{
    private readonly IStandingRepository _standingRepository;
    private readonly IStandingHerald _standingHerald;

    public StandingLadder(IStandingRepository standingRepository, IStandingHerald standingHerald)
    {
        _standingRepository = standingRepository;
        _standingHerald = standingHerald;
    }

    public Dignity RankOf(string heroId) =>
        _standingRepository.Find(heroId)?.Rank ?? Dignity.Commoner;

    /// <summary>Raises the hero to the rank, and refuses when the hero already stands as high.</summary>
    public bool Raise(string heroId, Dignity rank, float day)
    {
        Dignity previous = RankOf(heroId);

        if (rank <= previous)
        {
            return false;
        }

        Place(heroId, rank, day);
        _standingHerald.Proclaim(heroId, previous, rank);

        return true;
    }

    /// <summary>Sets the rank outright, up or down, without a proclamation. Used for an heir.</summary>
    public void Place(string heroId, Dignity rank, float day)
    {
        GentryStanding? standing = _standingRepository.Find(heroId);

        _standingRepository.Save(standing is null
            ? new GentryStanding(heroId, rank, day)
            : standing with { Rank = rank, SinceDay = day });
    }
}
