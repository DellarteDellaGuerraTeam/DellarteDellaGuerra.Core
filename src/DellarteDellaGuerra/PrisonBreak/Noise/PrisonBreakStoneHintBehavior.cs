using TaleWorlds.CampaignSystem;

namespace DellarteDellaGuerra.PrisonBreak.Noise
{
    /// <summary>
    /// Remembers in the save whether the throwing stones hint has been shown, so it appears once per campaign.
    /// </summary>
    public sealed class PrisonBreakStoneHintBehavior : CampaignBehaviorBase
    {
        private const string SaveKey = "dadg_prison_break_stone_hint_shown";

        private bool _isStoneHintShown;

        public bool IsStoneHintShown => _isStoneHintShown;

        public void MarkStoneHintShown()
        {
            _isStoneHintShown = true;
        }

        public override void RegisterEvents()
        {
        }

        public override void SyncData(IDataStore dataStore)
        {
            dataStore.SyncData(SaveKey, ref _isStoneHintShown);
        }
    }
}
