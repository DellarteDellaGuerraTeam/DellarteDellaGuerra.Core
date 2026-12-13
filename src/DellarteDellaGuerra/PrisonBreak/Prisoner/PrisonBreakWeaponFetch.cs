using System.Collections.Generic;
using System.Linq;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Prisoner
{
    /// <summary>
    /// Arms the freed prisoner, who has no weapon of their own, from the floor: while they have no melee weapon, they
    /// walk to the nearest melee weapon a beaten guard dropped and pick it up, as the AI does. Only weapons the guards
    /// carried count, so they ignore anything else on the floor, such as a stone the player threw.
    /// </summary>
    public sealed class PrisonBreakWeaponFetch
    {
        private const float SearchRadiusSquared = 15f * 15f;
        private const float SearchIntervalSeconds = 1f;
        private const float PickUpTimeoutSeconds = 3f;

        private readonly HashSet<ItemObject> _guardWeapons = new HashSet<ItemObject>();
        private SpawnedItemEntity? _weapon;
        private bool _isPickingUp;
        private float _timer;

        public bool IsBusy => _weapon != null;

        public void RememberWeaponsOf(Agent guard)
        {
            for (EquipmentIndex slot = EquipmentIndex.WeaponItemBeginSlot; slot < EquipmentIndex.NumAllWeaponSlots; slot++)
            {
                ItemObject? item = guard.Equipment[slot].Item;
                if (item?.PrimaryWeapon?.IsMeleeWeapon == true)
                {
                    _guardWeapons.Add(item);
                }
            }
        }

        /// <summary>Moves the fetch on; true on the tick the prisoner is done and can take orders again.</summary>
        public bool Tick(Mission mission, Agent prisonerAgent, float dt)
        {
            _timer -= dt;
            if (_weapon == null)
            {
                StartIfNeeded(mission, prisonerAgent);
                return false;
            }

            if (_isPickingUp)
            {
                return (HasMeleeWeapon(prisonerAgent) || _weapon.IsRemoved || _timer <= 0f) && Finish(prisonerAgent);
            }

            if (_weapon.IsRemoved)
            {
                return Finish(prisonerAgent);
            }

            float distanceSquared = _weapon.GameEntity.GlobalPosition.DistanceSquared(prisonerAgent.Position);
            if (prisonerAgent.CanReachAndUseObject(_weapon, distanceSquared))
            {
                prisonerAgent.DisableScriptedMovement();
                prisonerAgent.UseGameObject(_weapon);
                _isPickingUp = true;
                _timer = PickUpTimeoutSeconds;
            }

            return false;
        }

        private void StartIfNeeded(Mission mission, Agent prisonerAgent)
        {
            if (_timer > 0f || HasMeleeWeapon(prisonerAgent))
            {
                return;
            }

            _timer = SearchIntervalSeconds;
            _weapon = mission.ActiveMissionObjects.OfType<SpawnedItemEntity>()
                .Where(item => IsDroppedGuardWeapon(item) &&
                               item.GameEntity.GlobalPosition.DistanceSquared(prisonerAgent.Position) < SearchRadiusSquared)
                .OrderBy(item => item.GameEntity.GlobalPosition.DistanceSquared(prisonerAgent.Position))
                .FirstOrDefault();
            if (_weapon == null)
            {
                return;
            }

            prisonerAgent.GetComponent<CampaignAgentComponent>().AgentNavigator.GetBehaviorGroup<DailyBehaviorGroup>()
                .GetBehavior<FollowAgentBehavior>().SetTargetAgent(null);
            prisonerAgent.SetCrouchMode(false);
            WorldPosition target = new WorldPosition(mission.Scene, _weapon.GameEntity.GlobalPosition);
            prisonerAgent.SetScriptedPosition(ref target, false);
        }

        private bool Finish(Agent prisonerAgent)
        {
            prisonerAgent.DisableScriptedMovement();
            _weapon = null;
            _isPickingUp = false;
            _timer = SearchIntervalSeconds;
            return true;
        }

        private bool IsDroppedGuardWeapon(SpawnedItemEntity item) =>
            !item.IsRemoved && !item.IsStuckMissile() && !item.IsBanner() &&
            item.WeaponCopy.Item != null && _guardWeapons.Contains(item.WeaponCopy.Item);

        private static bool HasMeleeWeapon(Agent agent)
        {
            for (EquipmentIndex slot = EquipmentIndex.WeaponItemBeginSlot; slot < EquipmentIndex.NumAllWeaponSlots; slot++)
            {
                if (agent.Equipment[slot].Item?.PrimaryWeapon?.IsMeleeWeapon == true)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
