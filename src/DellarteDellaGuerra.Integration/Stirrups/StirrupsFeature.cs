#nullable disable
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.Stirrups
{
    /// <summary>
    /// Stirrups: steel stirrups hanging from the saddle on leather straps. When the horse is ridden they sit
    /// under the rider's feet; when the rider dismounts, falls or dies they drop back and hang along the horse.
    /// Stirrups and straps are built by code (no 3D asset). Entry points called from <see cref="SubModule"/>.
    /// </summary>
    public static class StirrupsFeature
    {
        private static float _reloadTimer;

        /// <summary>
        /// From OnSubModuleLoad, before the DI patcher applies the patches: the map / menu patches
        /// (see <see cref="StirrupsPatches"/>) read these settings.
        /// </summary>
        public static void LoadConfig()
        {
            StirrupConfig.Load();
        }

        /// <summary>From OnBeforeMissionBehaviorInitialize. Settings are re-read for every mission.</summary>
        public static void AddMissionLogic(Mission mission)
        {
            StirrupConfig cfg = StirrupConfig.Load();
            if (cfg.Enabled) mission.AddMissionBehavior(new StirrupsLogic(cfg));
        }

        /// <summary>From OnApplicationTick: outside missions, re-reads stirrups.xml when it changed (tuning without restarting).</summary>
        public static void Tick(float dt)
        {
            _reloadTimer += dt;
            if (_reloadTimer < 1f || Mission.Current != null) return;
            _reloadTimer = 0f;
            if (StirrupConfig.ReloadIfChanged()) StirrupMeshes.ResetSteel();
        }
    }
}
