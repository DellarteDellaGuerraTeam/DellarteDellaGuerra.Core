using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// The numbers of an office's duties. A duty is laid FirstDutyAfterDays after the office is taken
/// and then every DutyEveryDays, and must be done within DaysToDo; the player is warned
/// WarningDaysBefore it lapses. A duty that cannot be done when it lapses (its seat besieged or
/// held by an enemy, the player a prisoner) is laid again for DaysToDo more. Done, it earns
/// FavourForDutyDone with the office's patron and the office's perquisites; neglected it costs
/// FavourForNeglect, and NeglectsBeforeTurnedOut neglects in a row lose the office. At court a
/// judgement for the man of the player's own lord earns FavourForMaintainingLordsMan with that
/// lord, one against him costs FavourForFailingLordsMan. A judgement found against the right for a
/// house is sold: the house pays a Douceur and thinks RegardWon better of the player, the loser
/// RegardLost worse; when SoldJudgementsForAHabit of the last JudgementsRemembered were sold, the
/// patron hears of it and FavourForSoldJustice is taken.
/// </summary>
public record DutyRules(
    float FirstDutyAfterDays = 3f,
    float DutyEveryDays = 14f,
    float DaysToDo = 10f,
    float WarningDaysBefore = 2f,
    int FavourForDutyDone = 4,
    int FavourForNeglect = -6,
    int NeglectsBeforeTurnedOut = 2,
    int FavourForMaintainingLordsMan = 5,
    int FavourForFailingLordsMan = -5,
    int FavourForSoldJustice = -8,
    int JudgementsRemembered = 4,
    int SoldJudgementsForAHabit = 2,
    int Douceur = 500,
    int RegardWon = 5,
    int RegardLost = -5,
    int FoodToVictual = 20,
    int MenForGarrison = 10,
    int WallsRepairCost = 1000)
{
    /// <summary>What the office yields its holder each time a duty of it is done.</summary>
    public int PerquisitesOf(OfficeKind kind) =>
        kind == OfficeKind.Bailiff ? 150 :
        kind == OfficeKind.Steward ? 400 :
        kind == OfficeKind.Constable ? 400 :
        kind == OfficeKind.JusticeOfThePeace ? 300 :
        kind == OfficeKind.Sheriff ? 600 :
        600;

    /// <summary>What an officer can take for himself on top of the perquisites, by winking at the reeve's rolls.</summary>
    public int PickingsOf(OfficeKind kind) => PerquisitesOf(kind);
}
