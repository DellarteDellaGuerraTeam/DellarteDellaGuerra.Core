using System.Reflection;
using DellarteDellaGuerra.Domain.Navigation;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace DellarteDellaGuerra.Infrastructure.Navigation.Patches;

/**
 * <summary>
 * Notes each path search of the game that found no way (see <see cref="DeadEnds"/>), so that
 * <see cref="SkipKnownDeadEndsPatch"/> does not let it run again on the next frame.
 * </summary>
 * <remarks>
 * A Harmony postfix because the private <c>MobileParty.ComputePath</c> tells its result to its
 * caller alone. A search the prefix answered is not noted again: its day would never end.
 * </remarks>
 */
public class RememberDeadEndsPatch : IPatch
{
    // Harmony calls the postfix statically, so the injected collaborator is kept where it can reach it.
    private static DeadEnds? _deadEnds;

    public RememberDeadEndsPatch(DeadEnds deadEnds)
    {
        _deadEnds = deadEnds;
    }

    public MethodInfo? TargetMethod => AccessTools.Method(typeof(MobileParty), "ComputePath",
        new[] { typeof(CampaignVec2), typeof(MobileParty.NavigationType), typeof(bool) });

    public MethodInfo? PatchMethod => AccessTools.Method(typeof(RememberDeadEndsPatch), nameof(Postfix));

    public PatchType PatchType => PatchType.Postfix;

    private static void Postfix(MobileParty __instance, CampaignVec2 newTargetPosition,
        MobileParty.NavigationType navigationType, bool __result, bool __runOriginal)
    {
        if (_deadEnds is null || __result || !__runOriginal)
        {
            return;
        }

        int ability = (int)__instance.NavigationCapability + (__instance.IsInNavalAutoTravel ? 4 : 0);

        _deadEnds.Remember(__instance.CurrentNavigationFace.FaceIndex, newTargetPosition.Face.FaceIndex,
            (int)navigationType, ability, TaleWorlds.CampaignSystem.CampaignTime.Now.ToHours);
    }
}
