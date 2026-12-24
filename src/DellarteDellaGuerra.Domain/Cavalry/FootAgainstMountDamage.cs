namespace DellarteDellaGuerra.Domain.Cavalry
{
    /// <summary>
    /// A horse in among men on foot dies. Barding of 62-126 left bill and poleaxe swings at 2-9 damage
    /// against 260 hit points, so knights rode through 60 men-at-arms without loss (2026-12-24 set-piece
    /// tests). This multiplies the damage left after armour of every hit a man on foot lands on a horse,
    /// arrows included: 250 arrows a battle killed 2-3 horses, where the longbow was the knights' bane.
    /// A pike braced at the gallop reaches the magnitude cap and now leaves the horse at a few hit
    /// points; a horse walking onto a point, or kept moving, takes little.
    /// </summary>
    public sealed class FootAgainstMountDamage
    {
        public const float Multiplier = 3f;

        public float Apply(float damage, bool attackerOnFoot, bool victimIsMount) =>
            attackerOnFoot && victimIsMount ? damage * Multiplier : damage;
    }
}
