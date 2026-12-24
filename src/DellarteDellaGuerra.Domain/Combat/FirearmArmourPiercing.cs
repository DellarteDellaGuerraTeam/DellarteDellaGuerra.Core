namespace DellarteDellaGuerra.Domain.Combat
{
    /// <summary>
    /// A lead ball at battle range went through plate that turned arrows. In game the arquebus did about 64
    /// at 60-70 m, "worse than crossbows" (Discord, 2026-11-30); DADG's absorption already skips bullets, so
    /// the loss is vanilla's armour. Armour counts for half against a bullet.
    /// </summary>
    public sealed class FirearmArmourPiercing
    {
        public const float ArmourFactor = 0.5f;

        public float EffectiveArmour(float armour, BlowType blow) =>
            blow == BlowType.Firearm ? armour * ArmourFactor : armour;
    }
}
