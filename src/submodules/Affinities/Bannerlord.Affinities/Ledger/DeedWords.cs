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
        kind == DeedKind.DutyDone ? "A duty of office done" :
        kind == DeedKind.DutyNeglected ? "A duty of office neglected" :
        kind == DeedKind.LordsManMaintained ? "Your lord's man upheld at law" :
        kind == DeedKind.LordsManFailed ? "Your lord's man found against at law" :
        kind == DeedKind.LordsOwnCauseUpheld ? "Your lord's own cause upheld at law" :
        kind == DeedKind.LordsOwnCauseFailed ? "Your lord's own cause found against at law" :
        kind == DeedKind.JusticeSold ? "Known to be corrupt in office" :
        kind == DeedKind.ClerkNamed ? "A shortfall laid on the clerk who took it" :
        kind == DeedKind.RentsRemitted ? "The rents of the poor remitted" :
        kind == DeedKind.MusterAnswered ? "A call to arms answered" :
        kind == DeedKind.MusterShirked ? "A call to arms not answered" :
        "An offering";
}
