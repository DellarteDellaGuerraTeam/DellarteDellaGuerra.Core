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
/// gives. The promise is made to the head of the house. He weighs every war he leads and gives his
/// word on the first whose enemy holds a barony of his realm that he has not promised yet. A
/// barony is promised once: while his word for it stands, the lord has nothing left to promise on
/// that war. A head whose promise the lord broke on that war does not take his word a second time.
/// </summary>
public sealed class GiveWordUseCase
{
    private readonly IPromiseRepository _promiseRepository;
    private readonly FeudBaronies _feudBaronies;
    private readonly IHouseholds _households;
    private readonly Affinity _affinity;
    private readonly DignityRoll _dignityRoll;

    public GiveWordUseCase(
        IPromiseRepository promiseRepository,
        FeudBaronies feudBaronies,
        IHouseholds households,
        Affinity affinity,
        DignityRoll dignityRoll)
    {
        _promiseRepository = promiseRepository;
        _feudBaronies = feudBaronies;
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

        // Refusal checked that there is a war with a barony to promise and a head of the house.
        Feud feud = WarToPromiseOn(patronClanId)!.Value;
        string headId = _households.HeadOf(retainerClanId)!;
        string titleId = _feudBaronies.TitleOn(patronClanId, feud)!;
        _promiseRepository.Save(new Promise(
            feud.WarId + ":" + headId, patronClanId, headId, retainerClanId, titleId, feud.WarId, day));

        return GiveWordResult.Given;
    }

    /// <summary>
    /// The barony the lord could promise today, or null: he is at no private war, no enemy of his
    /// holds one he could award, each lies outside his realm, or his word for each is given already.
    /// </summary>
    public string? BaronyToPromise(string patronClanId)
    {
        Feud? feud = WarToPromiseOn(patronClanId);

        return feud is null ? null : _feudBaronies.TitleOn(patronClanId, feud.Value);
    }

    /// <summary>
    /// Whether the lord has a barony of an enemy's to award and has given his word for it. It
    /// tells a lord whose one barony is promised from a lord whose enemy holds none to give away.
    /// </summary>
    public bool HasPromisedHisBarony(string patronClanId) =>
        _feudBaronies.FeudsOf(patronClanId).Any(feud =>
            _feudBaronies.TitleOn(patronClanId, feud) is { } titleId && IsPromised(titleId, patronClanId, feud.WarId));

    /// <summary>Why the lord cannot give the house his word, or null when he can.</summary>
    public GiveWordResult? Refusal(string patronClanId, string retainerClanId)
    {
        if (_feudBaronies.FeudsOf(patronClanId).Count == 0)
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

        // The war the word would be given on; with nothing left to promise, the first he leads.
        Feud? offered = WarToPromiseOn(patronClanId);
        string warId = (offered ?? _feudBaronies.FeudsOf(patronClanId)[0]).WarId;

        if (_promiseRepository.GetAll().Any(promise =>
                promise.HeroId == headId
                && promise.PatronClanId == patronClanId
                && promise.WarId == warId
                && promise.Status == PromiseStatus.Broken))
        {
            return GiveWordResult.WordBroken;
        }

        return offered is null ? GiveWordResult.NothingToPromise : null;
    }

    /// <summary>The first war the lord leads with a barony of his realm still unpromised, or null.</summary>
    private Feud? WarToPromiseOn(string patronClanId) =>
        _feudBaronies.FirstGivable(patronClanId, (feud, titleId) => IsPromised(titleId, patronClanId, feud.WarId));

    private bool IsPromised(string titleId, string patronClanId, string warId) =>
        _promiseRepository.GetAll().Any(promise =>
            promise.Status == PromiseStatus.Open
            && promise.PatronClanId == patronClanId
            && promise.WarId == warId
            && promise.TitleId == titleId);
}
