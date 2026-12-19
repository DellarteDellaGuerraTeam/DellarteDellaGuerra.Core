using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;

namespace DellarteDellaGuerra.Hideouts
{
    /// <summary>
    /// Gives vanilla's hideout night an empty window, so it is never night at a hideout: night only existed
    /// for sneaking in, which DADG does not support, and it blocked the frontal assault.
    /// </summary>
    public sealed class DadgHideoutModel : HideoutModel
    {
        private readonly HideoutModel _hideoutModel;

        public DadgHideoutModel(HideoutModel hideoutModel)
        {
            _hideoutModel = hideoutModel;
        }

        public override CampaignTime HideoutHiddenDuration => _hideoutModel.HideoutHiddenDuration;

        public override int CanAttackHideoutStartTime => _hideoutModel.CanAttackHideoutEndTime;

        public override int CanAttackHideoutEndTime => _hideoutModel.CanAttackHideoutEndTime;

        public override float GetRogueryXpGainAsGhost() => _hideoutModel.GetRogueryXpGainAsGhost();

        public override float GetRogueryXpGainOnHideoutMissionEnd(bool isSucceeded) =>
            _hideoutModel.GetRogueryXpGainOnHideoutMissionEnd(isSucceeded);

        public override float GetSendTroopsSuccessChance(Hideout hideout) =>
            _hideoutModel.GetSendTroopsSuccessChance(hideout);
    }
}
