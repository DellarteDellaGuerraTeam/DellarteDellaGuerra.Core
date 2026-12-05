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

namespace DellarteDellaGuerra.Integration.Stirrups
{
    /// <summary>
    /// Outside missions (campaign map, inventory, party, clan, save menu, encyclopedia, character creation)
    /// horses and riders are built by other game functions: these postfixes put a tracker script on them
    /// (<see cref="DadgStirrupTracker"/>), which places the stirrups every frame.
    /// The patches are registered in DadgServiceContainer.RegisterPatches. With outside_missions="false"
    /// in stirrups.xml they have no target method and are skipped.
    /// </summary>
    internal static class StirrupsPatches
    {
        internal static bool Wanted()
        {
            StirrupConfig cfg = StirrupConfig.Current;
            return cfg.Enabled && cfg.OutsideMissions;
        }

        internal static MethodInfo Postfix(string name)
        {
            return AccessTools.Method(typeof(StirrupsPatches), name);
        }

        /// <summary>A view's tick method, looked up by type name (character creation lives in SandBox.GauntletUI).</summary>
        internal static MethodInfo TickMethod(string typeName, string methodName)
        {
            Type type = AccessTools.TypeByName(typeName);
            return type == null ? null : AccessTools.Method(type, methodName);
        }

        [SuppressMessage("ReSharper", "InconsistentNaming")]
        private static void AfterAgentVisualsCreate(AgentVisuals __result)
        {
            try
            {
                if (__result != null) DadgStirrupTracker.Track(__result.GetEntity(), __result.GetVisuals());
            }
            catch
            {
                // a postfix must never break the game
            }
        }

        // Save menu, encyclopedia and character creation views build their characters and horses outside
        // AgentVisuals.Create. Each tick, their entity fields are read and the tracker is added when the
        // entities (or their skeletons) changed since the previous tick.
        private static readonly ConditionalWeakTable<object, UIntPtr[]> Seen = new ConditionalWeakTable<object, UIntPtr[]>();

        [SuppressMessage("ReSharper", "InconsistentNaming")]
        private static void AfterViewTick(object __instance)
        {
            try
            {
                var entities = new List<GameEntity>();
                foreach (FieldInfo f in __instance.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
                {
                    object v = f.GetValue(__instance);
                    if (v is GameEntity single) entities.Add(single);
                    else if (v is IEnumerable<GameEntity> many) entities.AddRange(many.Where(e => e != null));
                }

                var now = new UIntPtr[entities.Count * 2];
                for (int i = 0; i < entities.Count; i++)
                {
                    now[i * 2] = entities[i].Pointer;
                    now[i * 2 + 1] = entities[i].Skeleton?.Pointer ?? UIntPtr.Zero;
                }
                if (Seen.TryGetValue(__instance, out UIntPtr[] last) && last.SequenceEqual(now)) return;
                Seen.Remove(__instance);
                Seen.Add(__instance, now);

                foreach (GameEntity e in entities) DadgStirrupTracker.Track(e, null);
            }
            catch
            {
                // a postfix must never break the game
            }
        }
    }

    /// <summary>Campaign map, inventory, party, clan, conversations: every AgentVisuals built by the game.</summary>
    public class StirrupsAgentVisualsCreatePatch : IPatch
    {
        public MethodInfo TargetMethod => StirrupsPatches.Wanted()
            ? AccessTools.Method(typeof(AgentVisuals), nameof(AgentVisuals.Create))
            : null;

        public MethodInfo PatchMethod => StirrupsPatches.Postfix("AfterAgentVisualsCreate");

        public PatchType PatchType => PatchType.Postfix;
    }

    // The hooks below are tick methods on purpose, as for the rounded horse neck: the methods that build these
    // characters reference ActionIndexCache animations, and patching them while the module loads leaves the
    // animation references empty, so menu characters lie flat. The tick methods have no animation reference.

    /// <summary>Save menu and encyclopedia portraits.</summary>
    public class StirrupsBasicCharacterTableauPatch : IPatch
    {
        public MethodInfo TargetMethod => StirrupsPatches.Wanted()
            ? StirrupsPatches.TickMethod("TaleWorlds.MountAndBlade.View.Tableaus.BasicCharacterTableau", "OnTick")
            : null;

        public MethodInfo PatchMethod => StirrupsPatches.Postfix("AfterViewTick");

        public PatchType PatchType => PatchType.Postfix;
    }

    /// <summary>Character creation, options stage.</summary>
    public class StirrupsCharacterCreationOptionsPatch : IPatch
    {
        public MethodInfo TargetMethod => StirrupsPatches.Wanted()
            ? StirrupsPatches.TickMethod("SandBox.GauntletUI.CharacterCreation.CharacterCreationOptionsStageView", "Tick")
            : null;

        public MethodInfo PatchMethod => StirrupsPatches.Postfix("AfterViewTick");

        public PatchType PatchType => PatchType.Postfix;
    }

    /// <summary>Character creation, review stage.</summary>
    public class StirrupsCharacterCreationReviewPatch : IPatch
    {
        public MethodInfo TargetMethod => StirrupsPatches.Wanted()
            ? StirrupsPatches.TickMethod("SandBox.GauntletUI.CharacterCreation.CharacterCreationReviewStageView", "Tick")
            : null;

        public MethodInfo PatchMethod => StirrupsPatches.Postfix("AfterViewTick");

        public PatchType PatchType => PatchType.Postfix;
    }

    /// <summary>Character creation, narrative stages.</summary>
    public class StirrupsCharacterCreationNarrativePatch : IPatch
    {
        public MethodInfo TargetMethod => StirrupsPatches.Wanted()
            ? StirrupsPatches.TickMethod("SandBox.GauntletUI.CharacterCreation.CharacterCreationNarrativeStageView", "Tick")
            : null;

        public MethodInfo PatchMethod => StirrupsPatches.Postfix("AfterViewTick");

        public PatchType PatchType => PatchType.Postfix;
    }
}
