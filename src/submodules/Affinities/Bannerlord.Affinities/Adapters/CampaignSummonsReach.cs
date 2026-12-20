using Bannerlord.Affinities.Domain.Mustering.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// A summoned man can come to a lord who is alive and free and leads a party that is neither shut
/// in a besieged town or castle nor at sea.
/// </summary>
public sealed class CampaignSummonsReach : ISummonsReach
{
    private readonly CampaignLookup _campaignLookup;

    public CampaignSummonsReach(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public bool CanBeJoined(string lordHeroId)
    {
        Hero? lord = _campaignLookup.Hero(lordHeroId);
        MobileParty? party = lord?.PartyBelongedTo;

        return lord is not null
               && lord.IsAlive
               && !lord.IsPrisoner
               && party is not null
               && party.IsActive
               && party.CurrentSettlement?.IsUnderSiege != true
               && !party.IsCurrentlyAtSea;
    }
}
