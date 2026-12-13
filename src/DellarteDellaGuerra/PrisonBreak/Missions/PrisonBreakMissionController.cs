using DellarteDellaGuerra.Domain.PrisonBreak.Missions;
using DellarteDellaGuerra.PrisonBreak.Guards;
using DellarteDellaGuerra.PrisonBreak.Noise;
using DellarteDellaGuerra.PrisonBreak.Prisoner;
using SandBox;
using SandBox.Conversation.MissionLogics;
using SandBox.Missions.MissionLogics;
using SandBox.Objects.AnimationPoints;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Missions
{
    /// <summary>
    /// The prison break as it played before the 1.3 stealth rework, ported from the 1.2.12
    /// <c>SandBox.Missions.MissionLogics.Towns.PrisonBreakMissionController</c>. The prisoner waits in
    /// the cell until the player tells them to follow (<see cref="PrisonBreakPrisonerEscort"/>), guards stand at the
    /// dungeon's area markers, there is no stealth fail counter, and the way out only opens for the freed prisoner
    /// while no guard is alarmed (<see cref="PrisonBreakExitDoors"/>). <see cref="PrisonBreakMissionEnd"/> ends it.
    /// </summary>
    public sealed class PrisonBreakMissionController : MissionLogic
    {
        private readonly CharacterObject _prisonerCharacter;
        private readonly PrisonBreakPrisonerEscort _prisonBreakPrisonerEscort;
        private readonly PrisonBreakPrisonerFocusText _prisonBreakPrisonerFocusText;
        private readonly PrisonBreakGuardRoster _prisonBreakGuardRoster;
        private readonly PrisonBreakStoneHintNotice _prisonBreakStoneHintNotice;
        private readonly PrisonBreakExitDoors _prisonBreakExitDoors;
        private MissionConversationLogic? _missionConversationLogic;

        public PrisonBreakMissionController(CharacterObject prisonerCharacter, PrisonBreakPrisonerEscort prisonBreakPrisonerEscort,
            PrisonBreakPrisonerFocusText prisonBreakPrisonerFocusText, PrisonBreakGuardRoster prisonBreakGuardRoster,
            PrisonBreakStoneHintNotice prisonBreakStoneHintNotice, PrisonBreakExitDoors prisonBreakExitDoors)
        {
            _prisonerCharacter = prisonerCharacter;
            _prisonBreakPrisonerEscort = prisonBreakPrisonerEscort;
            _prisonBreakPrisonerFocusText = prisonBreakPrisonerFocusText;
            _prisonBreakGuardRoster = prisonBreakGuardRoster;
            _prisonBreakStoneHintNotice = prisonBreakStoneHintNotice;
            _prisonBreakExitDoors = prisonBreakExitDoors;
        }

        public override void OnCreated()
        {
            base.OnCreated();
            Mission.DoesMissionRequireCivilianEquipment = true;
        }

        public override void OnBehaviorInitialize()
        {
            Mission.IsAgentInteractionAllowed_AdditionalCondition += IsAgentInteractionAllowed;
        }

        public override void AfterStart()
        {
            Mission.SetMissionMode(MissionMode.Stealth, true);
            Mission.IsInventoryAccessible = false;
            Mission.IsQuestScreenAccessible = true;

            MissionAgentHandler missionAgentHandler = Mission.GetMissionBehavior<MissionAgentHandler>();
            _prisonBreakExitDoors.Shut(Mission);
            Mission.AllowAiTicking = false;
            SandBoxHelpers.MissionHelper.SpawnPlayer(civilianEquipment: true, noHorses: true);
            MatrixFrame playerSpawnFrame = Agent.Main.Frame;
            _prisonBreakStoneHintNotice.HandOutStones(Agent.Main);
            missionAgentHandler.SpawnLocationCharacters();
            Mission.AllowAiTicking = true;

            Mission.PlayerTeam.SetIsEnemyOf(Mission.PlayerEnemyTeam, true);
            _prisonBreakPrisonerEscort.Place(Mission, _prisonerCharacter);

            _prisonBreakGuardRoster.Post(Mission, missionAgentHandler, playerSpawnFrame);

            foreach (Agent guardAgent in _prisonBreakGuardRoster.GuardAgents)
            {
                _prisonBreakPrisonerEscort.RememberWeaponsOf(guardAgent);
            }

            Mission.FocusableObjectInformationProvider.AddInfoCallback(_prisonBreakPrisonerFocusText.Fill);
            UpdateExit();

            // Conversations only start through the prisoner interaction below, never with a guard.
            _missionConversationLogic = Mission.GetMissionBehavior<MissionConversationLogic>();
            _missionConversationLogic?.DisableStartConversation(true);
        }

        public override void OnAfterMissionLoadingFinished()
        {
            Mission.OnInitialSpawnCompleted(BattleSideEnum.None);
        }

        public override void OnMissionTick(float dt)
        {
            _prisonBreakGuardRoster.FadeOutSurplus();
            Agent? soldier = _prisonBreakGuardRoster.SendDueReinforcement(Mission);

            if (soldier != null)
            {
                _prisonBreakPrisonerEscort.RememberWeaponsOf(soldier);
                UpdateExit();
            }

            if (_prisonBreakPrisonerEscort.Tick(Mission, dt, _prisonBreakGuardRoster.IsAnyAlarmed, _prisonBreakGuardRoster.AreDown))
            {
                UpdateExit();
            }
        }

        // Guards stay on their feet: they never sit down or lean on an animation point.
        public override void OnObjectUsed(Agent userAgent, UsableMissionObject usedObject)
        {
            if (usedObject is AnimationPoint && _prisonBreakGuardRoster.Contains(userAgent))
            {
                userAgent.StopUsingGameObject();
            }
        }

        public override void OnAgentInteraction(Agent userAgent, Agent agent, sbyte agentBoneIndex)
        {
            if (userAgent != Agent.Main || agent != _prisonBreakPrisonerEscort.PrisonerAgent)
            {
                return;
            }

            // The player first talks to the prisoner, which frees them (PrisonBreakRescueDialogueBehavior); only
            // then does the interaction tell them to follow or wait.
            if (!_prisonBreakPrisonerEscort.IsFreed)
            {
                _missionConversationLogic?.StartConversation(agent, false);
                return;
            }

            _prisonBreakPrisonerEscort.ToggleFollowing();
        }

        public bool IsAwaitingRescue(Hero hero) =>
            !_prisonBreakPrisonerEscort.IsFreed && _prisonBreakPrisonerEscort.PrisonerAgent != null &&
            _prisonerCharacter.HeroObject == hero;

        public void FreePrisoner(bool isFollowing)
        {
            if (_prisonBreakPrisonerEscort.PrisonerAgent == null)
            {
                return;
            }

            _prisonBreakPrisonerEscort.Free(isFollowing);
            StartSecondPhaseIfReady();
            UpdatePrisonerFighting();
            UpdateExit();
        }

        public override bool IsThereAgentAction(Agent userAgent, Agent otherAgent) =>
            userAgent == Agent.Main && otherAgent == _prisonBreakPrisonerEscort.PrisonerAgent;

        public override void OnAgentAlarmedStateChanged(Agent agent, Agent.AIStateFlag flag)
        {
            _prisonBreakPrisonerEscort.OnAlarmedStateChanged(agent, flag);

            if (_prisonBreakGuardRoster.Contains(agent))
            {
                UpdatePrisonerFighting();
            }

            UpdateExit();
        }

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            if (_prisonBreakPrisonerEscort.OnRemoved(affectedAgent))
            {
                UpdateExit();
                return;
            }

            if (!_prisonBreakGuardRoster.Remove(affectedAgent))
            {
                return;
            }

            StartSecondPhaseIfReady();

            UpdatePrisonerFighting();
            UpdateExit();
        }

        protected override void OnEndMission()
        {
            Mission.IsAgentInteractionAllowed_AdditionalCondition -= IsAgentInteractionAllowed;
        }

        // Nothing moves on until the player has freed the prisoner. Once every guard is also down, the prisoner joins
        // the player's side and one soldier comes down to check on the dungeon, spawned on the next tick, outside the
        // engine's agent removal.
        private void StartSecondPhaseIfReady()
        {
            if (!_prisonBreakPrisonerEscort.IsFreed || !_prisonBreakGuardRoster.CanCallReinforcement)
            {
                return;
            }

            _prisonBreakPrisonerEscort.OnGuardsDown(Mission);
            _prisonBreakGuardRoster.CallReinforcement();
        }

        private void UpdatePrisonerFighting() =>
            _prisonBreakPrisonerEscort.UpdateFighting(Mission, _prisonBreakGuardRoster.IsAnyAlarmed, _prisonBreakGuardRoster.AreDown);

        private void UpdateExit() =>
            _prisonBreakExitDoors.Update(Mission, new PrisonBreakSituation(
                _prisonBreakPrisonerEscort.PrisonerAgent == null, _prisonBreakPrisonerEscort.IsFreed,
                _prisonBreakPrisonerEscort.IsNear, _prisonBreakGuardRoster.IsAnyLeft, _prisonBreakGuardRoster.IsAnyAlarmed));

        private static bool IsAgentInteractionAllowed() => true;
    }
}
