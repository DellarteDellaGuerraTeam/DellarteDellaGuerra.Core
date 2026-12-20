using System;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Talk;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// "Is there a place going for one like me?": the openings the lord knows of. He offers his
/// company only when he would take the player into it now, by the same bars as enlisting does.
/// </summary>
public sealed class PlacesQuestion
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Whereabouts _whereabouts;
    private readonly TalkAddress _talkAddress;
    private readonly PlacesGoing _placesGoing;
    private readonly OpeningWords _openingWords;
    private readonly ServiceAffairs _serviceAffairs;

    public PlacesQuestion(
        CampaignLookup campaignLookup,
        Whereabouts whereabouts,
        TalkAddress talkAddress,
        PlacesGoing placesGoing,
        OpeningWords openingWords,
        ServiceAffairs serviceAffairs)
    {
        _campaignLookup = campaignLookup;
        _whereabouts = whereabouts;
        _talkAddress = talkAddress;
        _placesGoing = placesGoing;
        _openingWords = openingWords;
        _serviceAffairs = serviceAffairs;
    }

    public string Line => "Is there a place going for one like me?";

    public string Answer(string clanId)
    {
        string? playerClanId = _campaignLookup.PlayerClanId;
        string? playerHeroId = _campaignLookup.PlayerHeroId;

        if (playerClanId is null || playerHeroId is null)
        {
            return _talkAddress.To(_openingWords.Answer(Array.Empty<Opening>(), clanId, 0), clanId);
        }

        Hero? lord = _campaignLookup.Clan(clanId)?.Leader;
        bool wouldEnlist = lord is not null && _serviceAffairs.WouldEnlist(lord);
        var openings = _placesGoing.Told(clanId, playerHeroId, playerClanId, _whereabouts.ShireOfPlayer()?.Id, wouldEnlist);

        return _talkAddress.To(_openingWords.Answer(openings, clanId, _serviceAffairs.FavourWith(clanId)), clanId);
    }
}
