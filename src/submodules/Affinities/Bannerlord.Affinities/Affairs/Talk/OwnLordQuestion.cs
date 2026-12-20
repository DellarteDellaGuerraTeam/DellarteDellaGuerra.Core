using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Ledger;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// "What would you have of me, my lord?", put to the lord whose livery the player wears: how the
/// player's favour stands and what it opens next, as the Service page's lord row has it, whether
/// fees are owed, and, when the last duty of an office of his gift was left undone, that too.
/// </summary>
public sealed class OwnLordQuestion
{
    private readonly CampaignLookup _campaignLookup;
    private readonly TalkAddress _talkAddress;
    private readonly AddressWords _addressWords;
    private readonly IIndentureRepository _indentureRepository;
    private readonly ServiceAffairs _serviceAffairs;
    private readonly LadderAffairs _ladderAffairs;
    private readonly PatronageAffairs _patronageAffairs;
    private readonly NextRewardWords _nextRewardWords;
    private readonly FeesDue _feesDue;
    private readonly ServiceWords _serviceWords;
    private readonly NeglectedOffices _neglectedOffices;
    private readonly DutyWords _dutyWords;
    private readonly IFeuds _feuds;

    public OwnLordQuestion(
        CampaignLookup campaignLookup,
        TalkAddress talkAddress,
        AddressWords addressWords,
        IIndentureRepository indentureRepository,
        ServiceAffairs serviceAffairs,
        LadderAffairs ladderAffairs,
        PatronageAffairs patronageAffairs,
        NextRewardWords nextRewardWords,
        FeesDue feesDue,
        ServiceWords serviceWords,
        NeglectedOffices neglectedOffices,
        DutyWords dutyWords,
        IFeuds feuds)
    {
        _feuds = feuds;
        _campaignLookup = campaignLookup;
        _talkAddress = talkAddress;
        _addressWords = addressWords;
        _indentureRepository = indentureRepository;
        _serviceAffairs = serviceAffairs;
        _ladderAffairs = ladderAffairs;
        _patronageAffairs = patronageAffairs;
        _nextRewardWords = nextRewardWords;
        _feesDue = feesDue;
        _serviceWords = serviceWords;
        _neglectedOffices = neglectedOffices;
        _dutyWords = dutyWords;
    }

    /// <summary>The player's line, with a variable for "my lord" or "my lady" that the line's condition fills.</summary>
    public string Line => "What would you have of me, " + _addressWords.LordlyInLine + "?";

    /// <summary>The player's line as said to a lord or a lady, for the console.</summary>
    public string LineTo(bool lordIsFemale) => "What would you have of me, " + _addressWords.Lordly(lordIsFemale) + "?";

    public bool IsYourLord(string clanId) =>
        _campaignLookup.PlayerClanId is { } playerClanId && _indentureRepository.FindByRetainer(playerClanId)?.LordClanId == clanId;

    /// <summary>The lord's answer, or null when the house is not the player's lord.</summary>
    public string? Answer(string clanId)
    {
        string? playerClanId = _campaignLookup.PlayerClanId;
        Indenture? indenture = playerClanId is null ? null : _indentureRepository.FindByRetainer(playerClanId);

        if (indenture is null || indenture.LordClanId != clanId)
        {
            return null;
        }

        int favour = _serviceAffairs.FavourWith(clanId);
        var facts = new OwnLordFacts(
            favour,
            _nextRewardWords.For(_ladderAffairs.Rank, favour, _patronageAffairs.WouldDubNow(clanId), _feuds.FeudsOf(clanId).Count > 0),
            indenture.AnnualFee,
            !_feesDue.CanShow(clanId, _feesDue.ForAWeek(clanId)));
        string answer = _serviceWords.FromYourLord(facts);
        string? reproach = _dutyWords.Reproach(_neglectedOffices.OfPatron(clanId, playerClanId!));

        return _talkAddress.To(reproach is null ? answer : answer + " " + reproach, clanId);
    }
}
