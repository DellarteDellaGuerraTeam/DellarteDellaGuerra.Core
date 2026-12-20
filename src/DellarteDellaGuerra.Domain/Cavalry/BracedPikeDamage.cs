namespace DellarteDellaGuerra.Domain.Cavalry
{
    /// <summary>
    /// A pike or spear braced on foot takes a charging horse on its point. Vanilla caps a blow's magnitude
    /// at 500, and a braced hit at the gallop already reaches it, so after armour the best hit does
    /// 160-180 to a lightly barded horse and about 100 to the heaviest barding, against 240 hit points:
    /// no horse fell to one. This multiplies the damage left after armour, past that cap. Doubled, the
    /// best hit kills a horse with armour up to about 65, while the heaviest barding (70-90) survives
    /// one. The hit already scales with the horse's speed, so a horse walking into a pike takes little.
    /// </summary>
    public sealed class BracedPikeDamage
    {
        public const float AgainstMountMultiplier = 2f;

        public float Apply(float damage, bool bracedOnFoot, bool victimIsMount) =>
            bracedOnFoot && victimIsMount ? damage * AgainstMountMultiplier : damage;
    }
}
