using System;
using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Jurisdiction;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// How one group of titles is governed, as configured: who takes its farm, and whether it is a
/// march. It applies to the group and to every group below it. IsPalatinate marks church land
/// held as a county palatine, not as a lesser liberty.
/// </summary>
public record Jurisdiction(
    string TitleId, JurisdictionKind Kind, string? SeeId, string? SeeName, bool IsMarch, bool IsPalatinate = false)
{
    /// <summary>
    /// The villages a carved liberty gives back to the shire it was carved out of. They are bound
    /// to the liberty's seat on the map, but were never its land.
    /// </summary>
    public IReadOnlyList<string> LayVillageIds { get; init; } = Array.Empty<string>();
}
