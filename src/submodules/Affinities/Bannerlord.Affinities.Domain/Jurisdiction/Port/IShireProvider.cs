using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Jurisdiction.Port;

/// <summary>
/// The host's shires. The host hands back the same list for as long as nothing changed, and a new
/// list when a crown, a palatine lord or the map itself did.
/// </summary>
public interface IShireProvider
{
    IReadOnlyList<Shire> GetShires();
}
