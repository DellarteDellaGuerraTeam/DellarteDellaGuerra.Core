namespace Bannerlord.Affinities.Domain.Duties.Port;

/// <summary>
/// Whether a band worth fighting is abroad in a shire now: outlaws, or the party of a realm at war
/// with a house, of at least so many men.
/// </summary>
public interface IOutlawsAbroad
{
    bool OutlawBandIn(string shireId, int atLeast);
    bool EnemyBandIn(string clanId, string shireId, int atLeast);
}
