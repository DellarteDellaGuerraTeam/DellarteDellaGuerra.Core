using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Domain.Standing;

/// <summary>
/// A hero's place on the gentry ladder. DistraintFinedUntilDay is set when the hero paid the fine
/// rather than take knighthood, and keeps the question from coming back until that day.
/// </summary>
public record GentryStanding(string HeroId, Dignity Rank, float SinceDay, float? DistraintFinedUntilDay = null);
