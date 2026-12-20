namespace Bannerlord.Affinities.Domain.Mustering.Port;

/// <summary>
/// Whether a summoned man could come to his lord now: the lord is alive and free, leads a party,
/// and is not shut in a besieged place.
/// </summary>
public interface ISummonsReach
{
    bool CanBeJoined(string lordHeroId);
}
