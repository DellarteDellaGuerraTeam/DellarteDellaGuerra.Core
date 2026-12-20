using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the player asks of a lord at private war: to be promised a barony of his enemy's lands,
/// and what the lord has promised him so far.
/// </summary>
public sealed class PromiseRequestAffairs
{
    private readonly CampaignLookup _campaignLookup;
    private readonly FeudBaronies _feudBaronies;
    private readonly IBaronies _baronies;
    private readonly IPromiseRepository _promiseRepository;
    private readonly MakePromiseUseCase _makePromiseUseCase;
    private readonly PatronageRules _patronageRules;
    private readonly Names _names;
    private readonly IRumourMill _rumourMill;

    public PromiseRequestAffairs(
        CampaignLookup campaignLookup,
        FeudBaronies feudBaronies,
        IBaronies baronies,
        IPromiseRepository promiseRepository,
        MakePromiseUseCase makePromiseUseCase,
        PatronageRules patronageRules,
        Names names,
        IRumourMill rumourMill)
    {
        _campaignLookup = campaignLookup;
        _feudBaronies = feudBaronies;
        _baronies = baronies;
        _promiseRepository = promiseRepository;
        _makePromiseUseCase = makePromiseUseCase;
        _patronageRules = patronageRules;
        _names = names;
        _rumourMill = rumourMill;
    }

    /// <summary>The baronies lords have promised the player and not yet given, one line each.</summary>
    public IReadOnlyList<string> OpenPromises() =>
        _promiseRepository.GetAll()
            .Where(promise => promise.HeroId == _campaignLookup.PlayerHeroId && promise.Status == PromiseStatus.Open)
            .Select(promise => _names.Patron(promise.PatronClanId) + " has promised you "
                               + (_baronies.NameOf(promise.TitleId) ?? "a barony") + " when his private war is won.")
            .ToList();

    /// <summary>
    /// The lord weighs every private war he leads: he answers on the first whose enemy holds a
    /// barony he could give, or else on the one that best says why he cannot.
    /// </summary>
    public Outcome AskPromise(string lordClanId)
    {
        Feud? feud = _feudBaronies.MostTelling(lordClanId);

        if (feud is null)
        {
            return new Outcome(false, "He is at private war with nobody, and has no enemy's lands to promise.");
        }

        PromiseResult result = _makePromiseUseCase.Execute(
            _campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, lordClanId,
            feud.Value.EnemyClanId, feud.Value.WarId, _campaignLookup.Today);

        if (result == PromiseResult.Promised)
        {
            string? titleId = _baronies.FindPromisable(lordClanId, feud.Value.EnemyClanId);
            string barony = titleId is null ? "a barony" : _baronies.NameOf(titleId) ?? "a barony";
            _rumourMill.Spread(
                RumourKind.BaronyPromised, _campaignLookup.Today, _campaignLookup.PlayerClanId!, lordClanId, thingId: titleId);

            return new Outcome(true, _names.Patron(lordClanId) + " promises you " + barony + " when the war is won. It costs you "
                                     + _patronageRules.FavourSpentOnPromise + " of his favour.");
        }

        return new Outcome(false, PromiseRefusal(result, feud.Value.EnemyClanId, _feudBaronies.EveryEnemyHoldsOnlyHouseTitle(lordClanId)));
    }

    /// <summary>
    /// Why the lord would not promise the player a barony, as he is told it. He speaks of his
    /// enemies together only when every one of them holds only the title his house is known by;
    /// otherwise he names the house of the enemy he answers on.
    /// </summary>
    public string PromiseRefusal(PromiseResult result, string enemyClanId, bool everyEnemyHoldsOnlyHouseTitle = false) =>
        result == PromiseResult.OnlyHouseTitle
            ? everyEnemyHoldsOnlyHouseTitle
                ? "His enemies hold only the lands their houses are named for, and those are not his to promise."
                : _names.Patron(enemyClanId) + " holds only the lands the house is named for, and those are not his to promise." :
        result == PromiseResult.NotAKnight ? "Such a promise is made to a knight." :
        result == PromiseResult.NotRetained ? "He promises baronies to his own men. You are not of his affinity." :
        result == PromiseResult.OutsideHisRealm ? _names.Patron(enemyClanId) + "'s lands lie in another realm, "
                                                  + "and no barony there could be held of him." :
        result == PromiseResult.FavourTooLow ? "He wants favour of " + _patronageRules.FavourForPromise + " before he gives his word." :
        result == PromiseResult.AlreadyPromised ? "You already hold a lord's promise." :
        "His enemy holds no barony he could give you.";
}
