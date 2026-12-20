using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Reads the map for a muster: the lord's own party, the lord parties of a house and what one of
/// them is doing now, and stirs them to think again when they are called or sent home.
/// </summary>
public sealed class MusterField
{
    private readonly CampaignLookup _campaignLookup;

    public MusterField(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public Hero? HeadOf(string clanId) => _campaignLookup.Clan(clanId)?.Leader;

    /// <summary>The party the head of the house leads or rides in; the player's own party for the player's house.</summary>
    public MobileParty? LordPartyOf(string lordClanId) => _campaignLookup.Clan(lordClanId)?.Leader?.PartyBelongedTo;

    public IReadOnlyList<MobileParty> LordPartiesOf(string clanId) =>
        _campaignLookup.Clan(clanId)?.WarPartyComponents
            .Select(component => component.MobileParty)
            .Where(party => party is not null && party.IsLordParty)
            .ToList()
        ?? new List<MobileParty>();

    /// <summary>
    /// Asks the parties of the houses to think again at their next hour, so a call or an end is
    /// felt at once rather than at the next thought. The player's own party is left alone.
    /// </summary>
    public void Rouse(IEnumerable<string> clanIds)
    {
        foreach (MobileParty party in clanIds.SelectMany(LordPartiesOf).Where(party => !party.IsMainParty))
        {
            party.Ai.RethinkAtNextHourlyTick = true;
        }
    }

    /// <summary>What the party is about now, as the game has it: its behaviour and what it is aimed at.</summary>
    public string PresentTarget(MobileParty party) =>
        party.DefaultBehavior + " "
        + (party.TargetParty?.Name.ToString() ?? party.TargetSettlement?.Name.ToString() ?? "-");
}
