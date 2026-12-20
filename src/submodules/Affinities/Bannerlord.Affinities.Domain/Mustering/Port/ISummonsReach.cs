namespace Bannerlord.Affinities.Domain.Mustering.Port;

/// <summary>
/// Whether a summoned man could come to his lord now: the lord is alive and free, leads a party,
/// and is neither shut in a besieged place nor at sea.
/// </summary>
public interface ISummonsReach
{
    bool CanBeJoined(string lordHeroId);
}
