#nullable disable
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade.View;

namespace DellarteDellaGuerra.Integration.HorseNeck
{
    /// <summary>
    /// Outside missions (campaign map, inventory, party, clan, save menu, encyclopedia, character
    /// creation) horses are built by other game functions: postfixes attach the neck script there.
    /// IMPORTANT: must be applied from OnBeforeInitialModuleScreenSetAsRoot, never from OnSubModuleLoad.
    /// Patching these methods too early initialises the game's ActionIndexCache before the action sets
    /// are loaded, and characters in menus and portraits then lie flat for the whole session.
    /// </summary>
    internal static class HorseNeckMenuPatches
    {
        private const string HarmonyId = "com.dadg.horseneck";

        /// <returns>null on success, otherwise a short description of what could not be patched.</returns>
        public static string Apply(HorseNeckConfig cfg)
        {
            if (!cfg.Enabled || !cfg.OutsideMissions) return null;

            var harmony = new HarmonyLib.Harmony(HarmonyId);
            int wanted = 0, applied = 0;

            // Campaign map, inventory, party, clan
            if (cfg.PatchAgentVisualsCreate)
            {
                wanted++;
                MethodInfo create = typeof(AgentVisuals).GetMethod("Create", BindingFlags.Static | BindingFlags.Public);
                if (create != null)
                {
                    harmony.Patch(create, postfix: Postfix(nameof(AfterAgentVisualsCreate)));
                    applied++;
                }
            }

            // Save menu, encyclopedia
            if (cfg.PatchBasicTableau)
            {
                wanted++;
                Type tableau = typeof(AgentVisuals).Assembly.GetType("TaleWorlds.MountAndBlade.View.Tableaus.BasicCharacterTableau");
                MethodInfo refresh = tableau?.GetMethod("RefreshCharacterTableau", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (refresh != null)
                {
                    harmony.Patch(refresh, postfix: Postfix(nameof(AfterEntityOwnerRefresh)));
                    applied++;
                }
            }

            // Character creation (SandBox.GauntletUI): these screens build their own horses
            if (cfg.PatchCharCreation)
            {
                wanted++;
                if (PatchCharacterCreation(harmony) > 0) applied++;
            }

            HorseNeckLog.Write("PATCH applied " + applied + "/" + wanted);
            return applied >= wanted ? null : "only " + applied + "/" + wanted + " hook points found";
        }

        private static HarmonyMethod Postfix(string name)
        {
            return new HarmonyMethod(typeof(HorseNeckMenuPatches).GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic));
        }

        private static int PatchCharacterCreation(HarmonyLib.Harmony harmony)
        {
            Assembly sandBoxUi = null;
            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (a.GetName().Name == "SandBox.GauntletUI")
                {
                    sandBoxUi = a;
                    break;
                }
            }
            if (sandBoxUi == null) return 0;

            var targets = new[]
            {
                new[] { "SandBox.GauntletUI.CharacterCreation.CharacterCreationOptionsStageView", "RefreshMountEntity" },
                new[] { "SandBox.GauntletUI.CharacterCreation.CharacterCreationReviewStageView", "RefreshMountEntity" },
                new[] { "SandBox.GauntletUI.CharacterCreation.CharacterCreationNarrativeStageView", "SpawnNonHumanNarrativeMenuCharacter" },
            };
            HarmonyMethod post = Postfix(nameof(AfterEntityOwnerRefresh));
            int count = 0;
            foreach (string[] t in targets)
            {
                Type type = sandBoxUi.GetType(t[0]);
                MethodInfo m = type?.GetMethod(t[1], BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (m != null)
                {
                    harmony.Patch(m, postfix: post);
                    count++;
                }
            }
            HorseNeckLog.Write("PATCH character creation " + count + "/3");
            return count;
        }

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

        // Walks the GameEntity / GameEntity[] / IEnumerable<GameEntity> fields of the refreshed object.
        private static void AfterEntityOwnerRefresh(object __instance)
        {
            try
            {
                foreach (FieldInfo f in __instance.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
                {
                    object v = f.GetValue(__instance);
                    if (v is GameEntity entity)
                    {
                        HorseNeckAttacher.TryAttach(entity);
                    }
                    else if (v is IEnumerable<GameEntity> entities)
                    {
                        foreach (GameEntity e in entities) HorseNeckAttacher.TryAttach(e);
                    }
                }
            }
            catch
            {
                // a postfix must never break the game
            }
        }
    }
}
