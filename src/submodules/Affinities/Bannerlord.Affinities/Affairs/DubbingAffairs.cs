using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>What the player does as a lord for the esquires of his livery: he dubs them knights.</summary>
public sealed class DubbingAffairs
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IHouseholds _households;
    private readonly DubRetainerUseCase _dubRetainerUseCase;
    private readonly GoodLordship _goodLordship;
    private readonly StandingRules _standingRules;
    private readonly Names _names;
    private readonly IRumourMill _rumourMill;

    public DubbingAffairs(
        CampaignLookup campaignLookup,
        IHouseholds households,
        DubRetainerUseCase dubRetainerUseCase,
        GoodLordship goodLordship,
        StandingRules standingRules,
        Names names,
        IRumourMill rumourMill)
    {
        _campaignLookup = campaignLookup;
        _households = households;
        _dubRetainerUseCase = dubRetainerUseCase;
        _goodLordship = goodLordship;
        _standingRules = standingRules;
        _names = names;
        _rumourMill = rumourMill;
    }

    /// <summary>Whether the player could dub the head of the house today.</summary>
    public bool CouldDub(string clanId) => Refusal(clanId) is null;

    /// <summary>The head of the house, by his full name.</summary>
    public string HeadOf(string clanId)
    {
        string? headId = _households.HeadOf(clanId);

        return headId is null ? "its head" : _names.Hero(headId);
    }

    /// <summary>
    /// Why an esquire's house of the player's livery cannot be dubbed yet, in a few words, or null
    /// when it can be dubbed or is no esquire's house of his.
    /// </summary>
    public string? WhyNotYet(string clanId)
    {
        DubRetainerResult? refusal = Refusal(clanId);

        return refusal == DubRetainerResult.NoRecentVictory
                ? "An esquire's house: no battle won at your side in the last "
                  + (int)_standingRules.DubbingBattleWindowDays + " days, so no knighting yet."
            : refusal == DubRetainerResult.LordNotAKnight
                ? "An esquire's house: only a knight can make a knight."
                : null;
    }

    public Outcome Dub(string clanId)
    {
        string playerClanId = _campaignLookup.PlayerClanId!;
        string head = HeadOf(clanId);
        int nameBefore = _goodLordship.ScoreOf(playerClanId);
        DubRetainerResult result = _dubRetainerUseCase.Execute(playerClanId, clanId, _campaignLookup.Today);

        if (result != DubRetainerResult.Dubbed)
        {
            return new Outcome(false, Message(result));
        }

        int nameAfter = _goodLordship.ScoreOf(playerClanId);
        _rumourMill.Spread(RumourKind.Dubbed, _campaignLookup.Today, clanId, playerClanId);

        return new Outcome(true, "You dub " + head + " a knight. " + _names.Patron(clanId) + " is a knight's house now"
                                 + (nameAfter > nameBefore
                                     ? ", and your name for good lordship rises from " + nameBefore + " to " + nameAfter + "."
                                     : "."));
    }

    private DubRetainerResult? Refusal(string clanId) =>
        _dubRetainerUseCase.Refusal(_campaignLookup.PlayerClanId!, clanId, _campaignLookup.Today);

    private string Message(DubRetainerResult result) =>
        result == DubRetainerResult.NotRetained ? "That house does not wear your livery." :
        result == DubRetainerResult.NotAnEsquiresHouse ? "Only the head of an esquire's house is dubbed a knight." :
        result == DubRetainerResult.LordNotAKnight ? "Only a knight can make a knight." :
        "They have won no battle at your side in the last " + (int)_standingRules.DubbingBattleWindowDays + " days.";
}
