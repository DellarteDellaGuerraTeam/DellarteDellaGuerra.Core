using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Hails the player in a speaker's answer, as <see cref="AddressWords"/> says: by degree and sex,
/// or as the speaker's man, or as the speaker's lord or lady.
/// </summary>
public sealed class TalkAddress
{
    private readonly CampaignLookup _campaignLookup;
    private readonly DignityRoll _dignityRoll;
    private readonly Affinity _affinity;
    private readonly AddressWords _addressWords;

    public TalkAddress(CampaignLookup campaignLookup, DignityRoll dignityRoll, Affinity affinity, AddressWords addressWords)
    {
        _campaignLookup = campaignLookup;
        _dignityRoll = dignityRoll;
        _affinity = affinity;
        _addressWords = addressWords;
    }

    /// <summary>The answer as a lord of the house says it to the player.</summary>
    public string To(string answer, string speakerClanId)
    {
        string? playerClanId = _campaignLookup.PlayerClanId;
        Dignity rank = playerClanId is null ? Dignity.Commoner : _dignityRoll.Of(playerClanId);
        Hero? player = _campaignLookup.Hero(_campaignLookup.PlayerHeroId);
        string firstName = player?.FirstName?.ToString() ?? "";
        bool fromHisLord = playerClanId is not null && _affinity.LordOf(playerClanId) == speakerClanId;
        bool fromHisMan = playerClanId is not null && _affinity.LordOf(speakerClanId) == playerClanId;

        return _addressWords.Address(answer, _addressWords.Hail(rank, firstName, player?.IsFemale == true, fromHisLord, fromHisMan));
    }
}
