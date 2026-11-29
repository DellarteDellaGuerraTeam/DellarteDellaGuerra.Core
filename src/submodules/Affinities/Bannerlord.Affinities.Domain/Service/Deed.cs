namespace Bannerlord.Affinities.Domain.Service;

public enum DeedKind
{
    BattleWon,
    BattleLost,
    TournamentWon,
    WeekOfService,
    OfficeServed,
    Desertion,
    EarlyDischarge,
    PeaceKept,
    Offering
}

/// <summary>
/// Something a hero did under the eyes of a patron. The patron is a house, or a see where the
/// Church governs.
/// </summary>
public record Deed(string HeroId, string PatronId, DeedKind Kind, float Day);
