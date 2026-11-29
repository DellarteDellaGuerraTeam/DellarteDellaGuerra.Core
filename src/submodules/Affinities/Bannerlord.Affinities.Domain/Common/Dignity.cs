namespace Bannerlord.Affinities.Domain.Common;

/// <summary>
/// A person's degree, lowest first. Commoner to Knight are the gentry rungs a hero climbs through
/// this module; Baron and above are peerage ranks that come with a feudal title.
/// </summary>
public enum Dignity
{
    Commoner,
    Gentleman,
    Esquire,
    Knight,
    Baron,
    Earl,
    Duke,
    King
}
