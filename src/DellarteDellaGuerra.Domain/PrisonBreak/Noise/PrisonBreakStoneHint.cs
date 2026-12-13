namespace DellarteDellaGuerra.Domain.PrisonBreak.Noise
{
    /// <summary>
    /// Whether to tell the player, in a prison break, that the throwing stones can distract the guards: only when the
    /// player carries throwing stones (the prison break's pouch or their own), and only the first time in a campaign.
    /// </summary>
    public sealed class PrisonBreakStoneHint
    {
        public bool ShouldShow(bool hasStones, bool isAlreadyShown)
        {
            return hasStones && !isAlreadyShown;
        }
    }
}
