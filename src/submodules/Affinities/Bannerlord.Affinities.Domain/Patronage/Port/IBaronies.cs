namespace Bannerlord.Affinities.Domain.Patronage.Port;

/// <summary>
/// The host's feudal titles, as far as a patron's promise needs them: which barony a patron could
/// give away after beating an enemy, the grant itself, and the claim a broken promise leaves.
/// </summary>
public interface IBaronies
{
    /// <summary>A barony the enemy's side holds that the patron could award, or null.</summary>
    string? FindPromisable(string patronClanId, string enemyClanId);

    /// <summary>
    /// Whether the title his house is known by is the only title the enemy holds. A lord never
    /// promises that one, so such an enemy is not an enemy without lands, though he has none to give.
    /// </summary>
    bool HoldsOnlyHouseTitle(string enemyClanId);

    string? NameOf(string titleId);

    /// <summary>The house that holds the seat of the title today, or null when nobody does.</summary>
    string? SeatHolderOf(string titleId);

    /// <summary>Makes the hero the holder of the title. Returns false when it cannot be granted.</summary>
    bool Grant(string titleId, string heroId, float day);

    /// <summary>Leaves the house a weak claim to the title, born of a promise.</summary>
    void GrantPromiseClaim(string titleId, string clanId, string heroId);
}
