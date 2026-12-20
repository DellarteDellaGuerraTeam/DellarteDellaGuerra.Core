using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Whether a band worth fighting is abroad in a shire: a bandit party, or a lord's party of a
/// realm at war with the house, of at least so many healthy men, whose nearest settlement lies in
/// the shire. It is asked only when a duty of the field lapses, so walking the parties is cheap.
/// </summary>
public sealed class CampaignOutlaws : IOutlawsAbroad
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Whereabouts _whereabouts;

    public CampaignOutlaws(CampaignLookup campaignLookup, Whereabouts whereabouts)
    {
        _campaignLookup = campaignLookup;
        _whereabouts = whereabouts;
    }

    public bool OutlawBandIn(string shireId, int atLeast) =>
        AnyIn(MobileParty.AllBanditParties, shireId, atLeast);

    public bool EnemyBandIn(string clanId, string shireId, int atLeast)
    {
        IFaction? own = _campaignLookup.Clan(clanId)?.MapFaction;

        return own is not null && AnyIn(
            MobileParty.AllLordParties.Where(party => party.MapFaction is { } faction && FactionManager.IsAtWarAgainstFaction(own, faction)),
            shireId, atLeast);
    }

    private bool AnyIn(IEnumerable<MobileParty> parties, string shireId, int atLeast) =>
        parties.Any(party => party.MemberRoster.TotalHealthyCount >= atLeast
                             && _whereabouts.ShireAt(party.Position.ToVec2())?.Id == shireId);
}
