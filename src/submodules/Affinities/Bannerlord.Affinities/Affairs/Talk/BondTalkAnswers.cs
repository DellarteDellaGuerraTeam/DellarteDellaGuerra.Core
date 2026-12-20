using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Ledger;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the two men bound to the player say when he asks after the bond: his own lord, how his
/// favour stands and what it opens next, as the Service page's lord row has it; his retainer, how
/// his house fares. Null when the house is not the player's lord, or not his man.
/// </summary>
public sealed class BondTalkAnswers
{
    private readonly CampaignLookup _campaignLookup;
    private readonly TalkAddress _talkAddress;
    private readonly IIndentureRepository _indentureRepository;
    private readonly ServiceAffairs _serviceAffairs;
    private readonly LadderAffairs _ladderAffairs;
    private readonly PatronageAffairs _patronageAffairs;
    private readonly NextRewardWords _nextRewardWords;
    private readonly FeesDue _feesDue;
    private readonly IVictoryRoll _victoryRoll;
    private readonly DignityRoll _dignityRoll;
    private readonly StandingRules _standingRules;
    private readonly ServiceWords _serviceWords;
    private readonly Names _names;

    public BondTalkAnswers(
        CampaignLookup campaignLookup,
        TalkAddress talkAddress,
        IIndentureRepository indentureRepository,
        ServiceAffairs serviceAffairs,
        LadderAffairs ladderAffairs,
        PatronageAffairs patronageAffairs,
        NextRewardWords nextRewardWords,
        FeesDue feesDue,
        IVictoryRoll victoryRoll,
        DignityRoll dignityRoll,
        StandingRules standingRules,
        ServiceWords serviceWords,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _talkAddress = talkAddress;
        _indentureRepository = indentureRepository;
        _serviceAffairs = serviceAffairs;
        _ladderAffairs = ladderAffairs;
        _patronageAffairs = patronageAffairs;
        _nextRewardWords = nextRewardWords;
        _feesDue = feesDue;
        _victoryRoll = victoryRoll;
        _dignityRoll = dignityRoll;
        _standingRules = standingRules;
        _serviceWords = serviceWords;
        _names = names;
    }

    public bool IsYourLord(string clanId) =>
        _campaignLookup.PlayerClanId is { } playerClanId && _indentureRepository.FindByRetainer(playerClanId)?.LordClanId == clanId;

    public bool IsYourMan(string clanId) =>
        _campaignLookup.PlayerClanId is { } playerClanId && _indentureRepository.FindByRetainer(clanId)?.LordClanId == playerClanId;

    public string? FromYourLord(string clanId)
    {
        Indenture? indenture = _campaignLookup.PlayerClanId is { } playerClanId ? _indentureRepository.FindByRetainer(playerClanId) : null;

        if (indenture is null || indenture.LordClanId != clanId)
        {
            return null;
        }

        int favour = _serviceAffairs.FavourWith(clanId);
        var facts = new OwnLordFacts(
            favour,
            _nextRewardWords.For(_ladderAffairs.Rank, favour, _patronageAffairs.WouldDubNow(clanId)),
            indenture.AnnualFee,
            !_feesDue.CanShow(clanId, _feesDue.ForAWeek(clanId)));

        return _talkAddress.To(_serviceWords.FromYourLord(facts), clanId);
    }

    public string? FromYourMan(string clanId)
    {
        string? playerClanId = _campaignLookup.PlayerClanId;
        Indenture? indenture = _indentureRepository.FindByRetainer(clanId);

        if (playerClanId is null || indenture is null || indenture.LordClanId != playerClanId)
        {
            return null;
        }

        SharedVictory? victory = _victoryRoll.Find(clanId);
        bool isRecent = victory is not null && victory.LordClanId == playerClanId
                        && victory.Day >= _campaignLookup.Today - _standingRules.DubbingBattleWindowDays;
        var facts = new RetainerFacts(
            _names.ADegree(_dignityRoll.Of(clanId)),
            indenture.AnnualFee,
            !_feesDue.CanShow(playerClanId, _feesDue.ForAWeek(playerClanId)),
            isRecent ? _names.Date(victory!.Day) : null);

        return _talkAddress.To(_serviceWords.FromYourMan(facts), clanId);
    }
}
