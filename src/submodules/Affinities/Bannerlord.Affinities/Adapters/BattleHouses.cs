using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Registry;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Reads which houses stand on a side of a battle. A house is there when one of its lords leads a
/// party on that side, or was noted on the battle roll when he took the field: a beaten lord's
/// party is gone before the battle is closed. A town or castle held by its garrison alone has no
/// lord in the field, yet its house is beaten when it is stormed, so its owner stands there too.
/// Bandits are no house.
/// </summary>
public sealed class BattleHouses
{
    private readonly BattleRoll _battleRoll;

    public BattleHouses(BattleRoll battleRoll)
    {
        _battleRoll = battleRoll;
    }

    /// <summary>The houses whose lords fight on the side, or fought there before they were beaten.</summary>
    public List<string> LordsOn(MapEvent mapEvent, BattleSideEnum side) =>
        mapEvent.PartiesOnSide(side)
            .Select(party => party.Party.LeaderHero?.Clan)
            .Where(clan => clan is not null && !clan.IsBanditFaction)
            .Select(clan => clan!.StringId)
            .Concat(_battleRoll.HousesOn(mapEvent, side == BattleSideEnum.Attacker))
            .Distinct()
            .ToList();

    /// <summary>The lords' houses on the side, and the house whose town or castle fights there.</summary>
    public List<string> StandingOn(MapEvent mapEvent, BattleSideEnum side) =>
        LordsOn(mapEvent, side).Concat(FortressOwnersOn(mapEvent, side)).Distinct().ToList();

    private IEnumerable<string> FortressOwnersOn(MapEvent mapEvent, BattleSideEnum side) =>
        mapEvent.PartiesOnSide(side)
            .Select(party => FortressOf(party.Party)?.OwnerClan)
            .Where(clan => clan is not null && !clan.IsBanditFaction)
            .Select(clan => clan!.StringId);

    /// <summary>The town or castle the party is, garrisons or keeps watch over, or null for any other party.</summary>
    private Settlement? FortressOf(PartyBase party)
    {
        MobileParty? mobileParty = party.MobileParty;
        Settlement? settlement =
            party.IsSettlement ? party.Settlement :
            mobileParty is not null && (mobileParty.IsGarrison || mobileParty.IsMilitia)
                ? mobileParty.CurrentSettlement ?? mobileParty.HomeSettlement
                : null;

        return settlement is not null && settlement.IsFortification ? settlement : null;
    }
}
