namespace DellarteDellaGuerra.Domain.PrisonBreak.Missions
{
    public enum PrisonBreakResult
    {
        Success,
        PlayerUnconscious,
        PrisonerUnconscious
    }

    /// <summary>
    /// How a prison break ends: it fails if the player is down, whatever became of the prisoner, then if the prisoner
    /// is down, and succeeds otherwise.
    /// </summary>
    public sealed class PrisonBreakOutcome
    {
        public PrisonBreakResult For(bool isPlayerUp, bool isPrisonerUp)
        {
            if (!isPlayerUp)
            {
                return PrisonBreakResult.PlayerUnconscious;
            }

            if (!isPrisonerUp)
            {
                return PrisonBreakResult.PrisonerUnconscious;
            }

            return PrisonBreakResult.Success;
        }
    }
}
