using Bannerlord.Affinities.Domain.Duties;

namespace Bannerlord.Affinities.Domain.Service;

/// <summary>
/// What each kind of deed is worth in a patron's favour. The deeds of an office's duties are
/// worth what the duty rules say, so those numbers live in one place.
/// </summary>
public sealed class DeedTariff
{
    private readonly DutyRules _dutyRules;

    public DeedTariff()
        : this(new DutyRules())
    {
    }

    public DeedTariff(DutyRules dutyRules)
    {
        _dutyRules = dutyRules;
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
        kind == DeedKind.JusticeSold ? _dutyRules.FavourForSoldJustice :
        0;
}
