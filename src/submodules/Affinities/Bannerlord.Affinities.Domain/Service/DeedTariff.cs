using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Mustering;

namespace Bannerlord.Affinities.Domain.Service;

/// <summary>
/// What each kind of deed is worth in a patron's favour. The deeds of an office's duties and of a
/// lord's muster are worth what the duty rules and the muster rules say, so those numbers live in
/// one place each.
/// </summary>
public sealed class DeedTariff
{
    private readonly DutyRules _dutyRules;
    private readonly MusterRules _musterRules;

    public DeedTariff(DutyRules dutyRules, MusterRules musterRules)
    {
        _dutyRules = dutyRules;
        _musterRules = musterRules;
    }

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
        kind == DeedKind.DutyDone ? _dutyRules.FavourForDutyDone :
        kind == DeedKind.DutyNeglected ? _dutyRules.FavourForNeglect :
        kind == DeedKind.LordsManMaintained ? _dutyRules.FavourForMaintainingLordsMan :
        kind == DeedKind.LordsManFailed ? _dutyRules.FavourForFailingLordsMan :
        kind == DeedKind.LordsOwnCauseUpheld ? _dutyRules.FavourForMaintainingLordsMan :
        kind == DeedKind.LordsOwnCauseFailed ? _dutyRules.FavourForFailingLordsMan :
        kind == DeedKind.ClerkNamed ? _dutyRules.FavourForClerkNamed :
        kind == DeedKind.RentsRemitted ? _dutyRules.FavourForRentsRemitted :
        kind == DeedKind.JusticeSold ? _dutyRules.FavourForSoldJustice :
        kind == DeedKind.MusterAnswered ? _musterRules.FavourForAnswering :
        kind == DeedKind.MusterShirked ? _musterRules.FavourForShirking :
        0;
}
