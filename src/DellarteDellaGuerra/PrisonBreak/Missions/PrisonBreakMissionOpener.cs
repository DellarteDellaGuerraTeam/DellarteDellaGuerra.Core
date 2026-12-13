using System.Collections.Generic;
using DellarteDellaGuerra.Domain.PrisonBreak.Guards;
using DellarteDellaGuerra.Domain.PrisonBreak.Noise;
using DellarteDellaGuerra.PrisonBreak.Guards;
using DellarteDellaGuerra.PrisonBreak.Noise;
using SandBox;
using SandBox.Conversation.MissionLogics;
using SandBox.Missions.MissionLogics;
using SandBox.Missions.MissionLogics.Towns;
using SandBox.Objects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.MissionLogics;
using TaleWorlds.MountAndBlade.Source.Missions;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers;

namespace DellarteDellaGuerra.PrisonBreak.Missions
{
    /// <summary>
    /// Opens the pre-stealth prison break. The behaviours are 1.5.7's prison break list without its
    /// stealth pieces that need scene data or end the mission on detection (stealth areas, patrol points,
    /// fail counter), keeping corpse dragging, with DADG's controller in place of vanilla's
    /// (<see cref="PrisonBreakControllerFactory"/>). The mission keeps the name "PrisonBreak" so it gets vanilla's
    /// prison break screen.
    /// </summary>
    public sealed class PrisonBreakMissionOpener
    {
        private const string MissionName = "PrisonBreak";
        private const string SceneLevel = "prison_break";
        private const string PlayerSpawnTag = "sp_prison_break";

        private readonly PrisonBreakFootstepHearing _prisonBreakFootstepHearing;
        private readonly PrisonBreakCorpseSearchOrders _prisonBreakCorpseSearchOrders;
        private readonly PrisonBreakGuardSight _prisonBreakGuardSight;
        private readonly PrisonBreakGuardAlarm _prisonBreakGuardAlarm;
        private readonly PrisonBreakNoiseMuffler _prisonBreakNoiseMuffler;
        private readonly ThrownNoise _thrownNoise;
        private readonly PrisonBreakControllerFactory _prisonBreakControllerFactory;

        public PrisonBreakMissionOpener(PrisonBreakFootstepHearing prisonBreakFootstepHearing,
            PrisonBreakCorpseSearchOrders prisonBreakCorpseSearchOrders, PrisonBreakGuardSight prisonBreakGuardSight,
            PrisonBreakGuardAlarm prisonBreakGuardAlarm, PrisonBreakNoiseMuffler prisonBreakNoiseMuffler, ThrownNoise thrownNoise,
            PrisonBreakControllerFactory prisonBreakControllerFactory)
        {
            _prisonBreakFootstepHearing = prisonBreakFootstepHearing;
            _prisonBreakCorpseSearchOrders = prisonBreakCorpseSearchOrders;
            _prisonBreakGuardSight = prisonBreakGuardSight;
            _prisonBreakGuardAlarm = prisonBreakGuardAlarm;
            _prisonBreakNoiseMuffler = prisonBreakNoiseMuffler;
            _thrownNoise = thrownNoise;
            _prisonBreakControllerFactory = prisonBreakControllerFactory;
        }

        public IMission Open(string scene, Location location, CharacterObject prisonerCharacter)
        {
            MissionInitializerRecord record = SandBoxMissions.CreateSandBoxMissionInitializerRecord(scene, SceneLevel, true, DecalAtlasGroup.Town);
            record.DisableCorpseFadeOut = true;

            Mission mission = MissionState.OpenNew(MissionName, record, _ => Behaviors(location, prisonerCharacter));
            mission.ForceNoFriendlyFire = true;

            return mission;
        }

        private MissionBehavior[] Behaviors(Location location, CharacterObject prisonerCharacter)
        {
            List<MissionBehavior> behaviors = new List<MissionBehavior>
            {
                new MissionOptionsComponent(),
                new CampaignMissionComponent(),
                new MissionBasicTeamLogic(),
                new BasicLeaveMissionLogic(),
                new LeaveMissionLogic(),
                new SandBoxMissionHandler(),
                new BattleAgentLogic(),
                new MissionAgentLookHandler(),
                new MissionAgentHandler(),
                new MissionLocationLogic(location, PlayerSpawnTag),
                new HeroSkillHandler(),
                new AgentHumanAILogic(),
                new MissionCrimeHandler(),
                new MissionFacialAnimationHandler(),
                new LocationItemSpawnHandler(),
                // Vanilla's prison break screen shows objectives and complains without this logic.
                new MissionObjectiveLogic(),
                new PrisonBreakStandGuardConverter(),
                new PrisonBreakGuardSenses(_prisonBreakFootstepHearing, _prisonBreakCorpseSearchOrders, _prisonBreakGuardSight,
                    _prisonBreakGuardAlarm, _prisonBreakNoiseMuffler),
                new PrisonBreakGuardAlarmSpread(),
                new PrisonBreakThrownNoiseListener(_thrownNoise),
                new CorpseDraggingMissionLogic(),
                new MissionConversationLogic()
            };

            behaviors.AddRange(_prisonBreakControllerFactory.Create(prisonerCharacter));
            behaviors.Add(new VisualTrackerMissionBehavior());
            behaviors.Add(new EquipmentControllerLeaveLogic());
            behaviors.Add(new BattleSurgeonLogic());

            return behaviors.ToArray();
        }
    }
}
