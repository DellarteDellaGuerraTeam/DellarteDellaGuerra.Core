using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Standing.Port;

/// <summary>The houses of the host's world that open a campaign below a knight's degree.</summary>
public interface ILesserGentry
{
    /// <summary>The houses whose heads begin the campaign as esquires.</summary>
    IReadOnlyList<string> GetEsquireHouses();
}
