using Bannerlord.ExpandedTemplate.API.HeroOutfits;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Integration.UI.Inventory;

/// <summary>
/// Shows, on the siege outfit tab, what the hero will actually wear in a siege: the siege outfit with any empty
/// weapon or armour group filled from the battle set, in faction colours. Armour values and weight follow it. The
/// slots keep showing the siege outfit's own items.
/// </summary>
public sealed class SiegeOutfitPreview
{
    private static readonly AccessTools.FieldRef<SPInventoryVM, CharacterObject?> CurrentCharacter =
        AccessTools.FieldRefAccess<SPInventoryVM, CharacterObject?>("_currentCharacter");

    private readonly HeroOutfitPreview _heroOutfitPreview;

    public SiegeOutfitPreview(HeroOutfitPreview heroOutfitPreview)
    {
        _heroOutfitPreview = heroOutfitPreview;
    }

    public void Show(SPInventoryVM inventory)
    {
        Hero? hero = inventory.IsStealthMode ? CurrentCharacter(inventory)?.HeroObject : null;
        Equipment? equipment = hero == null ? null : _heroOutfitPreview.FindFightingOutfit(hero, Outfit.Stealth);

        if (hero == null || equipment == null)
        {
            return;
        }

        // Native tints the stealth tab near-black. Heroes fight in their faction's colours.
        inventory.MainCharacter.ArmorColor1 = hero.MapFaction?.Color ?? 0;
        inventory.MainCharacter.ArmorColor2 = hero.MapFaction?.Color2 ?? 0;
        inventory.MainCharacter.SetEquipment(equipment);

        inventory.CurrentCharacterHeadArmor = equipment.GetHeadArmorSum();
        inventory.CurrentCharacterBodyArmor = equipment.GetHumanBodyArmorSum();
        inventory.CurrentCharacterArmArmor = equipment.GetArmArmorSum();
        inventory.CurrentCharacterLegArmor = equipment.GetLegArmorSum();
        inventory.CurrentCharacterHorseArmor = equipment.GetHorseArmorSum();
        inventory.CurrentCharacterTotalEncumbrance = TotalEncumbrance(hero, equipment);
    }

    // The same sum the inventory makes for the open tab, including the Form Fitting Armor perk.
    private static string TotalEncumbrance(Hero hero, Equipment equipment)
    {
        float armourFactor = hero.CharacterObject.GetPerkValue(DefaultPerks.Athletics.FormFittingArmor)
            ? 1f + DefaultPerks.Athletics.FormFittingArmor.PrimaryBonus
            : 1f;
        float weight = equipment.GetTotalWeightOfWeapons() + equipment.GetTotalWeightOfArmor(true) * armourFactor;

        return MathF.Round(weight, 1).ToString("0.0");
    }
}
