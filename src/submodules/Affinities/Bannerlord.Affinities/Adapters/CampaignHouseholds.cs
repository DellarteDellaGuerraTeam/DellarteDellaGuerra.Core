using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing.Port;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Reads houses off the game's clans: their heads, realms, relations and renown, which of them
/// rule, which still stand, and which heroes still live.
/// </summary>
public sealed class CampaignHouseholds : IHouseholds, IRealms, IRenown, ISovereigns, IExtantHouses, ILivingHeroes
{
    private readonly CampaignLookup _campaignLookup;

    public CampaignHouseholds(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public string? HeadOf(string clanId) => _campaignLookup.Clan(clanId)?.Leader?.StringId;

    public string? ClanOf(string heroId) => _campaignLookup.Hero(heroId)?.Clan?.StringId;

    public bool Stands(string clanId)
    {
        Clan? clan = _campaignLookup.Clan(clanId);

        return clan is not null && !clan.IsEliminated;
    }

    public bool IsAlive(string heroId) => _campaignLookup.Hero(heroId)?.IsAlive == true;

    public string? RealmOf(string clanId) => _campaignLookup.Clan(clanId)?.Kingdom?.StringId;

    public string? SwornRealmOf(string clanId)
    {
        Clan? clan = _campaignLookup.Clan(clanId);

        return clan is null || clan.IsUnderMercenaryService ? null : clan.Kingdom?.StringId;
    }

    public bool RulesARealm(string clanId)
    {
        Clan? clan = _campaignLookup.Clan(clanId);

        return clan is not null && clan.Kingdom?.RulingClan == clan;
    }

    public int RelationBetween(string clanId, string otherClanId)
    {
        Hero? head = _campaignLookup.Clan(clanId)?.Leader;
        Hero? otherHead = _campaignLookup.Clan(otherClanId)?.Leader;

        return head is null || otherHead is null ? 0 : head.GetRelation(otherHead);
    }

    public float RenownOf(string heroId) => _campaignLookup.Hero(heroId)?.Clan?.Renown ?? 0f;
}
