using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// The numbers of the quarrels between neighbouring houses. Each week a realm falls into a new
/// quarrel with the chance <see cref="ChanceARealmAWeek"/> (in hundredths), while it has fewer than
/// <see cref="MostOpenInARealm"/> open and the shire fewer than <see cref="MostOpenInAShire"/>. A
/// quarrel between other houses is settled <see cref="SettleAfterDays"/> to that and
/// <see cref="SettleSpreadDays"/> more days after it began, and every quarrel is over
/// <see cref="LastsDays"/> days after it began. The weight of a side is its lord's power in the
/// shire, with <see cref="SheriffWeight"/> or <see cref="JusticeWeight"/> more when its house or lord
/// holds the sheriff's or the justice's place there; no side's chance falls below
/// <see cref="LeastChance"/> hundredths, for the law is never quite certain. The winner's lord's
/// good lordship moves by <see cref="WinnerLordship"/>, the loser's by <see cref="LoserLordship"/>.
/// The player is drawn in with the chance <see cref="ChanceForThePlayerAWeek"/>, into one quarrel
/// at a time and a new one no sooner than <see cref="PlayerQuarrelEveryDays"/> after the last.
/// What each of his choices costs and earns is here too. A love-day costs half of what maintaining
/// would. The rents or fee of a holding the player loses at law, or lets lie, are kept by the other
/// house for <see cref="ForfeitSeasonDays"/> more. A messenger whose quarrel waits on the player's
/// lord comes back every <see cref="AskedLordCheckDays"/> to ask whether he still waits; a house
/// that seeks his fee and is told to wait sends again no sooner than <see cref="SuitorWaitDays"/>.
/// </summary>
public record QuarrelRules(
    int ChanceARealmAWeek = 40,
    int MostOpenInARealm = 3,
    int MostOpenInAShire = 1,
    float SettleAfterDays = 7f,
    int SettleSpreadDays = 8,
    float LastsDays = 21f,
    float SheriffWeight = 10f,
    float JusticeWeight = 6f,
    int LeastChance = 10,
    int WinnerLordship = 1,
    int LoserLordship = -1,
    int ChanceForThePlayerAWeek = 30,
    float PlayerQuarrelEveryDays = 14f,
    int MaintainedLordship = 1,
    int MaintainedAndWonLordship = 2,
    int OtherLordRegard = -5,
    int LoveDayLeastRelation = 0,
    int LeftToTheLawLordship = -2,
    int LeftToTheLawRegard = -5,
    int MaintenanceFavour = 10,
    int SuitCost = 300,
    float LetItLieRenown = 5f,
    float MessengerHeldDays = 1f,
    float OfferLapsesDays = 7f,
    float SuitorEveryDays = 7f,
    float SuitorRefusedDays = 28f,
    float ForfeitSeasonDays = 28f,
    float AskedLordCheckDays = 3f,
    float SuitorWaitDays = 28f)
{
    /// <summary>What maintaining a man at law costs, by the greater degree of the two houses at law.</summary>
    public int MaintenanceCostOf(Dignity degree) =>
        degree <= Dignity.Esquire ? 300 :
        degree == Dignity.Knight ? 500 :
        degree == Dignity.Baron ? 800 :
        1200;

    /// <summary>What a love-day costs: half of what maintaining the man would.</summary>
    public int LoveDayCostOf(int maintenanceCost) => maintenanceCost / 2;
}
