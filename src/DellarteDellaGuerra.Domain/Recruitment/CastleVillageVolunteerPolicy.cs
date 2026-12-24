namespace DellarteDellaGuerra.Domain.Recruitment
{
    /// <summary>
    /// How often a castle village offers the culture's elite troop. Vanilla gives every volunteer slot
    /// of a village bound to a castle the elite troop, and the elite troops are mounted, so with most
    /// villages bound to castles the recruit pool was mostly cavalry. Here only
    /// <see cref="EliteChance"/> of the new slots keep it, and the rest get the basic troop.
    /// </summary>
    public sealed class CastleVillageVolunteerPolicy
    {
        /// <summary>The share of new castle-village volunteer slots that offer the elite troop.</summary>
        public const float EliteChance = 0.15f;

        /// <param name="roll">A uniform random number in [0, 1).</param>
        public bool KeepsEliteTroop(float roll)
        {
            return roll < EliteChance;
        }
    }
}
