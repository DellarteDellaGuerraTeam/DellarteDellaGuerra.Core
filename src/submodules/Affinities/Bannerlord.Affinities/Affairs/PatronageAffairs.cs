using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the player asks of a lord: to be retained, to be dubbed, to be given land, to be promised
/// a barony.
/// </summary>
public sealed class PatronageAffairs
{
    private readonly CampaignLookup _campaignLookup;
    private readonly FeudBaronies _feudBaronies;
    private readonly IBaronies _baronies;
    private readonly IPromiseRepository _promiseRepository;
    private readonly Affinity _affinity;
    private readonly SeekIndentureUseCase _seekIndentureUseCase;
    private readonly BreakIndentureUseCase _breakIndentureUseCase;
    private readonly DubKnightUseCase _dubKnightUseCase;
    private readonly StandingLadder _standingLadder;
    private readonly PetitionManorUseCase _petitionManorUseCase;
    private readonly MakePromiseUseCase _makePromiseUseCase;
    private readonly PatronageRules _patronageRules;
    private readonly StandingRules _standingRules;
    private readonly DistraintOfficers _distraintOfficers;
    private readonly Names _names;

    public PatronageAffairs(
        CampaignLookup campaignLookup,
        FeudBaronies feudBaronies,
        IBaronies baronies,
        IPromiseRepository promiseRepository,
        Affinity affinity,
        SeekIndentureUseCase seekIndentureUseCase,
        BreakIndentureUseCase breakIndentureUseCase,
        DubKnightUseCase dubKnightUseCase,
        StandingLadder standingLadder,
        PetitionManorUseCase petitionManorUseCase,
        MakePromiseUseCase makePromiseUseCase,
        PatronageRules patronageRules,
        StandingRules standingRules,
        DistraintOfficers distraintOfficers,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _feudBaronies = feudBaronies;
        _baronies = baronies;
        _promiseRepository = promiseRepository;
        _affinity = affinity;
        _seekIndentureUseCase = seekIndentureUseCase;
        _breakIndentureUseCase = breakIndentureUseCase;
        _dubKnightUseCase = dubKnightUseCase;
        _standingLadder = standingLadder;
        _petitionManorUseCase = petitionManorUseCase;
        _makePromiseUseCase = makePromiseUseCase;
        _patronageRules = patronageRules;
        _standingRules = standingRules;
        _distraintOfficers = distraintOfficers;
        _names = names;
    }

    /// <summary>The house the player is retained by, or null.</summary>
    public string? LordClanId =>
        _campaignLookup.PlayerClanId is null ? null : _affinity.LordOf(_campaignLookup.PlayerClanId);

    /// <summary>The baronies lords have promised the player and not yet given, one line each.</summary>
    public IReadOnlyList<string> OpenPromises() =>
        _promiseRepository.GetAll()
            .Where(promise => promise.HeroId == _campaignLookup.PlayerHeroId && promise.Status == PromiseStatus.Open)
            .Select(promise => _names.Patron(promise.PatronClanId) + " has promised you "
                               + (_baronies.NameOf(promise.TitleId) ?? "a barony") + " when his private war is won.")
            .ToList();

    /// <summary>What bars the lord from retaining the player whatever his favour, or null when only favour could.</summary>
    public IndentureResult? BarToIndenture(string lordClanId) =>
        _seekIndentureUseCase.Refusal(_campaignLookup.PlayerClanId!, lordClanId);

    /// <summary>That bar as the player is told it, or null when there is none.</summary>
    public string? WhyNotRetained(string lordClanId)
    {
        IndentureResult? bar = BarToIndenture(lordClanId);

        return bar is null ? null : Refusal(bar);
    }

    public Outcome SeekIndenture(string lordClanId)
    {
        SeekIndentureResult result = _seekIndentureUseCase.Execute(
            _campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, lordClanId, _campaignLookup.Today);
        string lordName = _names.Patron(lordClanId);

        if (result == SeekIndentureResult.Retained)
        {
            return new Outcome(true, "You seal an indenture with " + lordName + " and wear his livery.");
        }

        return result == SeekIndentureResult.FavourTooLow
            ? new Outcome(false, lordName + " does not know you well enough yet. He wants favour of "
                                 + _patronageRules.FavourForIndenture + ".")
            : new Outcome(false, Refusal(BarToIndenture(lordClanId)));
    }

    public Outcome LeaveLord()
    {
        Indenture? indenture = _breakIndentureUseCase.Execute(
            _campaignLookup.PlayerClanId!, dismissedByLord: false, _campaignLookup.Today);

        return indenture is null
            ? new Outcome(false, "You wear nobody's livery.")
            : new Outcome(true, "You give back " + _names.Patron(indenture.LordClanId)
                                + "'s livery, and with it any office he gave you and the favour you had with him.");
    }

    /// <summary>
    /// Asks the lord, face to face, to release the player from his indenture. He grants it, and the
    /// favour and the offices go as when the player walks away, but the favour history tells it
    /// as a release asked and granted.
    /// </summary>
    public Outcome AskRelease()
    {
        Indenture? indenture = _breakIndentureUseCase.Release(_campaignLookup.PlayerClanId!, _campaignLookup.Today);

        return indenture is null
            ? new Outcome(false, "You wear nobody's livery.")
            : new Outcome(true, _names.Patron(indenture.LordClanId) + " releases you from your indenture. You give back "
                                + "his livery, and with it any office he gave you and the favour you had with him.");
    }

    /// <summary>Whether the lord would dub the player today, were he asked.</summary>
    public bool WouldDubNow(string lordClanId) =>
        _dubKnightUseCase.Refusal(_campaignLookup.PlayerHeroId!, lordClanId, _campaignLookup.Today) is null;

    /// <summary>Whether the lord's house is a knight's or greater: a lesser house dubs nobody.</summary>
    public bool MakesKnights(string lordClanId) => _dubKnightUseCase.MakesKnights(lordClanId);

    public Outcome AskDubbing(string lordClanId) =>
        DubbingAnswer(_dubKnightUseCase.Execute(_campaignLookup.PlayerHeroId!, lordClanId, _campaignLookup.Today), lordClanId);

    /// <summary>
    /// Kneels to the lord's offer on the field, which may be answered long after it was made. A
    /// man dubbed meanwhile, in talk, spends nothing and is only reminded he is a knight already.
    /// </summary>
    public Outcome AnswerFieldDubbing(string lordClanId) =>
        FieldDubbingAnswer(
            _dubKnightUseCase.Execute(_campaignLookup.PlayerHeroId!, lordClanId, _campaignLookup.Today),
            lordClanId,
            _standingLadder.RankOf(_campaignLookup.PlayerHeroId!));

    /// <summary>The answer to the kneeling: only a man of knight's rank or above is told he is a knight already.</summary>
    public Outcome FieldDubbingAnswer(DubbingResult result, string lordClanId, Dignity rank) =>
        result == DubbingResult.NotAnEsquire && rank >= Dignity.Knight
            ? new Outcome(false, "You are a knight already.")
            : DubbingAnswer(result, lordClanId);

    private Outcome DubbingAnswer(DubbingResult result, string lordClanId)
    {
        return result == DubbingResult.Dubbed
            ? new Outcome(true, _names.Patron(lordClanId) + " dubs you knight. It costs you "
                                + _standingRules.FavourSpentOnDubbing + " of his favour.")
            : result == DubbingResult.NotAnEsquire
                ? new Outcome(false, "Only an esquire is dubbed knight.")
            : result == DubbingResult.LordNotAKnight
                ? new Outcome(false, "Only a knight can make a knight, and his is not a knight's house.")
                : result == DubbingResult.FavourTooLow
                    ? new Outcome(false, "He wants favour of " + _standingRules.FavourForDubbing + " before he dubs you.")
                    : new Outcome(false, "He dubs men on the field. Win a battle at his side against another lord's "
                                         + "men first: beating bandits makes no knight.");
    }

    /// <summary>Asks the lord for a manor. The rents of a manor granted may bring the king's officers at once.</summary>
    public Outcome PetitionManor(string lordClanId)
    {
        ManorPetitionResult result = _petitionManorUseCase.Execute(
            _campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, lordClanId, _campaignLookup.Today);

        return ManorAnswer(result, lordClanId);
    }

    /// <summary>
    /// The answer to a petition for a manor. A grant calls the king's officers only once it has been
    /// told, so the grant is heard before the summons it brings.
    /// </summary>
    public Outcome ManorAnswer(ManorPetitionResult result, string lordClanId) =>
        result == ManorPetitionResult.Granted
            ? new Outcome(true, _names.Patron(lordClanId) + " grants you a manor for your service. It costs you "
                                + _patronageRules.FavourSpentOnManor + " of his favour.", _distraintOfficers.Call)
            : result == ManorPetitionResult.NotRetained
                ? new Outcome(false, "A lord gives land to his own men. You are not of his affinity.")
                : result == ManorPetitionResult.FavourTooLow
                    ? new Outcome(false, "He wants favour of " + _patronageRules.FavourForManor + " before he parts with land.")
                    : new Outcome(false, "He has no manor to spare.");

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

    private static string Refusal(IndentureResult? refusal) =>
        refusal == IndentureResult.AlreadyRetained ? "You already wear a lord's livery." :
        refusal == IndentureResult.NotGentle ? "A lord retains gentlemen. Win a grant of arms first." :
        refusal == IndentureResult.LordNotGreater ? "He is of no higher degree than you." :
        refusal == IndentureResult.Hostile ? "You are at war with his house." :
        refusal == IndentureResult.WouldLoop ? "He is of your own affinity." :
        "He will not retain you.";
}
