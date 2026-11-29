namespace Bannerlord.Affinities.Domain.Service;

/// <summary>
/// A hero serving in a lord's company as a soldier. LastAttendedDay is the last day the soldier
/// was found with the lord; DaysServed counts the days of this enlistment only.
/// </summary>
public record Enlistment(
    string HeroId,
    string LordHeroId,
    string LordClanId,
    float SinceDay,
    float LastAttendedDay,
    int DaysServed);
