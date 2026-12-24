namespace DellarteDellaGuerra.Domain.SiegeOutfit
{
    /// <summary>
    /// Whether the player is still owed the tutorial that explains the siege outfit. It is owed once per campaign,
    /// until the game reports it completed, and only while the player keeps tutorial hints on.
    /// </summary>
    public sealed class SiegeOutfitTutorial
    {
        public const string Id = "DadgSiegeOutfit";

        public bool IsSeen { get; private set; }

        public bool IsOwed(bool tutorialHintsEnabled) => tutorialHintsEnabled && !IsSeen;

        public void Complete(string tutorialId)
        {
            if (tutorialId == Id)
            {
                IsSeen = true;
            }
        }

        /// <summary>
        /// Takes over what a save recorded.
        /// </summary>
        public void Restore(bool isSeen)
        {
            IsSeen = isSeen;
        }
    }
}
