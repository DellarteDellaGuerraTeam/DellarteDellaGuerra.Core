using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Patronage;

public enum GiveWordResult
{
    Given,
    NotAtWar,
    NotRetained,
    NotAKnightsHouse,
    NoHead,
    AlreadyPromised,
    NothingToPromise
}

/// <summary>
/// A lord at private war gives a knight's house of his own livery his word: a barony of his
/// enemy's when the war is won. No favour is asked or spent, because here the lord is the one who
/// gives. The promise is made to the head of the house. A barony is promised once: while his word
/// for it stands, the lord has nothing left to promise on that war.
/// </summary>
public sealed class GiveWordUseCase
{
    private readonly IPromiseRepository _promiseRepository;
    private readonly IBaronies _baronies;
    private readonly IFeuds _feuds;
    private readonly IHouseholds _households;
    private readonly Affinity _affinity;
    private readonly DignityRoll _dignityRoll;

    public GiveWordUseCase(
        IPromiseRepository promiseRepository,
        IBaronies baronies,
        IFeuds feuds,
        IHouseholds households,
        Affinity affinity,
        DignityRoll dignityRoll)
    {
        _promiseRepository = promiseRepository;
        _baronies = baronies;
        _feuds = feuds;
        _households = households;
        _affinity = affinity;
        _dignityRoll = dignityRoll;
    }

    public GiveWordResult Execute(string patronClanId, string retainerClanId, float day)
    {
        GiveWordResult? refusal = Refusal(patronClanId, retainerClanId);

        if (refusal is not null)
        {
            return refusal.Value;
        }

        // Refusal checked that there is a war, a head of the house and a barony to promise.
        string warId = _feuds.FeudOf(patronClanId)!.Value.WarId;
        string headId = _households.HeadOf(retainerClanId)!;
        string titleId = BaronyToPromise(patronClanId)!;
        _promiseRepository.Save(new Promise(
            warId + ":" + headId, patronClanId, headId, retainerClanId, titleId, warId, day));

        return GiveWordResult.Given;
    }

    /// <summary>
    /// The barony the lord could promise today, or null: he is at no private war, his enemy holds
    /// none he could award, or his word for it is given already.
    /// </summary>
    public string? BaronyToPromise(string patronClanId)
    {
        Feud? feud = _feuds.FeudOf(patronClanId);

        if (feud is null)
        {
            return null;
        }

        string? titleId = _baronies.FindPromisable(patronClanId, feud.Value.EnemyClanId);
        bool promisedAlready = _promiseRepository.GetAll().Any(promise =>
            promise.Status == PromiseStatus.Open
            && promise.PatronClanId == patronClanId
            && promise.WarId == feud.Value.WarId
            && promise.TitleId == titleId);

        return promisedAlready ? null : titleId;
    }

    /// <summary>Why the lord cannot give the house his word, or null when he can.</summary>
    public GiveWordResult? Refusal(string patronClanId, string retainerClanId)
    {
        if (_feuds.FeudOf(patronClanId) is null)
        {
            return GiveWordResult.NotAtWar;
        }

        if (_affinity.LordOf(retainerClanId) != patronClanId)
        {
            return GiveWordResult.NotRetained;
        }

        if (_dignityRoll.Of(retainerClanId) != Dignity.Knight)
        {
            return GiveWordResult.NotAKnightsHouse;
        }

        string? headId = _households.HeadOf(retainerClanId);

        if (headId is null)
        {
            return GiveWordResult.NoHead;
        }

        if (_promiseRepository.GetAll().Any(promise =>
                promise.HeroId == headId && promise.Status == PromiseStatus.Open))
        {
            return GiveWordResult.AlreadyPromised;
        }

        return BaronyToPromise(patronClanId) is null ? GiveWordResult.NothingToPromise : null;
    }
}
