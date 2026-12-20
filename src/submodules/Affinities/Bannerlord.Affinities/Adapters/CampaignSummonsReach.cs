using Bannerlord.Affinities.Domain.Mustering.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// A summoned man can come to a lord who is alive and free and leads a party that is not shut in a
/// besieged town or castle. A lord at sea counts as one who can be joined: a lord of the isles
/// holding on the water for days must not put the summons off for as long (live run 57).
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
               && party.CurrentSettlement?.IsUnderSiege != true;
    }
}
