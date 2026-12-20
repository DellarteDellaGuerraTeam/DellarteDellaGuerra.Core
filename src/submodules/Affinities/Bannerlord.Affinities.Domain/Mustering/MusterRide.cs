namespace Bannerlord.Affinities.Domain.Mustering;

/// <summary>Whether a lord's party of a called house rides to its lord now, or why not.</summary>
public enum RideVerdict
{
    Rides,
    NoMuster,
    PlayersOwnParty,
    NotCalled,
    InBattle,
    AtWarWithLord,
    InArmy,
    Besieging,
    DefendingSeat,
    Held,
    LordNotInField,
    LordShutIn,
    NoRoute,
    TooFar,
    ShortOfFood,
    ShortOfMen
}

/// <summary>
/// What the game shows of a party of a retained house and of its lord's party, as plain facts.
/// <see cref="RouteDistance"/> is the length of the way the party would ride to him, null when
/// the game finds no way; <see cref="ByRoad"/> says whether it was measured along that way or, for
/// a lord already beyond the reach, in a straight line. <see cref="DaysOfFood"/> is how long the
/// party's food lasts; <see cref="SizeRatio"/> its strength against its size limit, and
/// <see cref="MinimumSizeRatio"/> the least of it the game's army model asks of a party it calls to
/// an army.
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
    float SizeRatio = 1f,
    float MinimumSizeRatio = 0f,
    bool InBattle = false,
    bool ByRoad = true);

/// <summary>
/// Whether a called house's party rides with its lord now, or what keeps it away. It does not ride
/// when its house and its lord's are at war (an indenture not yet ended by the round), when the
/// realm's army has it, when it is besieging or its own seat is besieged (or it is shut in a
/// besieged place), when its leader is a prisoner, when its lord leads no party or is a prisoner,
/// when he is shut in a besieged place, when the way to him is longer than the reach or there is
/// none, or when it is short of food or of men, so that it goes to see to its needs first. Short
/// of food is fewer days than <see cref="MusterRules.BreakOffFoodDays"/>; a party that broke off
/// for food comes back only with <see cref="MusterRules.ComeBackFoodDays"/>, so it does not turn
/// about at every hour. Short of men is the game's own measure for calling a party to an army. A
/// party in a battle is left to fight it and judged again after. A lord in a town, castle or
/// village is ridden to there. The player's own house is never told where to ride.
/// </summary>
public sealed class MusterRide
{
    private readonly MusterRules _musterRules;

    public MusterRide(MusterRules musterRules)
    {
        _musterRules = musterRules;
    }

    /// <summary>Judges the party; <paramref name="brokenOffFor"/> is why it last broke off, if it did.</summary>
    public RideVerdict Judge(RideFacts facts, RideVerdict? brokenOffFor = null) =>
        !facts.HasMuster ? RideVerdict.NoMuster :
        facts.IsPlayersParty ? RideVerdict.PlayersOwnParty :
        !facts.IsCalled ? RideVerdict.NotCalled :
        facts.InBattle ? RideVerdict.InBattle :
        facts.AtWarWithLord ? RideVerdict.AtWarWithLord :
        facts.InArmy ? RideVerdict.InArmy :
        facts.Besieging ? RideVerdict.Besieging :
        facts.DefendingSeat ? RideVerdict.DefendingSeat :
        facts.Held ? RideVerdict.Held :
        !facts.LordHasParty ? RideVerdict.LordNotInField :
        facts.LordShutIn ? RideVerdict.LordShutIn :
        facts.RouteDistance is null ? RideVerdict.NoRoute :
        facts.RouteDistance > _musterRules.ReachDistance ? RideVerdict.TooFar :
        facts.DaysOfFood < FoodNeeded(brokenOffFor) ? RideVerdict.ShortOfFood :
        facts.SizeRatio < facts.MinimumSizeRatio ? RideVerdict.ShortOfMen :
        RideVerdict.Rides;

    private float FoodNeeded(RideVerdict? brokenOffFor) =>
        brokenOffFor == RideVerdict.ShortOfFood ? _musterRules.ComeBackFoodDays : _musterRules.BreakOffFoodDays;
}
