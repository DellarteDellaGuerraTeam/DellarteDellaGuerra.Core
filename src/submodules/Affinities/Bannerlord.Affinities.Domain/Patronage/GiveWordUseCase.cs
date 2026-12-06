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
    WordBroken,
    NothingToPromise
}

/// <summary>
/// A lord at private war gives a knight's house of his own livery his word: a barony of his
/// enemy's when the war is won. No favour is asked or spent, because here the lord is the one who
/// gives. The promise is made to the head of the house. A barony is promised once: while his word
/// for it stands, the lord has nothing left to promise on that war. A head whose promise the lord
/// broke on this war does not take his word a second time.
/// </summary>
public sealed class GiveWordUseCase
{
    private readonly IPromiseRepository _promiseRepository;
    private readonly IBaronies _baronies;
    private readonly IFeuds _feuds;
    private readonly IHouseholds _households;
    private readonly Affinity _affinity;
    private readonly DignityRoll _dignityRoll;
    private readonly BaronyRealm _baronyRealm;

    public GiveWordUseCase(
        IPromiseRepository promiseRepository,
        IBaronies baronies,
        IFeuds feuds,
        IHouseholds households,
        Affinity affinity,
        DignityRoll dignityRoll,
        BaronyRealm baronyRealm)
    {
        _promiseRepository = promiseRepository;
        _baronies = baronies;
        _feuds = feuds;
        _households = households;
        _affinity = affinity;
        _dignityRoll = dignityRoll;
        _baronyRealm = baronyRealm;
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
    /// none he could award, it lies outside his realm, or his word for it is given already.
    /// </summary>
    public string? BaronyToPromise(string patronClanId)
    {
        Feud? feud = _feuds.FeudOf(patronClanId);

        if (feud is null)
        {
            return null;
        }

        string? titleId = _baronies.FindPromisable(patronClanId, feud.Value.EnemyClanId);

        // A barony abroad could not be held of him, so it is none of his to promise.
        if (titleId is not null && !_baronyRealm.LiesInRealmOf(titleId, patronClanId))
        {
            return null;
        }

        return IsPromised(titleId, patronClanId, feud.Value.WarId) ? null : titleId;
    }

    /// <summary>
    /// Whether the lord has a barony of his enemy's to award and has given his word for it. It
    /// tells a lord whose one barony is promised from a lord whose enemy holds none to give away.
    /// </summary>
    public bool HasPromisedHisBarony(string patronClanId)
    {
        Feud? feud = _feuds.FeudOf(patronClanId);

        if (feud is null)
        {
            return false;
        }

        string? titleId = _baronies.FindPromisable(patronClanId, feud.Value.EnemyClanId);

        return titleId is not null && IsPromised(titleId, patronClanId, feud.Value.WarId);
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

        // Refused above when he is at no war.
        string warId = _feuds.FeudOf(patronClanId)!.Value.WarId;

        if (_promiseRepository.GetAll().Any(promise =>
                promise.HeroId == headId
                && promise.PatronClanId == patronClanId
                && promise.WarId == warId
                && promise.Status == PromiseStatus.Broken))
        {
            return GiveWordResult.WordBroken;
        }

        return BaronyToPromise(patronClanId) is null ? GiveWordResult.NothingToPromise : null;
    }

    private bool IsPromised(string? titleId, string patronClanId, string warId) =>
        _promiseRepository.GetAll().Any(promise =>
            promise.Status == PromiseStatus.Open
            && promise.PatronClanId == patronClanId
            && promise.WarId == warId
            && promise.TitleId == titleId);
}
