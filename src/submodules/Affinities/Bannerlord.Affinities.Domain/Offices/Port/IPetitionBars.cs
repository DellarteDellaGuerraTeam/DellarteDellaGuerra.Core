namespace Bannerlord.Affinities.Domain.Offices.Port;

/// <summary>
/// The houses a patron will not hear for an office, until a day: a man he turned out of it for
/// neglect. A bar is lifted on its day.
/// </summary>
public interface IPetitionBars
{
    /// <summary>The day until which the patron will not hear the house for the office, or null when he will.</summary>
    float? BarredUntil(string clanId, string officeId, string patronId);

    void Bar(string clanId, string officeId, string patronId, float untilDay);

    /// <summary>Lifts every bar whose day has come.</summary>
    void LiftBy(float day);
}
