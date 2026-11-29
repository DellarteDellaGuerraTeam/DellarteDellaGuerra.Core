using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Service;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The round of the offices: each day terms run out and gifts change hands; each week the patrons
/// fill what stands empty from their own men. A term the player served to its end is a deed.
/// </summary>
public sealed class OfficeRoundCampaignBehavior : CampaignBehaviorBase
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Muster _muster;
    private readonly ReviewOfficesUseCase _reviewOfficesUseCase;
    private readonly FillVacanciesUseCase _fillVacanciesUseCase;
    private readonly RecordDeedUseCase _recordDeedUseCase;
    private readonly Notifier _notifier;
    private readonly Names _names;
    private readonly ILogger<OfficeRoundCampaignBehavior> _logger;

    public OfficeRoundCampaignBehavior(
        CampaignLookup campaignLookup,
        Muster muster,
        ReviewOfficesUseCase reviewOfficesUseCase,
        FillVacanciesUseCase fillVacanciesUseCase,
        RecordDeedUseCase recordDeedUseCase,
        Notifier notifier,
        Names names,
        ILogger<OfficeRoundCampaignBehavior> logger)
    {
        _campaignLookup = campaignLookup;
        _muster = muster;
        _reviewOfficesUseCase = reviewOfficesUseCase;
        _fillVacanciesUseCase = fillVacanciesUseCase;
        _recordDeedUseCase = recordDeedUseCase;
        _notifier = notifier;
        _names = names;
        _logger = logger;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
        CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, OnWeeklyTick);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnDailyTick()
    {
        if (!_muster.IsReady)
        {
            return;
        }

        foreach (Vacancy vacancy in _reviewOfficesUseCase.Execute(_campaignLookup.Today))
        {
            if (vacancy.Office.HolderClanId == _campaignLookup.PlayerClanId)
            {
                TellThePlayer(vacancy);
            }
        }
    }

    private void OnWeeklyTick()
    {
        if (!_muster.IsReady)
        {
            return;
        }

        int filled = _fillVacanciesUseCase.Execute(_campaignLookup.Today, _campaignLookup.PlayerClanId).Count;
        _logger.LogInformation("Affinities week: {Filled} offices filled by their patrons.", filled);
    }

    private void TellThePlayer(Vacancy vacancy)
    {
        string office = _names.Office(vacancy.Office);

        if (vacancy.Reason != VacancyReason.TermEnded)
        {
            _notifier.Announce(vacancy.Reason == VacancyReason.NewPatron
                ? "You are no longer " + office + ": the office is in another's gift now."
                : "You are no longer " + office + ": you are at war with its patron.");
            return;
        }

        if (vacancy.Office.GrantedByPatronId is not null)
        {
            _recordDeedUseCase.Execute(
                _campaignLookup.PlayerHeroId!, vacancy.Office.GrantedByPatronId,
                DeedKind.OfficeServed, _campaignLookup.Today);
        }

        _notifier.Announce("Your term as " + office + " has ended. It was served well, and is remembered.");
    }
}
