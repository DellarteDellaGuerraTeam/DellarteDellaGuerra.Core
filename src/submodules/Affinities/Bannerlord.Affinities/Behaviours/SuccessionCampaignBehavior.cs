using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Inheritance;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// When the player's hero dies and an heir takes up the house, the heir comes into the estate as
/// the rules of inheritance allow, and is told what he must do to have his father's lands.
/// </summary>
public sealed class SuccessionCampaignBehavior : CampaignBehaviorBase
{
    private readonly CampaignLookup _campaignLookup;
    private readonly SuccessionUseCase _successionUseCase;
    private readonly SoldierCompany _soldierCompany;
    private readonly Notifier _notifier;

    public SuccessionCampaignBehavior(
        CampaignLookup campaignLookup,
        SuccessionUseCase successionUseCase,
        SoldierCompany soldierCompany,
        Notifier notifier)
    {
        _campaignLookup = campaignLookup;
        _successionUseCase = successionUseCase;
        _soldierCompany = soldierCompany;
        _notifier = notifier;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnPlayerCharacterChangedEvent.AddNonSerializedListener(this, OnPlayerCharacterChanged);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnPlayerCharacterChanged(Hero deceased, Hero heir, MobileParty newMainParty, bool isMainPartyChanged)
    {
        if (deceased is null || heir is null || heir.Clan is null)
        {
            return;
        }

        SuccessionOutcome outcome = _successionUseCase.Execute(
            deceased.StringId, heir.Clan.StringId, heir.StringId, heir.Age, _campaignLookup.Today);
        _soldierCompany.Leave();

        _notifier.Announce("You succeed as " + outcome.HeirRank.ToString().ToLowerInvariant() + ".");

        if (outcome.InLivery > 0)
        {
            _notifier.Announce(outcome.InLivery + " of your manors await livery: pay the relief, or serve their lord as a soldier.");
        }

        if (outcome.InWardship > 0)
        {
            _notifier.Announce(outcome.InWardship + " of your manors are held in wardship until you come of age.");
        }

        if (outcome.OfficesLost > 0)
        {
            _notifier.Announce("The offices your predecessor held have fallen vacant.");
        }
    }
}
