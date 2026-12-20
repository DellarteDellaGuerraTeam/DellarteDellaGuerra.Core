using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Seen;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// "Ask who holds office here" in a town, castle or village: the officers of the place and its
/// shire and whose gift each vacant place is, told in the settlement rather than in the ledger,
/// and from there the petition for a vacant place, with its usual needs and refusals.
/// </summary>
public sealed class WhoHoldsOfficeCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly ShireMap _shireMap;
    private readonly CampaignLookup _campaignLookup;
    private readonly WhoHoldsFactsReader _whoHoldsFactsReader;
    private readonly WhoHoldsWords _whoHoldsWords;
    private readonly OfficeAffairs _officeAffairs;
    private readonly Notifier _notifier;

    public WhoHoldsOfficeCampaignBehavior(
        Muster muster,
        ShireMap shireMap,
        CampaignLookup campaignLookup,
        WhoHoldsFactsReader whoHoldsFactsReader,
        WhoHoldsWords whoHoldsWords,
        OfficeAffairs officeAffairs,
        Notifier notifier)
    {
        _muster = muster;
        _shireMap = shireMap;
        _campaignLookup = campaignLookup;
        _whoHoldsFactsReader = whoHoldsFactsReader;
        _whoHoldsWords = whoHoldsWords;
        _officeAffairs = officeAffairs;
        _notifier = notifier;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnSessionLaunched(CampaignGameStarter starter)
    {
        foreach (string menuId in new[] { "town", "castle", "village" })
        {
            starter.AddGameMenuOption(
                menuId, "affinities_who_holds_" + menuId, "{=!}" + _whoHoldsWords.MenuOption,
                CanAsk, args => Ask(Settlement.CurrentSettlement.StringId), false, 3);
        }
    }

    private bool CanAsk(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Conversation;

        return _muster.IsReady
               && Settlement.CurrentSettlement is not null
               && _shireMap.ShireOf(Settlement.CurrentSettlement.StringId) is not null;
    }

    private void Ask(string settlementId)
    {
        WhoHoldsFacts facts = _whoHoldsFactsReader.Read(settlementId, _campaignLookup.PlayerClanId);
        bool anyOpen = _whoHoldsWords.Choices(facts).Any(_whoHoldsWords.MayPetition);

        _notifier.Present(
            _whoHoldsWords.Title(facts), _whoHoldsWords.Text(facts),
            anyOpen ? _whoHoldsWords.PetitionButton : null, _whoHoldsWords.LeaveButton,
            anyOpen ? () => OfferPetitions(facts) : null);
    }

    private void OfferPetitions(WhoHoldsFacts facts)
    {
        List<WindowChoice> choices = _whoHoldsWords.Choices(facts)
            .Select(office => new WindowChoice(
                office.OfficeId, _whoHoldsWords.ChoiceLine(office), _whoHoldsWords.MayPetition(office),
                office.Refusal ?? "", _whoHoldsWords.ChoiceShortReason(office)))
            .ToList();

        // The petition itself weighs the player afresh, so a place closed since he asked is refused as on the Offices page.
        _notifier.Choose(
            _whoHoldsWords.ChoiceTitle, _whoHoldsWords.ChoiceText, choices,
            _whoHoldsWords.PetitionButton, _whoHoldsWords.LeaveButton,
            officeId => _notifier.Show(_officeAffairs.Petition(officeId)), matter: WindowMatters.Petition);
    }
}
