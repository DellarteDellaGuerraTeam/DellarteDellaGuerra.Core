namespace Bannerlord.Affinities.Domain.Mustering;

/// <summary>Whether a lord's party of a called house rides to its lord now, or why not.</summary>
public enum RideVerdict
{
    Rides,
    NoMuster,
    PlayersOwnParty,
    NotCalled,
    AtWarWithLord,
    InArmy,
    Besieging,
    DefendingSeat,
    Held,
    LordNotInField,
    LordShutIn,
    NoRoute,
    TooFar
}

/// <summary>
/// What the game shows of a party of a retained house and of its lord's party, as plain facts.
/// <see cref="RouteDistance"/> is the length of the way the party would ride to him, null when
/// the game finds no way. The last four are the party's days of food and its strength against its
/// size limit, and the least of each the game's army model asks of a party it calls to an army.
/// </summary>
public readonly record struct RideFacts(
    bool HasMuster,
    bool IsPlayersParty,
    bool IsCalled,
    bool AtWarWithLord,
    bool InArmy,
    bool Besieging,
    bool DefendingSeat,
    bool Held,
    bool LordHasParty,
    bool LordShutIn,
    float? RouteDistance,
    float DaysOfFood = 100f,
    float MinimumFoodDays = 0f,
    float SizeRatio = 1f,
    float MinimumSizeRatio = 0f);

/// <summary>
/// Whether a called house's party leaves what it is doing to ride with its lord, and how much the
/// ride is worth to it. It does not ride when its house and its lord's are at war (an indenture
/// not yet ended by the round), when the realm's army has it, when it is besieging or its own seat
/// is besieged (or it is shut in a besieged place), when its leader is a prisoner, when its lord
/// leads no party or is a prisoner, when he is shut in a besieged place, or when the way to him is
/// longer than the reach or there is none. A lord in a town, castle or village is ridden to there.
/// The player's own house is never told where to ride. A party short of food or of men weighs the
/// ride at half, as the game weighs following an army, so it still sees to its own needs first.
/// </summary>
public sealed class MusterRide
{
    private readonly MusterRules _musterRules;

    public MusterRide(MusterRules musterRules)
    {
        _musterRules = musterRules;
    }

    public RideVerdict Judge(RideFacts facts) =>
        !facts.HasMuster ? RideVerdict.NoMuster :
        facts.IsPlayersParty ? RideVerdict.PlayersOwnParty :
        !facts.IsCalled ? RideVerdict.NotCalled :
        facts.AtWarWithLord ? RideVerdict.AtWarWithLord :
        facts.InArmy ? RideVerdict.InArmy :
        facts.Besieging ? RideVerdict.Besieging :
        facts.DefendingSeat ? RideVerdict.DefendingSeat :
        facts.Held ? RideVerdict.Held :
        !facts.LordHasParty ? RideVerdict.LordNotInField :
        facts.LordShutIn ? RideVerdict.LordShutIn :
        facts.RouteDistance is null ? RideVerdict.NoRoute :
        facts.RouteDistance > _musterRules.ReachDistance ? RideVerdict.TooFar :
        RideVerdict.Rides;

    /// <summary>What riding to the lord is worth to the party AI: the full weight, or half for a party short of food or men.</summary>
    public float Score(RideFacts facts) =>
        facts.DaysOfFood < facts.MinimumFoodDays || facts.SizeRatio < facts.MinimumSizeRatio
            ? _musterRules.EscortScore * 0.5f
            : _musterRules.EscortScore;
}
