namespace Bannerlord.Affinities.Domain.Service;

public enum DeedKind
{
    /// <summary>A battle won beside a lord in which a house of the map was beaten. It opens knighthood.</summary>
    BattleWon,
    BattleLost,
    TournamentWon,
    WeekOfService,
    OfficeServed,
    Desertion,
    EarlyDischarge,
    PeaceKept,
    Offering,

    /// <summary>
    /// A fight won beside a lord in which no house of the map was beaten: bandits, mostly. The
    /// lord thinks as well of it as of a battle, but it makes no knight.
    /// </summary>
    SkirmishWon
}

/// <summary>
/// Something a hero did under the eyes of a patron. The patron is a house, or a see where the
/// Church governs.
/// </summary>
public record Deed(string HeroId, string PatronId, DeedKind Kind, float Day);
