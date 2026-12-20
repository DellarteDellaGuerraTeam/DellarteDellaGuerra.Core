using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// The numbers of an office's duties. A duty is laid FirstDutyAfterDays after the office is taken
/// and then every DutyEveryDays, and must be done within DaysToDo; the player is warned
/// WarningDaysBefore it lapses. A duty that cannot be done when it lapses is not neglect: with the
/// player a prisoner it is laid again for DaysToDo more; at a place besieged, raided or held by an
/// enemy it is set aside and the next is laid in its turn. Done, it earns
/// FavourForDutyDone with the office's patron and the office's perquisites; neglected it costs
/// FavourForNeglect, and NeglectsBeforeTurnedOut neglects in a row lose the office. At court a
/// judgement for the man of the player's own lord earns FavourForMaintainingLordsMan with that
/// lord, one against him costs FavourForFailingLordsMan. A judgement found against the right for a
/// house is sold: the house pays a Douceur and thinks RegardWon better of the player, the loser
/// RegardLost worse; when SoldJudgementsForAHabit of the last JudgementsRemembered were sold, the
/// patron hears of it and FavourForSoldJustice is taken; pickings taken from the rolls count as
/// a sale, and the last duties of the one office are counted. A duty of the field needs a beaten
/// band of OutlawBandAtLeast men, and lapses without blame when no such band is abroad.
/// An audit finds a shortfall: made good from the officer's purse (ShortfallToMakeGood) it is a
/// duty done; laid on the clerk who took it, it earns FavourForClerkNamed and the place's notable
/// (else its lord) thinks RegardLost worse of him. Remitting the rents of the poor costs
/// FavourForRentsRemitted with the patron and wins RegardWon with the village's notable. A man
/// turned out for neglect is not heard by that patron for that office for BarredForNeglectDays.
/// A case between the tenants of two places is sold for a TenantsGift.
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
    int WallsRepairCost = 1000,
    int OutlawBandAtLeast = 10,
    int ShortfallToMakeGood = 300,
    int FavourForClerkNamed = 2,
    int FavourForRentsRemitted = -2,
    float BarredForNeglectDays = FeudalYear.Days,
    int TenantsGift = 100)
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
