using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The round of the affinities: each week retainers leave lords who lost their name for good
/// lordship, houses that serve nobody look for a lord, and a few change livery for a lord with a
/// clearly better name. The player is told when a house leaves his own service or enters it.
/// </summary>
public sealed class AffinityRoundCampaignBehavior : CampaignBehaviorBase
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Muster _muster;
    private readonly IOverlords _overlords;
    private readonly ReviewAffinitiesUseCase _reviewAffinitiesUseCase;
    private readonly LordsRetainUseCase _lordsRetainUseCase;
    private readonly Notifier _notifier;
    private readonly Names _names;
    private readonly ILogger<AffinityRoundCampaignBehavior> _logger;

    public AffinityRoundCampaignBehavior(
        CampaignLookup campaignLookup,
        Muster muster,
        IOverlords overlords,
        ReviewAffinitiesUseCase reviewAffinitiesUseCase,
        LordsRetainUseCase lordsRetainUseCase,
        Notifier notifier,
        Names names,
        ILogger<AffinityRoundCampaignBehavior> logger)
    {
        _campaignLookup = campaignLookup;
        _muster = muster;
        _overlords = overlords;
        _reviewAffinitiesUseCase = reviewAffinitiesUseCase;
        _lordsRetainUseCase = lordsRetainUseCase;
        _notifier = notifier;
        _names = names;
        _logger = logger;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, OnWeeklyTick);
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

        string? playerClanId = _campaignLookup.PlayerClanId;
        IReadOnlyList<Indenture> ended = _reviewAffinitiesUseCase.Execute(playerClanId);
        RetainingRound round = _lordsRetainUseCase.Execute(_overlords.GetHouses(), playerClanId, _campaignLookup.Today);
        _logger.LogInformation(
            "Affinities week: {Ended} indentures ended, {Sealed} sealed, {Changed} of them by houses changing lords.",
            ended.Count, round.Sealed.Count, round.Left.Count);

        foreach (Indenture indenture in ended)
        {
            if (indenture.LordClanId == playerClanId)
            {
                _notifier.Announce(_names.Patron(indenture.RetainerClanId)
                                   + " leave your service: your name for good lordship has sunk too low.");
            }
        }

        foreach (Indenture indenture in round.Left.Where(left => left.LordClanId == playerClanId))
        {
            string newLordClanId = round.Sealed.First(sealedIndenture =>
                sealedIndenture.RetainerClanId == indenture.RetainerClanId).LordClanId;
            _notifier.Announce(_names.Patron(indenture.RetainerClanId) + " leave your service for the livery of "
                               + _names.Patron(newLordClanId) + ", whose name for good lordship stands higher.");
        }

        foreach (Indenture indenture in round.Sealed)
        {
            if (indenture.LordClanId == playerClanId)
            {
                _notifier.Announce(_names.Patron(indenture.RetainerClanId) + " take your fee and join your affinity.");
            }
        }
    }
}
