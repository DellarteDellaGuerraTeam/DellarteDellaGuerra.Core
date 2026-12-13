namespace DellarteDellaGuerra.Domain.PrisonBreak.Guards
{
    public enum ReinforcementTier
    {
        None,
        Regular,
        Veteran
    }

    /// <summary>
    /// Who comes down to the dungeon once the player has put every guard down: nobody in a settlement with very low
    /// security, a veteran soldier in one with high security, and an ordinary prison guard otherwise.
    /// </summary>
    public sealed class PrisonBreakReinforcement
    {
        private const float VeryLowSecurity = 20f;
        private const float HighSecurity = 70f;

        public ReinforcementTier For(float security)
        {
            if (security < VeryLowSecurity)
            {
                return ReinforcementTier.None;
            }

            if (security > HighSecurity)
            {
                return ReinforcementTier.Veteran;
            }

            return ReinforcementTier.Regular;
        }
    }
}
