using System.Linq;
using System.Xml;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Infrastructure.Utils;
using TaleWorlds.CampaignSystem;

namespace DellarteDellaGuerra.Infrastructure.Scene
{
    /**
     * <summary>
     *  Replaces the vanilla land battle scenes with the ones from dadg_battle_scenes.xml.
     *  <br/>
     *  <br/>
     *  LoadSPBattleScenes appends, so without the removal SandBox's scenes keep being picked for any map patch
     *  index DADG does not list. Naval scenes are kept.
     * </summary>
     */
    public class DadgBattleSceneLoader
    {
        private readonly ILogger _logger;

        public DadgBattleSceneLoader(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<DadgBattleSceneLoader>();
        }

        public void Load()
        {
            var battleScenesFilePath = ResourceLocator.GetBattleScenesFilePath();
            if (battleScenesFilePath is null)
            {
                _logger.Warn("Could not find DADG battle scenes. Using SandBox's battle scenes instead");
                return;
            }

            var sceneDataManager = GameSceneDataManager.Instance;
            if (sceneDataManager is null) return;

            try
            {
                // The exposed MBReadOnlyList is the manager's live List, so it can be filtered directly.
                var scenes = sceneDataManager.SingleplayerBattleScenes;
                var vanillaCount = scenes.Count;
                sceneDataManager.LoadSPBattleScenes(battleScenesFilePath);
                var dadgLandScenes = scenes.Skip(vanillaCount).Where(scene => !scene.IsNaval).ToList();
                if (dadgLandScenes.Count == 0) return;

                scenes.RemoveAll(scene => !scene.IsNaval);
                scenes.AddRange(dadgLandScenes);
                _logger.Info($"Replaced vanilla land battle scenes with {dadgLandScenes.Count} DADG scenes");
            }
            catch (XmlException e)
            {
                _logger.Error($"Failed to load {battleScenesFilePath}: {e}");
            }
        }
    }
}
