using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// Which duties each office lays, in the turn they come, and what manner of thing each is: a court
/// with a case, a fight in the field, or something handed over or paid for at a place.
/// </summary>
public sealed class DutyPlans
{
    private readonly DutyRules _dutyRules;

    public DutyPlans(DutyRules dutyRules)
    {
        _dutyRules = dutyRules;
    }

    public IReadOnlyList<DutyKind> KindsOf(OfficeKind kind) =>
        kind == OfficeKind.Bailiff ? new[] { DutyKind.HoldManorCourt, DutyKind.GatherRents } :
        kind == OfficeKind.Steward ? new[] { DutyKind.AuditAccounts, DutyKind.VictualHousehold } :
        kind == OfficeKind.Constable ? new[] { DutyKind.StrengthenGarrison, DutyKind.SeeToWalls } :
        kind == OfficeKind.JusticeOfThePeace ? new[] { DutyKind.HoldSessions, DutyKind.KeepThePeace } :
        kind == OfficeKind.Sheriff ? new[] { DutyKind.HoldCountyCourt, DutyKind.TakeOutlaw } :
        new[] { DutyKind.RideTheMarch, DutyKind.StrengthenMarchCastle };

    public bool IsCourt(DutyKind kind) =>
        kind == DutyKind.HoldManorCourt || kind == DutyKind.HoldSessions || kind == DutyKind.HoldCountyCourt;

    /// <summary>A duty done by a fight won anywhere in the office's shire, not at a place.</summary>
    public bool IsInTheField(DutyKind kind) =>
        kind == DutyKind.TakeOutlaw || kind == DutyKind.KeepThePeace || kind == DutyKind.RideTheMarch;

    /// <summary>Whether beating a party of a realm at war with the player's, not only bandits, does the duty.</summary>
    public bool CountsEnemies(DutyKind kind) => kind == DutyKind.RideTheMarch;

    public bool WantsFood(DutyKind kind) => kind == DutyKind.VictualHousehold;

    public bool WantsMen(DutyKind kind) => kind == DutyKind.StrengthenGarrison || kind == DutyKind.StrengthenMarchCastle;

    /// <summary>A duty of the rolls, where the officer may keep the rolls true or take pickings for himself.</summary>
    public bool IsOfTheRolls(DutyKind kind) => kind == DutyKind.GatherRents || kind == DutyKind.AuditAccounts;

    /// <summary>What must be handed over or paid for a duty of this kind: food, men or the cost of a repair.</summary>
    public int AmountFor(DutyKind kind) =>
        WantsFood(kind) ? _dutyRules.FoodToVictual :
        WantsMen(kind) ? _dutyRules.MenForGarrison :
        kind == DutyKind.SeeToWalls ? _dutyRules.WallsRepairCost :
        0;
}
