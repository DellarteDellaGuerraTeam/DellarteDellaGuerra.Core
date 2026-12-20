using System.Collections.Generic;
using System.Linq;

namespace Bannerlord.Affinities.Domain.Mustering;

/// <summary>What the muster does with a called party this hour.</summary>
public enum EscortMove
{
    /// <summary>Nothing changes: the party is left to the game, or kept as it is while it fights.</summary>
    None,

    /// <summary>The party is ordered to ride to its lord for the first time in this muster.</summary>
    SetOut,

    /// <summary>The party rides with its lord already; its order is given again in case the game moved it.</summary>
    Keep,

    /// <summary>A reason now keeps the party away: it is let go about its own business.</summary>
    BreakOff,

    /// <summary>The reason that kept it away is gone: it is ordered back to its lord.</summary>
    ComeBack,

    /// <summary>The party is no longer called (the muster is over or its house sent home): it is let go.</summary>
    Release
}

/// <summary>A move and, for a break-off, the reason for it.</summary>
public readonly record struct EscortOrder(EscortMove Move, RideVerdict Reason);

/// <summary>
/// Holds the called parties to their lord. Each hour a called party is judged, and what the muster
/// then does follows from that verdict and from what it did before: a free party not yet riding
/// sets out; one riding keeps on; one riding that a reason now keeps away breaks off; one that
/// broke off and is free again comes back; one no longer called is let go. A party in a battle is
/// left as it is until the battle is over. Which parties are held and why each broke off is kept
/// for the session only: after a load every free called party simply sets out again.
/// </summary>
public sealed class MusterEscorts
{
    private readonly HashSet<string> _heldPartyIds = new();
    private readonly Dictionary<string, RideVerdict> _brokenOffByPartyId = new();

    /// <summary>Whether the muster holds this party to its lord now.</summary>
    public bool Holds(string partyId) => _heldPartyIds.Contains(partyId);

    /// <summary>Why the party last broke off from its lord, or null when it did not or has come back.</summary>
    public RideVerdict? BrokenOffFor(string partyId) =>
        _brokenOffByPartyId.TryGetValue(partyId, out RideVerdict reason) ? reason : null;

    public EscortOrder Decide(string partyId, RideVerdict verdict)
    {
        bool held = _heldPartyIds.Contains(partyId);

        if (verdict == RideVerdict.InBattle)
        {
            return new EscortOrder(EscortMove.None, verdict);
        }

        if (verdict == RideVerdict.Rides)
        {
            return Ride(partyId, held);
        }

        if (verdict is RideVerdict.NoMuster or RideVerdict.NotCalled or RideVerdict.PlayersOwnParty)
        {
            _brokenOffByPartyId.Remove(partyId);

            return new EscortOrder(_heldPartyIds.Remove(partyId) ? EscortMove.Release : EscortMove.None, verdict);
        }

        if (held || _brokenOffByPartyId.ContainsKey(partyId))
        {
            _brokenOffByPartyId[partyId] = verdict;
        }

        return new EscortOrder(_heldPartyIds.Remove(partyId) ? EscortMove.BreakOff : EscortMove.None, verdict);
    }

    /// <summary>Lets go every held party that is not among those still called, and returns their ids.</summary>
    public IReadOnlyList<string> ReleaseAllBut(ICollection<string> calledPartyIds)
    {
        List<string> released = _heldPartyIds.Where(partyId => !calledPartyIds.Contains(partyId)).ToList();

        foreach (string partyId in released)
        {
            _heldPartyIds.Remove(partyId);
        }

        foreach (string partyId in _brokenOffByPartyId.Keys.Where(partyId => !calledPartyIds.Contains(partyId)).ToList())
        {
            _brokenOffByPartyId.Remove(partyId);
        }

        return released;
    }

    /// <summary>Forgets every party, as when another campaign is loaded.</summary>
    public void Forget()
    {
        _heldPartyIds.Clear();
        _brokenOffByPartyId.Clear();
    }

    private EscortOrder Ride(string partyId, bool held)
    {
        if (held)
        {
            return new EscortOrder(EscortMove.Keep, RideVerdict.Rides);
        }

        _heldPartyIds.Add(partyId);

        return new EscortOrder(_brokenOffByPartyId.Remove(partyId) ? EscortMove.ComeBack : EscortMove.SetOut, RideVerdict.Rides);
    }
}
