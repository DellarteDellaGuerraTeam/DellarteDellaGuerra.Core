namespace Bannerlord.Affinities.Domain.Mustering;

/// <summary>
/// The numbers of a muster: how long a lord's men are out, how often the player may call his
/// own, how far a house will ride to its lord, and what a summoned retainer has to answer in.
/// A called party is ordered to escort its lord; <see cref="EscortScore"/> is the weight the
/// muster puts on that order in the game's party think while the party is held to it, above any
/// weight the game's own behaviours give (theirs run from about 1 to a few tens), so that the
/// think never picks a realm's army over it. A party breaks off when its food lasts fewer than
/// <see cref="BreakOffFoodDays"/> and comes back once it lasts <see cref="ComeBackFoodDays"/>.
/// <see cref="WithLordDistance"/> is how near an escort must be to be said to ride with its lord
/// rather than to him. <see cref="ReachDistance"/> is measured along the way the party would ride.
/// <see cref="FavourForAnswering"/> and <see cref="FavourForShirking"/> are what the player's lord
/// thinks of a summons answered or ignored; the day to answer by moves back by
/// <see cref="MaxSummonsDelayDays"/> at most in all.
/// </summary>
public record MusterRules(
    float MusterDays = 14f,
    float GeneralCallIntervalDays = 28f,
    float FeudRecallDays = 14f,
    float ReachDistance = 150f,
    float AnswerDays = 5f,
    float ReproachDays = 28f,
    int IdleGoodLordshipCost = 1,
    float EscortScore = 1000f,
    int FavourForAnswering = 6,
    int FavourForShirking = -8,
    float BreakOffFoodDays = 3f,
    float ComeBackFoodDays = 8f,
    float WithLordDistance = 3f,
    float MaxSummonsDelayDays = 5f);
