namespace Bannerlord.Affinities.Domain.Mustering;

/// <summary>
/// The numbers of a muster: how long a lord's men are out, how often the player may call his
/// own, how far a house will ride to its lord, and what a summoned retainer has to answer in.
/// <see cref="EscortScore"/> is the weight the game's party AI gives riding to the lord: above
/// patrolling and an ordinary visit to a town (1.25 to about 3), below following a realm's army
/// (10 to 20) and a hungry or broken party's visit to a town (up to 8 and more), so a called house
/// leaves off its rounds but not the realm's war or its own need; a party short of food or men gets
/// half, as the game halves following an army. Fleeing is not scored: the game still runs from a
/// stronger enemy whatever the party was doing. <see cref="ReachDistance"/> is measured along the
/// way the party would ride. <see cref="FavourForAnswering"/> and <see cref="FavourForShirking"/>
/// are what the player's lord thinks of a summons answered or ignored.
/// </summary>
public record MusterRules(
    float MusterDays = 14f,
    float GeneralCallIntervalDays = 28f,
    float FeudRecallDays = 14f,
    float ReachDistance = 150f,
    float AnswerDays = 5f,
    float ReproachDays = 28f,
    int IdleGoodLordshipCost = 1,
    float EscortScore = 4f,
    int FavourForAnswering = 6,
    int FavourForShirking = -8);
