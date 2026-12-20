namespace Bannerlord.Affinities.Domain.Mustering;

/// <summary>What a called party is seen doing on the map, as its own orders show it.</summary>
public enum EscortSight
{
    /// <summary>It escorts its lord and is at his side, or in the same settlement.</summary>
    WithLord,

    /// <summary>It escorts its lord but has not yet come up with him.</summary>
    RidingToLord,

    /// <summary>It is about some other business: the game's, or its own need.</summary>
    Elsewhere
}

/// <summary>
/// Says from a party's own orders whether it rides with its lord, to him, or elsewhere, so that a
/// test reads what the party truly does rather than what the muster meant it to do. A party is
/// with its lord when it escorts him and is within <see cref="MusterRules.WithLordDistance"/> of
/// him or in the settlement he is in.
/// </summary>
public sealed class EscortSighting
{
    private readonly MusterRules _musterRules;

    public EscortSighting(MusterRules musterRules)
    {
        _musterRules = musterRules;
    }

    public EscortSight Sight(bool escortsLord, bool inLordsSettlement, float distanceToLord) =>
        !escortsLord ? EscortSight.Elsewhere :
        inLordsSettlement || distanceToLord <= _musterRules.WithLordDistance ? EscortSight.WithLord :
        EscortSight.RidingToLord;
}
