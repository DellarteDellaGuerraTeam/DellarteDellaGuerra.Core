using System.Collections.Generic;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Talk;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The round of the offices: each day terms run out and gifts change hands; each week the patrons
/// fill what stands empty from their own men. A term the player served to its end is a deed. The
/// player is told of the offices he gave that left his gift with their seats.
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
    private readonly OfficeTidings _officeTidings;
    private readonly GiftTidings _giftTidings;
    private readonly ILogger<OfficeRoundCampaignBehavior> _logger;
    private readonly RoundGossip _roundGossip;

    public OfficeRoundCampaignBehavior(
        CampaignLookup campaignLookup,
        Muster muster,
        ReviewOfficesUseCase reviewOfficesUseCase,
        FillVacanciesUseCase fillVacanciesUseCase,
        RecordDeedUseCase recordDeedUseCase,
        Notifier notifier,
        Names names,
        OfficeTidings officeTidings,
        GiftTidings giftTidings,
        ILogger<OfficeRoundCampaignBehavior> logger,
        RoundGossip roundGossip)
    {
        _campaignLookup = campaignLookup;
        _muster = muster;
        _reviewOfficesUseCase = reviewOfficesUseCase;
        _fillVacanciesUseCase = fillVacanciesUseCase;
        _recordDeedUseCase = recordDeedUseCase;
        _notifier = notifier;
        _names = names;
        _officeTidings = officeTidings;
        _giftTidings = giftTidings;
        _logger = logger;
        _roundGossip = roundGossip;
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

        IReadOnlyList<Vacancy> vacancies = _reviewOfficesUseCase.Execute(_campaignLookup.Today);

        foreach (Vacancy vacancy in vacancies)
        {
            if (vacancy.Office.HolderClanId == _campaignLookup.PlayerClanId)
            {
                TellThePlayer(vacancy);
            }
        }

        _giftTidings.Tell(vacancies);
        _roundGossip.OfVacancies(vacancies, _campaignLookup.Today);
    }

    private void OnWeeklyTick()
    {
        if (!_muster.IsReady)
        {
            return;
        }

        IReadOnlyList<Office> filled = _fillVacanciesUseCase.Execute(_campaignLookup.Today, _campaignLookup.PlayerClanId);
        _logger.LogInformation("Affinities week: {Filled} offices filled by their patrons.", filled.Count);
        _roundGossip.OfOfficesGiven(filled, _campaignLookup.Today);
    }

    private void TellThePlayer(Vacancy vacancy)
    {
        if (vacancy.Reason != VacancyReason.TermEnded)
        {
            _officeTidings.Tell(vacancy);
            return;
        }

        if (vacancy.Office.GrantedByPatronId is not null)
        {
            _recordDeedUseCase.Execute(
                _campaignLookup.PlayerHeroId!, vacancy.Office.GrantedByPatronId,
                DeedKind.OfficeServed, _campaignLookup.Today);
        }

        _notifier.Announce(
            "Your term as " + _names.Office(vacancy.Office) + " has ended. It was served well, and is remembered.");
    }
}
