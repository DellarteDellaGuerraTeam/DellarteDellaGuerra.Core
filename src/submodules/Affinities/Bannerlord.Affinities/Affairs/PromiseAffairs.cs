using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The baronies the player promises his own men while he is at private war: giving his word,
/// taking it back, and what the ledger lists of both.
/// </summary>
public sealed class PromiseAffairs
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IPromiseRepository _promiseRepository;
    private readonly IBaronies _baronies;
    private readonly GiveWordUseCase _giveWordUseCase;
    private readonly BreakWordUseCase _breakWordUseCase;
    private readonly GoodLordship _goodLordship;
    private readonly Affinity _affinity;
    private readonly Names _names;
    private readonly IRumourMill _rumourMill;

    public PromiseAffairs(
        CampaignLookup campaignLookup,
        IPromiseRepository promiseRepository,
        IBaronies baronies,
        GiveWordUseCase giveWordUseCase,
        BreakWordUseCase breakWordUseCase,
        GoodLordship goodLordship,
        Affinity affinity,
        Names names,
        IRumourMill rumourMill)
    {
        _campaignLookup = campaignLookup;
        _promiseRepository = promiseRepository;
        _baronies = baronies;
        _giveWordUseCase = giveWordUseCase;
        _breakWordUseCase = breakWordUseCase;
        _goodLordship = goodLordship;
        _affinity = affinity;
        _names = names;
        _rumourMill = rumourMill;
    }

    /// <summary>The barony the player could promise today, by name, or null when he has none to promise.</summary>
    public string? BaronyOnOffer()
    {
        string? titleId = _giveWordUseCase.BaronyToPromise(_campaignLookup.PlayerClanId!);

        return titleId is null ? null : Barony(titleId);
    }

    /// <summary>Whether the player could give the house his word today.</summary>
    public bool CouldPromise(string clanId) =>
        _giveWordUseCase.Refusal(_campaignLookup.PlayerClanId!, clanId) is null;

    /// <summary>
    /// What the house answers when it refuses the player's word because he took it back once in
    /// this war, or null when that is not why.
    /// </summary>
    public string? WhyWordRefusedAgain(string clanId) =>
        _giveWordUseCase.Refusal(_campaignLookup.PlayerClanId!, clanId) == GiveWordResult.WordBroken
            ? Refusal(GiveWordResult.WordBroken)
            : null;

    /// <summary>
    /// Why the player has no barony to promise though he has a knight's house he could otherwise
    /// give his word to, or null when that is not his case.
    /// </summary>
    public string? WhyNoBarony()
    {
        string playerClanId = _campaignLookup.PlayerClanId!;
        bool hasAHouseToPromise = _affinity.RetainersOf(playerClanId).Any(clanId =>
            _giveWordUseCase.Refusal(playerClanId, clanId) == GiveWordResult.NothingToPromise);

        if (!hasAHouseToPromise)
        {
            return null;
        }

        return _giveWordUseCase.HasPromisedHisBarony(playerClanId)
            ? "Your one barony to give is already promised."
            : "Your enemy holds no baron's seat that you could give away.";
    }

    /// <summary>The promises the player has given that are not yet settled.</summary>
    public IReadOnlyList<Promise> WordGiven() =>
        _promiseRepository.GetAll()
            .Where(promise => promise.PatronClanId == _campaignLookup.PlayerClanId && promise.Status == PromiseStatus.Open)
            .ToList();

    public string Barony(string titleId) => _baronies.NameOf(titleId) ?? "a barony";

    public Outcome Promise(string clanId)
    {
        string? barony = BaronyOnOffer();
        GiveWordResult result = _giveWordUseCase.Execute(
            _campaignLookup.PlayerClanId!, clanId, _campaignLookup.Today);

        if (result != GiveWordResult.Given)
        {
            return new Outcome(false, Refusal(result));
        }

        string? titleId = _promiseRepository.GetAll()
            .LastOrDefault(promise => promise.PatronClanId == _campaignLookup.PlayerClanId
                                      && promise.ClanId == clanId && promise.Status == PromiseStatus.Open)?.TitleId;
        _rumourMill.Spread(RumourKind.BaronyPromised, _campaignLookup.Today, clanId, _campaignLookup.PlayerClanId, thingId: titleId);

        return new Outcome(true, "You give " + _names.Patron(clanId) + " your word: " + (barony ?? "a barony")
                                 + " is theirs when your private war is won. They hold to you while your word stands.");
    }

    public Outcome TakeBackWord(string clanId)
    {
        string playerClanId = _campaignLookup.PlayerClanId!;
        Promise? promise = WordGiven().FirstOrDefault(each => each.ClanId == clanId);
        int nameBefore = _goodLordship.ScoreOf(playerClanId);

        if (_breakWordUseCase.Execute(playerClanId, clanId) != BreakWordResult.Broken || promise is null)
        {
            return new Outcome(false, "You have given that house no word.");
        }

        _rumourMill.Spread(RumourKind.PromiseBroken, _campaignLookup.Today, clanId, playerClanId, thingId: promise.TitleId);

        return new Outcome(true, "You take back your word to " + _names.Patron(clanId) + ". They are left a claim to "
                                 + Barony(promise.TitleId) + ", and your name for good lordship falls from "
                                 + nameBefore + " to " + _goodLordship.ScoreOf(playerClanId) + ".");
    }

    private static string Refusal(GiveWordResult result) =>
        result == GiveWordResult.NotAtWar ? "You are at private war with nobody, and have no enemy's lands to promise." :
        result == GiveWordResult.NotRetained ? "You promise baronies to your own men. That house does not wear your livery." :
        result == GiveWordResult.NotAKnightsHouse ? "Such a promise is made to a knight's house." :
        result == GiveWordResult.NoHead ? "That house has no head to hold your word." :
        result == GiveWordResult.AlreadyPromised ? "The head of that house already holds a lord's promise." :
        result == GiveWordResult.WordBroken ? "They will not take your word twice in one war." :
        "You have no barony of your enemy's left to promise.";
}
