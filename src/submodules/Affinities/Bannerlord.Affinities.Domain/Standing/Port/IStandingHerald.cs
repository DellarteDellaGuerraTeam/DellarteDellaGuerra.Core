using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Domain.Standing.Port;

/// <summary>Makes a change of degree known to the world.</summary>
public interface IStandingHerald
{
    void Proclaim(string heroId, Dignity previous, Dignity current);
}
