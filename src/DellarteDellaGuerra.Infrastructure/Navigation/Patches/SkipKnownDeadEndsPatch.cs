using System;
using System.Reflection;
using DellarteDellaGuerra.Domain.Navigation;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace DellarteDellaGuerra.Infrastructure.Navigation.Patches;

/**
 * <summary>
 * Answers "no way" at once for a path search that is known to find none: a way by land to another
 * land mass (see <see cref="LandMasses"/>), or a search that failed within the last game day (see
 * <see cref="DeadEnds"/>, filled by <see cref="RememberDeadEndsPatch"/>).
 * </summary>
 * <remarks>
 * A Harmony prefix because the private <c>MobileParty.ComputePath</c> is called straight from the
 * party movement tick, which repeats a failed search on every frame for as long as the party keeps
 * its target. A search that finds no way goes through the whole land mass first: nine raiders bound
 * for Orkney and Arran villages took 1.2 processor cores of the campaign. The party is left as the game leaves
 * it after a failed search.
 * </remarks>
 */
public class SkipKnownDeadEndsPatch : IPatch
{
    // Harmony calls the prefix statically, so the injected collaborators are kept where it can reach them.
    private static LandMasses? _landMasses;
    private static DeadEnds? _deadEnds;

    private static readonly Action<MobileParty, int>? SetPathBegin = FindPathBeginSetter();

    public SkipKnownDeadEndsPatch(LandMasses landMasses, DeadEnds deadEnds)
    {
        _landMasses = landMasses;
        _deadEnds = deadEnds;
    }

    public MethodInfo? TargetMethod => AccessTools.Method(typeof(MobileParty), "ComputePath",
        new[] { typeof(CampaignVec2), typeof(MobileParty.NavigationType), typeof(bool) });

    public MethodInfo? PatchMethod => AccessTools.Method(typeof(SkipKnownDeadEndsPatch), nameof(Prefix));

    public PatchType PatchType => PatchType.Prefix;

    private static bool Prefix(MobileParty __instance, CampaignVec2 newTargetPosition,
        MobileParty.NavigationType navigationType, ref bool ____pathMode, ref bool __result)
    {
        if (_landMasses is null || _deadEnds is null || SetPathBegin is null)
        {
            return true;
        }

        int fromFace = __instance.CurrentNavigationFace.FaceIndex;
        int toFace = newTargetPosition.Face.FaceIndex;
        bool overSea = navigationType == MobileParty.NavigationType.Default && _landMasses.AreApart(fromFace, toFace);

        if (!overSea && !_deadEnds.IsKnown(fromFace, toFace, (int)navigationType, AbilityOf(__instance), TaleWorlds.CampaignSystem.CampaignTime.Now.ToHours))
        {
            return true;
        }

        SetPathBegin(__instance, 0);
        ____pathMode = false;
        __result = false;
        return false;
    }

    // What the game itself looks at, besides the faces and the way of travel, before it searches.
    private static int AbilityOf(MobileParty mobileParty)
    {
        return (int)mobileParty.NavigationCapability + (mobileParty.IsInNavalAutoTravel ? 4 : 0);
    }

    private static Action<MobileParty, int>? FindPathBeginSetter()
    {
        MethodInfo? setter = AccessTools.PropertySetter(typeof(MobileParty), nameof(MobileParty.PathBegin));

        return setter is null ? null : AccessTools.MethodDelegate<Action<MobileParty, int>>(setter);
    }
}
