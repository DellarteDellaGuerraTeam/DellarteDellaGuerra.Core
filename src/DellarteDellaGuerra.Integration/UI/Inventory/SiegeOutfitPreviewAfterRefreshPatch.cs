using System.Reflection;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;

namespace DellarteDellaGuerra.Integration.UI.Inventory;

/// <summary>
/// Shows the siege outfit preview again after the inventory refreshes its character, which it does after every item
/// moves in or out of the open tab.
///
/// Harmony because the inventory preview has no event or game model to hook: RefreshInformationValues resets the
/// character's equipment, armour values and weight from the open tab's own set.
/// </summary>
public class SiegeOutfitPreviewAfterRefreshPatch : IPatch
{
    private static SiegeOutfitPreview _siegeOutfitPreview = null!;

    public SiegeOutfitPreviewAfterRefreshPatch(SiegeOutfitPreview siegeOutfitPreview)
    {
        _siegeOutfitPreview = siegeOutfitPreview;
    }

    public MethodInfo? TargetMethod => AccessTools.Method(typeof(SPInventoryVM), "RefreshInformationValues");

    public MethodInfo? PatchMethod =>
        AccessTools.Method(typeof(SiegeOutfitPreviewAfterRefreshPatch), nameof(ShowSiegeOutfit));

    public PatchType PatchType => PatchType.Postfix;

    private static void ShowSiegeOutfit(SPInventoryVM __instance)
    {
        _siegeOutfitPreview.Show(__instance);
    }
}
