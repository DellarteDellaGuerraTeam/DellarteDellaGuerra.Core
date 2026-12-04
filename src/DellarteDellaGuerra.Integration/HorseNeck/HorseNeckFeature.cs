#nullable disable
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
        /// <summary>
        /// From OnSubModuleLoad, before the DI patcher applies the patches: the map / menu patches
        /// (see <see cref="HorseNeckMenuPatches"/>) read these settings.
        /// </summary>
        public static void LoadConfig()
        {
            HorseNeckConfig.Load();
        }

        /// <summary>From OnBeforeMissionBehaviorInitialize. Settings are re-read for every mission.</summary>
        public static void AddMissionLogic(Mission mission)
        {
            HorseNeckConfig cfg = HorseNeckConfig.Load();
            if (cfg.Enabled) mission.AddMissionBehavior(new HorseNeckMissionLogic(cfg));
        }
    }
}
