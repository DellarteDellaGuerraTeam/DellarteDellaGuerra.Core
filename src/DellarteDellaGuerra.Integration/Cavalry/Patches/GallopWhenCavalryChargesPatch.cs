using System.Reflection;
using DellarteDellaGuerra.Integration.Cavalry.Mission;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.Cavalry.Patches;

/// <summary>
/// Lets a charging cavalry formation ride at full gallop, and lets one riding out of a charge gallop
/// clear of the infantry chasing it. Vanilla slows every rider that is ahead of its place in the
/// formation until the formation is within about two seconds' ride of the enemy, so a charge stays at
/// 8-10 m/s against a 14 m/s top speed and hits at a trot, and a ride-out barely outpaces infantry.
/// With the limit off the riders still reach top speed together, so the formation keeps its shape.
/// Marching and every formation that is not cavalry keep the vanilla limit.
///
/// Harmony because the limit has no other hook: it is computed inside HumanAIComponent, and its only
/// switch, FormationSpeedAdjustmentEnabled, turns it off for every formation on the field.
/// </summary>
public class GallopWhenCavalryChargesPatch : IPatch
{
    public MethodInfo? TargetMethod =>
        AccessTools.Method(typeof(HumanAIComponent), nameof(HumanAIComponent.GetDesiredSpeedInFormation));

    public MethodInfo? PatchMethod =>
        AccessTools.Method(typeof(GallopWhenCavalryChargesPatch), nameof(GallopWhenCharging));

    public PatchType PatchType => PatchType.Postfix;

    // Runs in the agents' parallel update, so it reads only cached formation state.
    private static void GallopWhenCharging(ref float __result, bool isCharging, Agent ___Agent)
    {
        var formation = ___Agent.Formation;

        if (!___Agent.HasMount || formation == null)
        {
            return;
        }

        var charging = isCharging && formation.QuerySystem.IsCavalryFormationReadOnly;
        var ridingOut = formation.AI.GetBehavior<CavalryChargeCycleBehavior>() is { IsRidingOut: true };

        if (charging || ridingOut)
        {
            __result = 1f;
        }
    }
}
