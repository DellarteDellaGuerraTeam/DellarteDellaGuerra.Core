using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The quarrels' own round. Each week neighbours may fall out, the player drawn in now and then;
/// each day quarrels are settled, dropped or run out, and the player is told how those he had a
/// part in ended. Messengers about the new ones wait for the moment he can hear them.
/// </summary>
public sealed class QuarrelRoundCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly CampaignLookup _campaignLookup;
    private readonly IQuarrelRoll _quarrelRoll;
    private readonly DrawQuarrelsUseCase _drawQuarrelsUseCase;
    private readonly QuarrelRoundUseCase _quarrelRoundUseCase;
    private readonly QuarrelTidings _quarrelTidings;
    private readonly ILogger<QuarrelRoundCampaignBehavior> _logger;

    public QuarrelRoundCampaignBehavior(
        Muster muster,
        CampaignLookup campaignLookup,
        IQuarrelRoll quarrelRoll,
        DrawQuarrelsUseCase drawQuarrelsUseCase,
        QuarrelRoundUseCase quarrelRoundUseCase,
        QuarrelTidings quarrelTidings,
        ILogger<QuarrelRoundCampaignBehavior> logger)
    {
        _muster = muster;
        _campaignLookup = campaignLookup;
        _quarrelRoll = quarrelRoll;
        _drawQuarrelsUseCase = drawQuarrelsUseCase;
        _quarrelRoundUseCase = quarrelRoundUseCase;
        _quarrelTidings = quarrelTidings;
        _logger = logger;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, OnWeeklyTick);
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnWeeklyTick()
    {
        if (!_muster.IsReady)
        {
            return;
        }

        IReadOnlyList<Quarrel> begun = _drawQuarrelsUseCase.Execute(_campaignLookup.PlayerClanId, _campaignLookup.Today);

        if (begun.Count > 0)
        {
            _logger.LogInformation(
                "Affinities quarrels: {Begun} begun ({Pairs}), {Open} open.", begun.Count,
                string.Join(", ", begun.Select(quarrel => quarrel.FirstHouseId + "/" + quarrel.SecondHouseId + " " + quarrel.Part)),
                _quarrelRoll.All().Count);
        }
    }

    private void OnDailyTick()
    {
        string? playerClanId = _campaignLookup.PlayerClanId;

        if (!_muster.IsReady || playerClanId is null)
        {
            return;
        }

        IReadOnlyList<QuarrelOutcome> outcomes = _quarrelRoundUseCase.Execute(playerClanId, _campaignLookup.Today);
        _quarrelTidings.TellRound(outcomes, playerClanId);

        if (outcomes.Count > 0)
        {
            _logger.LogInformation(
                "Affinities quarrels: {Ended} ended ({Ends}), {Open} open.", outcomes.Count,
                string.Join(", ", outcomes.Select(outcome => outcome.End?.Quarrel.Id + " " + outcome.End?.Kind + " won by " + (outcome.End?.WinnerId ?? "nobody"))),
                _quarrelRoll.All().Count);
        }
    }
}
