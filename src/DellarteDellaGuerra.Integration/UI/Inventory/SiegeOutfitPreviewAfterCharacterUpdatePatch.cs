using System.Reflection;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;

namespace DellarteDellaGuerra.Integration.UI.Inventory;

/// <summary>
/// Shows the siege outfit preview after the inventory dresses its character, which it does when the screen opens,
/// when the character changes and when the outfit tab changes.
///
/// Harmony because the inventory preview has no event or game model to hook: UpdateRightCharacter sets the
/// character's equipment, colours, armour values and weight from the open tab's own set.
/// </summary>
public class SiegeOutfitPreviewAfterCharacterUpdatePatch : IPatch
{
    private static SiegeOutfitPreview _siegeOutfitPreview = null!;

    public SiegeOutfitPreviewAfterCharacterUpdatePatch(SiegeOutfitPreview siegeOutfitPreview)
    {
        _siegeOutfitPreview = siegeOutfitPreview;
    }

    public MethodInfo? TargetMethod => AccessTools.Method(typeof(SPInventoryVM), "UpdateRightCharacter");

    public MethodInfo? PatchMethod =>
        AccessTools.Method(typeof(SiegeOutfitPreviewAfterCharacterUpdatePatch), nameof(ShowSiegeOutfit));

    public PatchType PatchType => PatchType.Postfix;

    private static void ShowSiegeOutfit(SPInventoryVM __instance)
    {
        _siegeOutfitPreview.Show(__instance);
    }
}
