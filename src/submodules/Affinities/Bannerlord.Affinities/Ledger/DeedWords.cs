using Bannerlord.Affinities.Domain.Service;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// The words the ledger gives each kind of deed, so the recent deeds on the Standing page and the
/// favour won and spent on the Service page name a deed alike.
/// </summary>
public sealed class DeedWords
{
    public string Describe(DeedKind kind) =>
        kind == DeedKind.BattleWon ? "A battle won" :
        kind == DeedKind.SkirmishWon ? "A skirmish won, no lord's men beaten" :
        kind == DeedKind.BattleLost ? "A battle lost, but fought" :
        kind == DeedKind.TournamentWon ? "A tournament won" :
        kind == DeedKind.WeekOfService ? "A week of service" :
        kind == DeedKind.OfficeServed ? "An office served out" :
        kind == DeedKind.Desertion ? "Desertion" :
        kind == DeedKind.EarlyDischarge ? "Service cut short" :
        kind == DeedKind.PeaceKept ? "The peace kept" :
        "An offering";
}
