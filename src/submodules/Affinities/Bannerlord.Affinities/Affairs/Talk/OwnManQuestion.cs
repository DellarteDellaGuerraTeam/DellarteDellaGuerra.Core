using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// "How does your house fare?", put to the head of a house of the player's livery: its degree,
/// whether its fee is paid, and the last battle it won at the player's side when it is recent.
/// </summary>
public sealed class OwnManQuestion
{
    private readonly CampaignLookup _campaignLookup;
    private readonly TalkAddress _talkAddress;
    private readonly IIndentureRepository _indentureRepository;
    private readonly FeesDue _feesDue;
    private readonly IVictoryRoll _victoryRoll;
    private readonly DignityRoll _dignityRoll;
    private readonly StandingRules _standingRules;
    private readonly ServiceWords _serviceWords;
    private readonly Names _names;

    public OwnManQuestion(
        CampaignLookup campaignLookup,
        TalkAddress talkAddress,
        IIndentureRepository indentureRepository,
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
        _feesDue = feesDue;
        _victoryRoll = victoryRoll;
        _dignityRoll = dignityRoll;
        _standingRules = standingRules;
        _serviceWords = serviceWords;
        _names = names;
    }

    public string Line => "How does your house fare?";

    public bool IsYourMan(string clanId) =>
        _campaignLookup.PlayerClanId is { } playerClanId && _indentureRepository.FindByRetainer(clanId)?.LordClanId == playerClanId;

    /// <summary>The retainer's answer, or null when the house is not the player's man.</summary>
    public string? Answer(string clanId)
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
