using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace DellarteDellaGuerra.PrisonBreak.Noise
{
    /// <summary>
    /// Hands the player a pouch of throwing stones for the prison break, to lure guards away, if a weapon slot is
    /// free. The pouch is only for this mission: the hero's own equipment is left as it is.
    /// </summary>
    public sealed class PrisonBreakStonePouch
    {
        /// <returns>Whether the player carries throwing stones afterwards: the pouch, or their own.</returns>
        public bool GiveTo(Agent playerAgent)
        {
            // The first item thrown as a stone, in load order, rather than a fixed item id.
            ItemObject? stone = MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
                .FirstOrDefault(item => item.WeaponComponent?.PrimaryWeapon?.WeaponClass == WeaponClass.Stone);
            if (stone == null)
            {
                return false;
            }

            for (EquipmentIndex slot = EquipmentIndex.WeaponItemBeginSlot; slot < EquipmentIndex.ExtraWeaponSlot; slot++)
            {
                if (playerAgent.Equipment[slot].IsEmpty)
                {
                    MissionWeapon pouch = new MissionWeapon(stone, null, null);
                    playerAgent.EquipWeaponWithNewEntity(slot, ref pouch);
                    return true;
                }
            }

            // No free slot for the pouch, but the player may carry stones of their own.
            return CarriesStones(playerAgent);
        }

        private static bool CarriesStones(Agent agent)
        {
            for (EquipmentIndex slot = EquipmentIndex.WeaponItemBeginSlot; slot < EquipmentIndex.ExtraWeaponSlot; slot++)
            {
                if (agent.Equipment[slot].Item?.PrimaryWeapon?.WeaponClass == WeaponClass.Stone)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
