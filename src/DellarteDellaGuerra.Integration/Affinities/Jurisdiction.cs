using Bannerlord.Affinities.Domain.Jurisdiction;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// How one group of titles is governed, as configured: who takes its farm, and whether it is a
/// march. It applies to the group and to every group below it.
/// </summary>
public record Jurisdiction(string TitleId, JurisdictionKind Kind, string? SeeId, string? SeeName, bool IsMarch);
