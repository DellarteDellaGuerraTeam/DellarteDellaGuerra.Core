using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.GraphicsQuality;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.MainMenu
{
    /// <summary>
    /// Runs the graphics quality check when the player clicks a main-menu button that enters a campaign: the DADG
    /// start button, "Continue Campaign" and "Saved Games". The button's own action runs after the check.
    /// </summary>
    public class CampaignButtonsQualityGuard
    {
        private static readonly string[] GuardedOptionIds = { "DADGNewGame", "ContinueCampaign", "CampaignResumeGame" };

        private readonly WarnLowGraphicsQuality _warnLowGraphicsQuality;
        private readonly HashSet<InitialStateOption> _guardedOptions = new();

        public CampaignButtonsQualityGuard(WarnLowGraphicsQuality warnLowGraphicsQuality)
        {
            _warnLowGraphicsQuality = warnLowGraphicsQuality;
        }

        public void GuardCampaignButtons(Module module)
        {
            List<InitialStateOption> options = module.GetInitialStateOptions().ToList();

            // The main menu is set up again after every campaign; a button already guarded keeps its guard.
            if (!options.Any(NeedsGuard))
            {
                return;
            }

            module.ClearStateOptions();
            foreach (InitialStateOption option in options)
            {
                module.AddInitialStateOption(NeedsGuard(option) ? Guard(option) : option);
            }
        }

        private bool NeedsGuard(InitialStateOption option) =>
            GuardedOptionIds.Contains(option.Id) && !_guardedOptions.Contains(option);

        private InitialStateOption Guard(InitialStateOption option)
        {
            InitialStateOption guarded = new InitialStateOption(option.Id, option.Name, option.OrderIndex,
                () => _warnLowGraphicsQuality.StartAfterQualityCheck(option.DoAction),
                option.IsDisabledAndReason, option.EnabledHint, option.IsHidden);
            _guardedOptions.Add(guarded);
            return guarded;
        }
    }
}
