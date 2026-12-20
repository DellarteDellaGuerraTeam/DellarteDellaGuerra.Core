using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// "Whose livery do you wear, and what do you hold?", put to the head of any house: his lord, his
/// offices, his men and how he and the player stand. A lord who gave the player an office whose
/// last duty was left undone says so; the player's own lord says it in his own answer instead.
/// </summary>
public sealed class HouseQuestion
{
    private readonly CampaignLookup _campaignLookup;
    private readonly TalkAddress _talkAddress;
    private readonly HouseFactsReader _houseFactsReader;
    private readonly HouseWords _houseWords;
    private readonly Affinity _affinity;
    private readonly NeglectedOffices _neglectedOffices;
    private readonly DutyWords _dutyWords;

    public HouseQuestion(
        CampaignLookup campaignLookup,
        TalkAddress talkAddress,
        HouseFactsReader houseFactsReader,
        HouseWords houseWords,
        Affinity affinity,
        NeglectedOffices neglectedOffices,
        DutyWords dutyWords)
    {
        _campaignLookup = campaignLookup;
        _talkAddress = talkAddress;
        _houseFactsReader = houseFactsReader;
        _houseWords = houseWords;
        _affinity = affinity;
        _neglectedOffices = neglectedOffices;
        _dutyWords = dutyWords;
    }

    public string Line => "Whose livery do you wear, and what do you hold?";

    public string Answer(string clanId)
    {
        string? playerClanId = _campaignLookup.PlayerClanId;
        string answer = _houseWords.Answer(_houseFactsReader.Read(clanId, playerClanId));
        string? reproach = playerClanId is null || _affinity.LordOf(playerClanId) == clanId
            ? null
            : _dutyWords.Reproach(_neglectedOffices.OfPatron(clanId, playerClanId));

        return _talkAddress.To(reproach is null ? answer : answer + " " + reproach, clanId);
    }
}
