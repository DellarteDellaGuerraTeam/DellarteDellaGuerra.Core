namespace DellarteDellaGuerra.Domain.PrisonBreak.Guards
{
    /// <summary>
    /// How many guards stand in the dungeon during a prison break, as the game decided it before the
    /// 1.3 stealth rework: two, plus the settlement's wall level, one fewer in a lawless settlement and
    /// one more in a well-kept one.
    /// </summary>
    public sealed class PrisonBreakGuardCount
    {
        private const int BaseGuards = 2;
        private const float LowSecurity = 40f;
        private const float HighSecurity = 70f;

        public int For(int wallLevel, float security)
        {
            int guards = BaseGuards + wallLevel;

            if (security < LowSecurity)
            {
                return guards - 1;
            }

            if (security > HighSecurity)
            {
                return guards + 1;
            }

            return guards;
        }
    }
}
