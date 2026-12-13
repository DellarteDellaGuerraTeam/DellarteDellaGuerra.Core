using DellarteDellaGuerra.Domain.PrisonBreak.Noise;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Noise
{
    /// <summary>
    /// Hands the player the stone pouch (<see cref="PrisonBreakStonePouch"/>) and, the first time in a campaign they
    /// carry stones (<see cref="PrisonBreakStoneHint"/>), tells them in the centre of the screen, as vanilla shows a
    /// victory or the prison break's objectives, that stones distract the guards.
    /// </summary>
    public sealed class PrisonBreakStoneHintNotice
    {
        private const string StoneHintText = "{=Xq4mV8cT}Hint: use the throwing stones to distract the guards";

        private readonly PrisonBreakStonePouch _prisonBreakStonePouch;
        private readonly PrisonBreakStoneHint _prisonBreakStoneHint;

        public PrisonBreakStoneHintNotice(PrisonBreakStonePouch prisonBreakStonePouch, PrisonBreakStoneHint prisonBreakStoneHint)
        {
            _prisonBreakStonePouch = prisonBreakStonePouch;
            _prisonBreakStoneHint = prisonBreakStoneHint;
        }

        public void HandOutStones(Agent playerAgent)
        {
            bool hasStones = _prisonBreakStonePouch.GiveTo(playerAgent);
            PrisonBreakStoneHintBehavior? prisonBreakStoneHintBehavior =
                Campaign.Current.GetCampaignBehavior<PrisonBreakStoneHintBehavior>();

            if (prisonBreakStoneHintBehavior == null ||
                !_prisonBreakStoneHint.ShouldShow(hasStones, prisonBreakStoneHintBehavior.IsStoneHintShown))
            {
                return;
            }

            prisonBreakStoneHintBehavior.MarkStoneHintShown();
            MBInformationManager.AddQuickInformation(new TextObject(StoneHintText));
        }
    }
}
