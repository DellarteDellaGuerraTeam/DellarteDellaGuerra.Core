namespace Bannerlord.Affinities.Domain.Jurisdiction;

/// <summary>
/// What counts toward power in a shire, and the cut each government takes of its revenue.
/// </summary>
public record PowerRules(
    int RentPerPoint = 1000,
    float TownSeatPoints = 15f,
    float CastleSeatPoints = 10f,
    float PalatineRightPoints = 40f,
    float RetainerShare = 0.5f,
    float DominanceShare = 0.35f,
    float DominanceLead = 1.25f,
    float FarmRate = 0.15f,
    float SheriffShare = 0.33f,
    float DouceurRate = 0.05f);
