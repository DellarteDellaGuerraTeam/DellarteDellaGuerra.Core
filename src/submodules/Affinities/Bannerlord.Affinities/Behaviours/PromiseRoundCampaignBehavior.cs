using System.Collections.Generic;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Patronage;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The daily round of the promises: a word given on a private war that is no longer fought, and
/// that nobody settled, is void. The player is told as he is after a white peace. So is a word
/// whose barony lies outside its lord's realm, and the player is told why.
/// </summary>
public sealed class PromiseRoundCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly VoidStrandedPromisesUseCase _voidStrandedPromisesUseCase;
    private readonly VoidForeignPromisesUseCase _voidForeignPromisesUseCase;
    private readonly PromiseTidings _promiseTidings;
    private readonly ILogger<PromiseRoundCampaignBehavior> _logger;

    public PromiseRoundCampaignBehavior(
        Muster muster,
        VoidStrandedPromisesUseCase voidStrandedPromisesUseCase,
        VoidForeignPromisesUseCase voidForeignPromisesUseCase,
        PromiseTidings promiseTidings,
        ILogger<PromiseRoundCampaignBehavior> logger)
    {
        _muster = muster;
        _voidStrandedPromisesUseCase = voidStrandedPromisesUseCase;
        _voidForeignPromisesUseCase = voidForeignPromisesUseCase;
        _promiseTidings = promiseTidings;
        _logger = logger;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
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

        IReadOnlyList<Promise> voided = _voidStrandedPromisesUseCase.Execute();

        if (voided.Count > 0)
        {
            _logger.LogInformation(
                "Affinities: {Voided} promises voided, their private war being over with nothing settled.", voided.Count);
            _promiseTidings.Tell(voided);
        }

        IReadOnlyList<Promise> abroad = _voidForeignPromisesUseCase.Execute();

        if (abroad.Count > 0)
        {
            _logger.LogInformation(
                "Affinities: {Voided} promises voided, their barony lying outside their lord's realm.", abroad.Count);
            _promiseTidings.TellOutOfRealm(abroad);
        }
    }
}
