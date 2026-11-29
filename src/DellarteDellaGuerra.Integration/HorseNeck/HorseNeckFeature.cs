#nullable disable
using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.HorseNeck
{
    /// <summary>
    /// Rounded horse neck: a more arched, medieval-looking neck carriage for horses
    /// (raised neck base, arched neck, head brought towards the vertical), applied as a
    /// procedural bone correction after animation, so it works with any horse animation.
    /// Entry points called from <see cref="SubModule"/>.
    /// </summary>
    public static class HorseNeckFeature
    {
        private static bool _menuPatchesApplied;

        /// <summary>From OnSubModuleLoad: reads the settings. No Harmony patch here.</summary>
        public static void LoadConfig()
        {
            HorseNeckConfig.Load();
        }

        /// <summary>From OnBeforeInitialModuleScreenSetAsRoot, once the game (animations included) is loaded.</summary>
        public static void ApplyMenuPatches()
        {
            if (_menuPatchesApplied) return;
            _menuPatchesApplied = true;
            string error;
            try
            {
                error = HorseNeckMenuPatches.Apply(HorseNeckConfig.Current);
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            if (error != null)
                InformationManager.DisplayMessage(new InformationMessage("[DADG horse neck] Map / menus: " + error));
        }

        /// <summary>From OnBeforeMissionBehaviorInitialize. Settings are re-read for every mission.</summary>
        public static void AddMissionLogic(Mission mission)
        {
            HorseNeckConfig cfg = HorseNeckConfig.Load();
            if (cfg.Enabled) mission.AddMissionBehavior(new HorseNeckMissionLogic(cfg));
        }
    }
}
