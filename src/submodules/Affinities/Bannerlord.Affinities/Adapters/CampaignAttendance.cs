using Bannerlord.Affinities.Domain.Service.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// A soldier attends his lord when the two are in the same settlement, the same army or the same
/// battle, or when their parties are within a short ride of each other on the map. A lord keeps a
/// company while he leads a party: not as a prisoner, a fugitive or a guest in a hall.
/// </summary>
public sealed class CampaignAttendance : IAttendance
{
    private const float AttendanceDistance = 12f;

    private readonly CampaignLookup _campaignLookup;

    public CampaignAttendance(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public bool KeepsCompany(string lordHeroId)
    {
        Hero? lord = _campaignLookup.Hero(lordHeroId);

        return lord is not null && lord.IsAlive && !lord.IsPrisoner && lord.PartyBelongedTo is not null;
    }

    public bool IsHeld(string heroId) => _campaignLookup.Hero(heroId)?.IsPrisoner == true;

    public bool IsAttending(string heroId, string lordHeroId)
    {
        Hero? hero = _campaignLookup.Hero(heroId);
        Hero? lord = _campaignLookup.Hero(lordHeroId);

        if (hero is null || lord is null)
        {
            return false;
        }

        if (hero.CurrentSettlement is not null && hero.CurrentSettlement == lord.CurrentSettlement)
        {
            return true;
        }

        MobileParty? party = hero.PartyBelongedTo;
        MobileParty? lordParty = lord.PartyBelongedTo;

        if (party is null || lordParty is null)
        {
            return false;
        }

        if (party.Army is not null && party.Army == lordParty.Army)
        {
            return true;
        }

        if (party.MapEvent is not null && party.MapEvent == lordParty.MapEvent)
        {
            return true;
        }

        return party.Position.Distance(lordParty.Position) <= AttendanceDistance;
    }
}
