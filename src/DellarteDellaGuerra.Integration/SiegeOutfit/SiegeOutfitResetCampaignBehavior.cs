using System.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace DellarteDellaGuerra.Integration.SiegeOutfit;

/// <summary>
/// Empties the siege outfit (the stealth set) of every player clan hero, once per save, and puts its items in the
/// player's inventory. Saves made before the siege outfit hold old stealth gear there. Once it is empty, heroes fight
/// sieges in their battle equipment until the player fills the siege outfit.
/// New campaigns are left alone: their siege outfits only hold what the player has put in them.
///
/// Deprecated: this only migrates saves made before the siege outfit. Drop this class, its registration in
/// SiegeOutfitServiceContainer and its AddBehavior call in SubModule with the first release that breaks save
/// compatibility.
/// </summary>
public class SiegeOutfitResetCampaignBehavior : CampaignBehaviorBase
{
    private readonly ILogger _logger;
    private bool _siegeOutfitsReset;

    public SiegeOutfitResetCampaignBehavior(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<SiegeOutfitResetCampaignBehavior>();
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, OnNewGameCreated);
        CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, OnGameLoadFinished);
    }

    public override void SyncData(IDataStore dataStore)
    {
        dataStore.SyncData("dadg_siege_outfits_reset", ref _siegeOutfitsReset);
    }

    private void OnNewGameCreated(CampaignGameStarter campaignGameStarter)
    {
        _siegeOutfitsReset = true;
    }

    private void OnGameLoadFinished()
    {
        if (_siegeOutfitsReset)
        {
            return;
        }

        ItemRoster inventory = MobileParty.MainParty.ItemRoster;

        foreach (Hero hero in Hero.AllAliveHeroes.Where(hero => hero.Clan == Clan.PlayerClan).ToList())
        {
            EmptyIntoInventory(hero, inventory);
        }

        _siegeOutfitsReset = true;
    }

    private void EmptyIntoInventory(Hero hero, ItemRoster inventory)
    {
        // A hero without a siege outfit of their own shares the game's default one, which must stay untouched.
        Equipment siegeOutfit = hero.StealthEquipment;

        if (ReferenceEquals(siegeOutfit, Campaign.Current.DefaultStealthEquipment))
        {
            return;
        }

        int itemCount = 0;

        for (var slot = EquipmentIndex.WeaponItemBeginSlot; slot < EquipmentIndex.NumEquipmentSetSlots; slot++)
        {
            EquipmentElement item = siegeOutfit[slot];

            if (item.IsEmpty)
            {
                continue;
            }

            inventory.AddToCounts(item, 1);
            siegeOutfit[slot] = EquipmentElement.Invalid;
            itemCount++;
        }

        if (itemCount > 0)
        {
            _logger.Info($"Moved {itemCount} items from {hero.StringId}'s siege outfit to the player's inventory.");
        }
    }
}
