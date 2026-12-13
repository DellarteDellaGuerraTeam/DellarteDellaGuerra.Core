using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Prisoner
{
    /// <summary>
    /// The prompt shown when the player looks at the prisoner: the prisoner's name and the key that talks to
    /// them, then, once freed, tells them to follow or wait. Since 1.3 a mission supplies this text itself.
    /// </summary>
    public sealed class PrisonBreakPrisonerFocusText
    {
        private const int UseHotKey = 13;

        private readonly PrisonBreakPrisonerEscort _prisonBreakPrisonerEscort;

        public PrisonBreakPrisonerFocusText(PrisonBreakPrisonerEscort prisonBreakPrisonerEscort)
        {
            _prisonBreakPrisonerEscort = prisonBreakPrisonerEscort;
        }

        public void Fill(Agent requesterAgent, IFocusable focusableObject, bool isInteractable, out FocusableObjectInformation focusableObjectInformation)
        {
            focusableObjectInformation = default;
            Agent? prisonerAgent = _prisonBreakPrisonerEscort.PrisonerAgent;

            if (!requesterAgent.IsMainAgent || prisonerAgent == null || focusableObject != prisonerAgent)
            {
                focusableObjectInformation.IsActive = false;
                return;
            }

            MBTextManager.SetTextVariable("USE_KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", UseHotKey)));
            TextObject action = GameTexts.FindText("str_key_action");
            action.SetTextVariable("KEY", GameTexts.FindText("str_ui_agent_interaction_use"));
            action.SetTextVariable("ACTION", GameTexts.FindText(_prisonBreakPrisonerEscort.IsFreed ? "str_ui_prison_break" : "str_ui_talk"));

            focusableObjectInformation.PrimaryInteractionText = prisonerAgent.Character.Name;
            focusableObjectInformation.SecondaryInteractionText = action;
            focusableObjectInformation.IsActive = true;
        }
    }
}
