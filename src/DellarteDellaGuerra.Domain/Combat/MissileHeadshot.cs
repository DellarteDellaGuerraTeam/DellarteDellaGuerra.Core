namespace DellarteDellaGuerra.Domain.Combat
{
    /// <summary>
    /// Vanilla doubles an arrow or bolt in the head or neck, a reward for hitting a bare head. Against a
    /// plate helmet it undid the plate's absorption: 27 of 30 men-at-arms fell to headshots of 25-41,
    /// against 8 on body plate, and killed 3 of 100 bowmen (2026-12-24 set-piece test). A plate helmet
    /// takes the doubling away; any other head keeps it.
    /// </summary>
    public sealed class MissileHeadshot
    {
        public const float PlateFactor = 0.5f;

        public float Apply(float damage, CombatWeaponClass weaponClass, bool headOrNeck, ArmourMaterial material) =>
            headOrNeck && material == ArmourMaterial.Plate &&
            (weaponClass == CombatWeaponClass.Arrow || weaponClass == CombatWeaponClass.Bolt)
                ? damage * PlateFactor
                : damage;
    }
}
