using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Which requests the player is offered before a lord. A request he has climbed past, or not yet
/// reached, is not his to make: a baron is offered no place in a company, only a knight of the
/// lord's own affinity asks the promise of a barony, only an esquire asks knighthood, and nobody
/// asks the livery of a lord who does not outrank him. The talk opens on service and lordship only
/// when at least one request would be offered, so it never leads to nothing but "Never mind."
/// </summary>
public sealed class LordRequests
{
    public bool Enlist(TalkFacts facts) => !facts.IsEnlisted && facts.MaySoldier;

    public bool Discharge(TalkFacts facts) => facts.SoldiersForHim;

    public bool Indenture(TalkFacts facts) => facts.IsHeadOfHouse && !facts.RetainedByHim && facts.LordIsGreater;

    public bool Dubbing(TalkFacts facts) =>
        facts.IsHeadOfHouse && facts.Rank == Dignity.Esquire && facts.MakesKnights;

    public bool Manor(TalkFacts facts) => facts.IsHeadOfHouse && facts.RetainedByHim;

    /// <summary>
    /// Only one who could have it asks the promise of a barony: a knight who wears this lord's
    /// livery, as the lord's promise itself requires.
    /// </summary>
    public bool Promise(TalkFacts facts) =>
        facts.IsHeadOfHouse && facts.RetainedByHim && facts.Rank == Dignity.Knight;

    public bool Leave(TalkFacts facts) => facts.RetainedByHim;

    /// <summary>
    /// The request for release as the player says it, with its cost, as every request that spends
    /// favour names what it spends: release costs all his favour with the lord and the offices he gave.
    /// </summary>
    public string LeaveWords() =>
        "I ask to be released from my indenture. (You give up all the favour you have won, and any office that came with the livery)";

    /// <summary>Whether any request at all would be offered, so that the talk is worth opening.</summary>
    public bool Any(TalkFacts facts) =>
        Enlist(facts) || Discharge(facts) || Indenture(facts) || Dubbing(facts)
        || Manor(facts) || Promise(facts) || Leave(facts);
}
