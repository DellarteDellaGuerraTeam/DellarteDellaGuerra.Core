using System.Collections.Generic;
using SandBox.View;
using SandBox.View.Missions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.MissionViews.Sound;

namespace DellarteDellaGuerra.PrisonBreak.Missions
{
    /// <summary>
    /// The screens of the prison break mission: vanilla 1.5.7's, plus the conversation screen and camera so the
    /// player can talk to the prisoner. The engine uses the view method of the last loaded module for a mission
    /// name, so this one replaces vanilla's.
    /// </summary>
    [ViewCreatorModule]
    public class PrisonBreakViewCreatorModule
    {
        [ViewMethod("PrisonBreak")]
        public static MissionView[] OpenPrisonBreakMission(Mission mission)
        {
            return new List<MissionView>
            {
                new MissionCampaignView(),
                new MissionConversationCameraView(),
                SandBoxViewCreator.CreateMissionConversationView(mission),
                ViewCreator.CreateMissionSingleplayerEscapeMenu(CampaignOptions.IsIronmanMode),
                ViewCreator.CreateOptionsUIHandler(),
                ViewCreator.CreateMissionMainAgentEquipDropView(mission),
                new MissionSingleplayerViewHandler(),
                ViewCreator.CreateMissionAgentStatusUIHandler(mission),
                ViewCreator.CreateMissionMainAgentEquipmentController(mission),
                new MusicSilencedMissionView(),
                ViewCreator.CreateMissionLeaveView(),
                SandBoxViewCreator.CreateMissionNameMarkerUIHandler(mission),
                SandBoxViewCreator.CreateMissionStealthFailCounter(),
                new MissionItemContourControllerView(),
                new MissionAgentContourControllerView(),
                SandBoxViewCreator.CreateMissionAgentAlarmStateView(mission),
                ViewCreator.CreateSingleplayerMissionKillNotificationUIHandler(),
                ViewCreator.CreateMissionObjectiveView(null)
            }.ToArray();
        }
    }
}
