using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// The food and the men of the party a hero leads, and handing them over at a town or castle.
/// Food is the baggage's food items, livestock not counted; it goes into the town's food stores.
/// Men are the party's healthy common soldiers, the least seasoned first, never a wounded man, a
/// prisoner (prisoners are not in the member roster) or a hero (the player, his companions); they
/// join the garrison, which is raised for a castle or town that has none yet, as the game itself
/// raises one when troops are left there.
/// </summary>
public sealed class CampaignProvisions : IProvisions
{
    private readonly CampaignLookup _campaignLookup;

    public CampaignProvisions(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public int FoodOf(string heroId)
    {
        ItemRoster? roster = PartyOf(heroId)?.ItemRoster;
        int food = 0;

        for (int index = 0; roster is not null && index < roster.Count; index++)
        {
            ItemRosterElement element = roster[index];
            food += element.EquipmentElement.Item?.IsFood == true ? element.Amount : 0;
        }

        return food;
    }

    public int MenOf(string heroId)
    {
        TroopRoster? roster = PartyOf(heroId)?.MemberRoster;
        int men = 0;

        for (int index = 0; roster is not null && index < roster.Count; index++)
        {
            men += roster.GetCharacterAtIndex(index).IsHero ? 0 : Healthy(roster, index);
        }

        return men;
    }

    public void HandOverFood(string heroId, string settlementId, int amount)
    {
        ItemRoster? roster = PartyOf(heroId)?.ItemRoster;
        Town? town = _campaignLookup.Settlement(settlementId)?.Town;

        if (roster is null || town is null)
        {
            return;
        }

        var taken = new List<(EquipmentElement Item, int Amount)>();
        int left = amount;

        for (int index = 0; index < roster.Count && left > 0; index++)
        {
            ItemRosterElement element = roster[index];

            if (element.EquipmentElement.Item?.IsFood == true && element.Amount > 0)
            {
                int take = Math.Min(left, element.Amount);
                taken.Add((element.EquipmentElement, take));
                left -= take;
            }
        }

        // Taken out after the walk, so the roster is not changed while it is read.
        foreach ((EquipmentElement item, int take) in taken)
        {
            roster.AddToCounts(item, -take);
        }

        town.FoodStocks += amount - left;
    }

    public void HandOverMen(string heroId, string settlementId, int amount)
    {
        TroopRoster? roster = PartyOf(heroId)?.MemberRoster;
        Settlement? settlement = _campaignLookup.Settlement(settlementId);

        if (roster is null || settlement?.Town is null || settlement.OwnerClan is null)
        {
            return;
        }

        if (settlement.Town.GarrisonParty is null)
        {
            settlement.AddGarrisonParty();
        }

        TroopRoster garrison = settlement.Town.GarrisonParty!.MemberRoster;
        var taken = new List<(CharacterObject Troop, int Count)>();
        int left = amount;

        // The least seasoned go first: a duty is not paid with the party's best men.
        foreach (int index in Enumerable.Range(0, roster.Count).OrderBy(index => roster.GetCharacterAtIndex(index).Tier))
        {
            CharacterObject troop = roster.GetCharacterAtIndex(index);
            int take = troop.IsHero || left <= 0 ? 0 : Math.Min(left, Healthy(roster, index));

            if (take > 0)
            {
                taken.Add((troop, take));
                left -= take;
            }
        }

        foreach ((CharacterObject troop, int count) in taken)
        {
            roster.AddToCounts(troop, -count);
            garrison.AddToCounts(troop, count);
        }
    }

    private MobileParty? PartyOf(string heroId) => _campaignLookup.Hero(heroId)?.PartyBelongedTo;

    private static int Healthy(TroopRoster roster, int index) =>
        Math.Max(0, roster.GetElementNumber(index) - roster.GetElementWoundedNumber(index));
}
