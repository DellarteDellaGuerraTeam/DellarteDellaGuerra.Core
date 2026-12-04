#nullable disable
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade.View;

namespace DellarteDellaGuerra.Integration.HorseNeck
{
    /// <summary>
    /// Outside missions (campaign map, inventory, party, clan, save menu, encyclopedia, character
    /// creation) horses are built by other game functions: these postfixes attach the neck script there.
    /// The patches are registered in DadgServiceContainer.RegisterPatches and applied by the module's
    /// Harmony patcher. A patch whose hook point is switched off in horse_neck.xml has no target method.
    /// </summary>
    internal static class HorseNeckMenuPatches
    {
        /// <summary>True when the map / menu hooks are wanted (settings read before the patches are applied).</summary>
        internal static bool Wanted(Func<HorseNeckConfig, bool> hookPoint)
        {
            HorseNeckConfig cfg = HorseNeckConfig.Current;
            return cfg.Enabled && cfg.OutsideMissions && hookPoint(cfg);
        }

        internal static MethodInfo Postfix(string name)
        {
            return AccessTools.Method(typeof(HorseNeckMenuPatches), name);
        }

        [SuppressMessage("ReSharper", "InconsistentNaming")]
        private static void AfterAgentVisualsCreate(AgentVisuals __result)
        {
            try
            {
                if (__result != null) HorseNeckAttacher.TryAttach(__result.GetEntity());
            }
            catch
            {
                // a postfix must never break the game
            }
        }

        // Save menu, encyclopedia and character creation views rebuild their horses outside AgentVisuals.Create.
        // Their tick methods are hooked: each tick, the mount fields are read and the neck script is
        // attached when the mount entities (or their skeletons) changed since the previous tick.
        private static readonly string[] MountFieldNames = { "_currentMounts", "_mountEntity", "_currentMenuMountEntities" };
        private static readonly ConditionalWeakTable<object, UIntPtr[]> SeenMounts = new ConditionalWeakTable<object, UIntPtr[]>();

        [SuppressMessage("ReSharper", "InconsistentNaming")]
        private static void AfterViewTick(object __instance)
        {
            try
            {
                var mounts = new List<GameEntity>();
                foreach (string name in MountFieldNames)
                {
                    object value = AccessTools.Field(__instance.GetType(), name)?.GetValue(__instance);
                    if (value is GameEntity single) mounts.Add(single);
                    else if (value is IEnumerable<GameEntity> many) mounts.AddRange(many.Where(m => m != null));
                }

                var now = new UIntPtr[mounts.Count * 2];
                for (int i = 0; i < mounts.Count; i++)
                {
                    now[i * 2] = mounts[i].Pointer;
                    now[i * 2 + 1] = mounts[i].Skeleton?.Pointer ?? UIntPtr.Zero;
                }
                if (SeenMounts.TryGetValue(__instance, out UIntPtr[] last) && last.SequenceEqual(now)) return;
                SeenMounts.Remove(__instance);
                SeenMounts.Add(__instance, now);

                foreach (GameEntity m in mounts) HorseNeckAttacher.TryAttach(m);
            }
            catch
            {
                // a postfix must never break the game
            }
        }

        /// <summary>A view's tick method, looked up by type name (character creation lives in SandBox.GauntletUI).</summary>
        internal static MethodInfo TickMethod(string typeName, string methodName)
        {
            Type type = AccessTools.TypeByName(typeName);
            return type == null ? null : AccessTools.Method(type, methodName);
        }
    }

    /// <summary>Campaign map, inventory, party, clan: every AgentVisuals built by the game.</summary>
    public class HorseNeckAgentVisualsCreatePatch : IPatch
    {
        public MethodInfo TargetMethod => HorseNeckMenuPatches.Wanted(c => c.PatchAgentVisualsCreate)
            ? AccessTools.Method(typeof(AgentVisuals), nameof(AgentVisuals.Create))
            : null;

        public MethodInfo PatchMethod => HorseNeckMenuPatches.Postfix("AfterAgentVisualsCreate");

        public PatchType PatchType => PatchType.Postfix;
    }

    // The hooks below are tick methods on purpose. The methods that build these horses
    // (BasicCharacterTableau.RefreshCharacterTableau, the stage views' RefreshMountEntity and
    // SpawnNonHumanNarrativeMenuCharacter) reference ActionIndexCache animations: patching them while the
    // module loads, before the action sets are loaded, leaves the animation references empty and menu
    // characters lie flat. The tick methods have no animation reference.

    /// <summary>Save menu and encyclopedia portraits.</summary>
    public class HorseNeckBasicCharacterTableauPatch : IPatch
    {
        public MethodInfo TargetMethod => HorseNeckMenuPatches.Wanted(c => c.PatchBasicTableau)
            ? HorseNeckMenuPatches.TickMethod("TaleWorlds.MountAndBlade.View.Tableaus.BasicCharacterTableau", "OnTick")
            : null;

        public MethodInfo PatchMethod => HorseNeckMenuPatches.Postfix("AfterViewTick");

        public PatchType PatchType => PatchType.Postfix;
    }

    /// <summary>Character creation, options stage (culture, background...).</summary>
    public class HorseNeckCharacterCreationOptionsPatch : IPatch
    {
        public MethodInfo TargetMethod => HorseNeckMenuPatches.Wanted(c => c.PatchCharCreation)
            ? HorseNeckMenuPatches.TickMethod("SandBox.GauntletUI.CharacterCreation.CharacterCreationOptionsStageView", "Tick")
            : null;

        public MethodInfo PatchMethod => HorseNeckMenuPatches.Postfix("AfterViewTick");

        public PatchType PatchType => PatchType.Postfix;
    }

    /// <summary>Character creation, review stage.</summary>
    public class HorseNeckCharacterCreationReviewPatch : IPatch
    {
        public MethodInfo TargetMethod => HorseNeckMenuPatches.Wanted(c => c.PatchCharCreation)
            ? HorseNeckMenuPatches.TickMethod("SandBox.GauntletUI.CharacterCreation.CharacterCreationReviewStageView", "Tick")
            : null;

        public MethodInfo PatchMethod => HorseNeckMenuPatches.Postfix("AfterViewTick");

        public PatchType PatchType => PatchType.Postfix;
    }

    /// <summary>Character creation, narrative stages.</summary>
    public class HorseNeckCharacterCreationNarrativePatch : IPatch
    {
        public MethodInfo TargetMethod => HorseNeckMenuPatches.Wanted(c => c.PatchCharCreation)
            ? HorseNeckMenuPatches.TickMethod("SandBox.GauntletUI.CharacterCreation.CharacterCreationNarrativeStageView", "Tick")
            : null;

        public MethodInfo PatchMethod => HorseNeckMenuPatches.Postfix("AfterViewTick");

        public PatchType PatchType => PatchType.Postfix;
    }
}
