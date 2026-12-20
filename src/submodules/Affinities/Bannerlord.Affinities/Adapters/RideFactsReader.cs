using System.Linq;
using Bannerlord.Affinities.Domain.Mustering;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Gathers, for a party of a called house, the plain facts that decide whether it rides to its
/// lord, and the way the game would take there. The way is the game's own reckoning of the
/// journey, not a length: it counts a passage by ship short, so a party with ships can be told
/// nearer than the straight line (seen in the Isles: 33 apart, 12 of travel). It is asked of the
/// game's path helper only when the lord is no farther than the reach in a straight line; beyond
/// that he is held too far and the straight line is given instead.
/// </summary>
public sealed class RideFactsReader
{
    private readonly MusterField _musterField;
    private readonly MusterRules _musterRules;

    public RideFactsReader(MusterField musterField, MusterRules musterRules)
    {
        _musterField = musterField;
        _musterRules = musterRules;
    }

    public RideFacts Read(MobileParty party, MusterCall? musterCall) => Read(party, musterCall, out _);

    public RideFacts Read(MobileParty party, MusterCall? musterCall, out MobileParty.NavigationType navigationType)
    {
        Clan? clan = party.LeaderHero?.Clan;
        MobileParty? lordParty = musterCall is null ? null : _musterField.LordPartyOf(musterCall.LordClanId);
        Hero? lord = musterCall is null ? null : _musterField.HeadOf(musterCall.LordClanId);
        bool lordHasParty = lordParty is not null && lordParty.IsActive && lord is not null && lord.IsAlive && !lord.IsPrisoner;
        bool lordShutIn = lordHasParty && lordParty!.CurrentSettlement?.IsUnderSiege == true;
        float? route = lordHasParty && !lordShutIn ? RouteTo(party, lordParty!, out navigationType) : NoRoute(out navigationType);
        bool byRoad = navigationType != MobileParty.NavigationType.None;
        ArmyManagementCalculationModel armyModel = Campaign.Current.Models.ArmyManagementCalculationModel;

        return new RideFacts(
            HasMuster: musterCall is not null,
            IsPlayersParty: party.IsMainParty || clan == Clan.PlayerClan,
            IsCalled: clan is not null && musterCall?.Calls(clan.StringId) == true,
            AtWarWithLord: lordParty?.MapFaction is not null && party.MapFaction?.IsAtWarWith(lordParty.MapFaction) == true,
            InArmy: party.Army is not null,
            Besieging: party.BesiegedSettlement is not null,
            DefendingSeat: party.CurrentSettlement?.IsUnderSiege == true || clan?.Settlements.Any(seat => seat.IsUnderSiege) == true,
            Held: party.LeaderHero?.IsPrisoner == true,
            LordHasParty: lordHasParty,
            LordShutIn: lordShutIn,
            RouteDistance: route,
            DaysOfFood: party.GetNumDaysForFoodToLast(),
            SizeRatio: party.PartySizeRatio,
            MinimumSizeRatio: lordParty?.IsMainParty == true
                ? armyModel.PlayerMobilePartySizeRatioToCallToArmy
                : armyModel.AIMobilePartySizeRatioToCallToArmy,
            InBattle: party.MapEvent is not null,
            ByRoad: byRoad);
    }

    private float? RouteTo(MobileParty party, MobileParty lordParty, out MobileParty.NavigationType navigationType)
    {
        float straight = party.Position.Distance(lordParty.Position);

        if (straight > _musterRules.ReachDistance)
        {
            navigationType = MobileParty.NavigationType.None;

            return straight;
        }

        AiHelper.GetBestNavigationTypeAndDistanceOfMobilePartyForMobileParty(party, lordParty, out navigationType, out float distance);

        return navigationType == MobileParty.NavigationType.None ? null : distance;
    }

    private static float? NoRoute(out MobileParty.NavigationType navigationType)
    {
        navigationType = MobileParty.NavigationType.None;

        return null;
    }
}
