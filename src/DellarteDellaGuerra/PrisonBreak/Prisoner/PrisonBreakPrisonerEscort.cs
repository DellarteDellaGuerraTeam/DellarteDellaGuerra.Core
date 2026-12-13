using System.Linq;
using DellarteDellaGuerra.Domain.PrisonBreak.Prisoner;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Prisoner
{
    /// <summary>
    /// The prisoner through one prison break: waiting in the cell, then freed and following or waiting on the
    /// player's word, fighting beside the player while a guard is alarmed (<see cref="PrisonBreakPrisonerSide"/>), and
    /// picking a weapon off the floor (<see cref="PrisonBreakWeaponFetch"/>). One escort per mission.
    /// </summary>
    public sealed class PrisonBreakPrisonerEscort
    {
        private const float NearDistanceSquared = 25f;

        private readonly PrisonBreakPrisonerAgent _prisonBreakPrisonerAgent;
        private readonly PrisonBreakPrisonerSide _prisonBreakPrisonerSide;
        private readonly PrisonBreakWeaponFetch _prisonBreakWeaponFetch;
        private bool _isFollowing;
        private bool _isFighting;

        public PrisonBreakPrisonerEscort(PrisonBreakPrisonerAgent prisonBreakPrisonerAgent,
            PrisonBreakPrisonerSide prisonBreakPrisonerSide, PrisonBreakWeaponFetch prisonBreakWeaponFetch)
        {
            _prisonBreakPrisonerAgent = prisonBreakPrisonerAgent;
            _prisonBreakPrisonerSide = prisonBreakPrisonerSide;
            _prisonBreakWeaponFetch = prisonBreakWeaponFetch;
        }

        /// <summary>The prisoner's agent; null once they are down.</summary>
        public Agent? PrisonerAgent { get; private set; }

        public bool IsFreed { get; private set; }

        /// <summary>Within a few metres of the player.</summary>
        public bool IsNear { get; private set; }

        /// <summary>Readies the spawned prisoner: unarmed, on no side, waiting in the cell, seated where there is a seat.</summary>
        public void Place(Mission mission, CharacterObject prisonerCharacter)
        {
            PrisonerAgent = mission.Agents.First(agent => agent.Character == prisonerCharacter);
            _prisonBreakPrisonerAgent.Prepare(PrisonerAgent, prisonerCharacter);
            ApplySide(mission, false);
            SetFollowing(false);
            _prisonBreakPrisonerAgent.SitDown(PrisonerAgent);
        }

        public void RememberWeaponsOf(Agent guard) => _prisonBreakWeaponFetch.RememberWeaponsOf(guard);

        public void Free(bool isFollowing)
        {
            if (PrisonerAgent == null)
            {
                return;
            }

            IsFreed = true;
            _prisonBreakPrisonerAgent.UseSoldierAnimations(PrisonerAgent);
            SetFollowing(isFollowing);
        }

        /// <summary>The player's word: follow if waiting, wait if following. Taken up after any fight or weapon fetch.</summary>
        public void ToggleFollowing()
        {
            _isFollowing = !_isFollowing;

            if (!_isFighting && !_prisonBreakWeaponFetch.IsBusy)
            {
                SetFollowing(_isFollowing);
            }
        }

        public void OnAlarmedStateChanged(Agent agent, Agent.AIStateFlag flag)
        {
            if (agent == PrisonerAgent && IsFreed && !_isFighting && !_prisonBreakWeaponFetch.IsBusy && flag != Agent.AIStateFlag.Cautious)
            {
                SetFollowing(true);
            }
        }

        /// <returns>Whether it was the prisoner.</returns>
        public bool OnRemoved(Agent agent)
        {
            if (agent != PrisonerAgent)
            {
                return false;
            }

            PrisonerAgent = null;
            return true;
        }

        /// <summary>Puts the prisoner on the side they belong to now that the guards are down, if they are.</summary>
        public void OnGuardsDown(Mission mission) => ApplySide(mission, true);

        public void UpdateFighting(Mission mission, bool isAnyGuardAlarmed, bool areGuardsDown)
        {
            if (PrisonerAgent == null || !IsFreed || _prisonBreakWeaponFetch.IsBusy)
            {
                return;
            }

            bool shouldFight = _prisonBreakPrisonerSide.ShouldFight(IsFreed, isAnyGuardAlarmed);

            if (shouldFight && !_isFighting)
            {
                _isFighting = true;
                ApplySide(mission, areGuardsDown);
                _prisonBreakPrisonerAgent.JoinFight(PrisonerAgent);
            }
            else if (!shouldFight && _isFighting)
            {
                // Still flagged as fighting while their alarm is reset, so that reset does not make them follow.
                SetFollowing(_isFollowing);
                _isFighting = false;
                ApplySide(mission, areGuardsDown);
            }
        }

        /// <returns>Whether the prisoner came within or went beyond a few metres of the player.</returns>
        public bool Tick(Mission mission, float dt, bool isAnyGuardAlarmed, bool areGuardsDown)
        {
            if (PrisonerAgent == null || !IsFreed)
            {
                return false;
            }

            // Once they have picked up a weapon, the prisoner goes back to what the player told them.
            if (_prisonBreakWeaponFetch.Tick(mission, PrisonerAgent, dt))
            {
                ResumeOrders(mission, isAnyGuardAlarmed, areGuardsDown);
            }

            return UpdateNear();
        }

        private void ResumeOrders(Mission mission, bool isAnyGuardAlarmed, bool areGuardsDown)
        {
            if (_isFighting)
            {
                _prisonBreakPrisonerAgent.JoinFight(PrisonerAgent!);
            }
            else
            {
                SetFollowing(_isFollowing);
            }

            UpdateFighting(mission, isAnyGuardAlarmed, areGuardsDown);
        }

        private bool UpdateNear()
        {
            if (Agent.Main == null || PrisonerAgent == null)
            {
                return false;
            }

            bool isNear = Agent.Main.Position.DistanceSquared(PrisonerAgent.Position) < NearDistanceSquared;

            if (isNear == IsNear)
            {
                return false;
            }

            IsNear = isNear;
            return true;
        }

        private void SetFollowing(bool follow)
        {
            if (PrisonerAgent == null)
            {
                return;
            }

            _isFollowing = follow;
            _prisonBreakPrisonerAgent.SetFollowing(PrisonerAgent, follow);
        }

        private void ApplySide(Mission mission, bool areGuardsDown)
        {
            Team? team = _prisonBreakPrisonerSide.IsOnPlayerSide(IsFreed, _isFighting, areGuardsDown) ? mission.PlayerTeam : null;

            if (PrisonerAgent != null && PrisonerAgent.Team != team)
            {
                PrisonerAgent.SetTeam(team, true);
            }
        }
    }
}
