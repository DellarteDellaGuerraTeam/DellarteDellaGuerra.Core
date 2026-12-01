namespace Bannerlord.Affinities.Domain.Service;

/// <summary>What each kind of deed is worth in a patron's favour.</summary>
public sealed class DeedTariff
{
    public int FavourFor(DeedKind kind) =>
        kind == DeedKind.BattleWon ? 8 :
        kind == DeedKind.SkirmishWon ? 8 :
        kind == DeedKind.BattleLost ? 3 :
        kind == DeedKind.TournamentWon ? 6 :
        kind == DeedKind.WeekOfService ? 4 :
        kind == DeedKind.OfficeServed ? 6 :
        kind == DeedKind.Desertion ? -25 :
        kind == DeedKind.EarlyDischarge ? -10 :
        kind == DeedKind.PeaceKept ? 3 :
        kind == DeedKind.Offering ? 5 :
        0;
}
