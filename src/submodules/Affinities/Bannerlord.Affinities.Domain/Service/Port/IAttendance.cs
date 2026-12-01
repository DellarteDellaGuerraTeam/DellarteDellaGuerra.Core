namespace Bannerlord.Affinities.Domain.Service.Port;

/// <summary>
/// Whether a soldier is with the lord he serves: at his side on the march or under his roof. A
/// lord who leads no men in the field keeps no company for a soldier to be with.
/// </summary>
public interface IAttendance
{
    bool IsAttending(string heroId, string lordHeroId);

    bool KeepsCompany(string lordHeroId);

    /// <summary>Whether the soldier is held a prisoner, and so can be with nobody.</summary>
    bool IsHeld(string heroId);
}
