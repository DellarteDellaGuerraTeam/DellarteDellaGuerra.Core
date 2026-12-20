namespace Bannerlord.Affinities.Affairs;

/// <summary>What the player's clan does about realms: which one it is in, and hiring or swearing.</summary>
public interface IPlayerRealm
{
    /// <summary>The id of the realm the player's clan is in, or null when it has none.</summary>
    string? CurrentRealmId();

    /// <summary>Whether the player's clan is in its realm for wages rather than sworn to it.</summary>
    bool ServesForWages();

    /// <summary>Takes the player's clan into the realm as a mercenary, the lord paying the wage himself.</summary>
    void HireAsMercenaryOf(string realmId);

    /// <summary>Swears the player's clan to the realm, in place of its hire.</summary>
    void SwearTo(string realmId);

    /// <summary>Ends the player clan's hire as a mercenary.</summary>
    void LeaveHire();
}
