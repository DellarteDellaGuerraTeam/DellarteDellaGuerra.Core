namespace DellarteDellaGuerra.Domain.PrisonBreak.Missions
{
    /// <summary>Where the prisoner and the guards stand when the dungeon's way out is checked.</summary>
    public readonly struct PrisonBreakSituation
    {
        public PrisonBreakSituation(bool isPrisonerDown, bool isPrisonerFreed, bool isPrisonerNear, bool isAnyGuardLeft,
            bool isAnyGuardAlarmed)
        {
            IsPrisonerDown = isPrisonerDown;
            IsPrisonerFreed = isPrisonerFreed;
            IsPrisonerNear = isPrisonerNear;
            IsAnyGuardLeft = isAnyGuardLeft;
            IsAnyGuardAlarmed = isAnyGuardAlarmed;
        }

        public bool IsPrisonerDown { get; }

        public bool IsPrisonerFreed { get; }

        /// <summary>Within a few metres of the player.</summary>
        public bool IsPrisonerNear { get; }

        public bool IsAnyGuardLeft { get; }

        public bool IsAnyGuardAlarmed { get; }
    }

    /// <summary>
    /// Whether the dungeon's way out is open, as in 1.5: once the freed prisoner is close by or every guard is down,
    /// and never while a guard is alarmed. Once the prisoner is down, only the alarm counts, so the player can still
    /// leave.
    /// </summary>
    public sealed class PrisonBreakExit
    {
        public bool IsOpen(PrisonBreakSituation situation)
        {
            if (situation.IsAnyGuardAlarmed)
            {
                return false;
            }

            if (situation.IsPrisonerDown)
            {
                return true;
            }

            return situation.IsPrisonerFreed && (situation.IsPrisonerNear || !situation.IsAnyGuardLeft);
        }
    }
}
