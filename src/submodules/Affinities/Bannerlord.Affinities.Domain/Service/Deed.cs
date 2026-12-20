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
    SkirmishWon,

    /// <summary>A duty of an office done, in the sight of the office's patron.</summary>
    DutyDone,

    /// <summary>A duty of an office left undone past its day.</summary>
    DutyNeglected,

    /// <summary>A judgement given for the man of the player's own lord.</summary>
    LordsManMaintained,

    /// <summary>A judgement given against the man of the player's own lord.</summary>
    LordsManFailed,

    /// <summary>A judgement sold, when selling them has become a habit the patron hears of.</summary>
    JusticeSold,

    /// <summary>The player came to the muster of the lord whose livery the player wears, in time.</summary>
    MusterAnswered,

    /// <summary>The player was summoned to that lord's muster and did not come.</summary>
    MusterShirked,

    /// <summary>A judgement given for the player's own lord's house, when it was itself at law.</summary>
    LordsOwnCauseUpheld,

    /// <summary>A judgement given against the player's own lord's house, when it was itself at law.</summary>
    LordsOwnCauseFailed,

    /// <summary>An audit's shortfall laid on the clerk who took it: the duty done, but in part only.</summary>
    ClerkNamed,

    /// <summary>The rents of the poor remitted at the gathering: the patron is the poorer for it.</summary>
    RentsRemitted
}

/// <summary>
/// Something a hero did under the eyes of a patron. The patron is a house, or a see where the
/// Church governs.
/// </summary>
public record Deed(string HeroId, string PatronId, DeedKind Kind, float Day);
