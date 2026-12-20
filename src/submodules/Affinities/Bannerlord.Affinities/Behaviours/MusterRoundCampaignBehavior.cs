using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The muster's own round. Each day lords at private war call out their men and musters whose
/// time or cause is gone end. Each hour the player's summons is weighed: has he come to his lord,
/// or has his time run out. And whenever a party takes the field, a called house standing on its
/// lord's side is written down as having seen a battle. The parties of houses called or sent home
/// are asked to think again at once, so they turn to their lord, or away, without waiting.
/// </summary>
public sealed class MusterRoundCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly CampaignLookup _campaignLookup;
    private readonly IMusterRoll _musterRoll;
    private readonly CallFeudMustersUseCase _callFeudMustersUseCase;
    private readonly EndMusterUseCase _endMusterUseCase;
    private readonly AnswerSummonsUseCase _answerSummonsUseCase;
    private readonly NoteMusterBattleUseCase _noteMusterBattleUseCase;
    private readonly MusterTidings _musterTidings;
    private readonly MusterField _musterField;
    private readonly ILogger<MusterRoundCampaignBehavior> _logger;

    public MusterRoundCampaignBehavior(
        Muster muster,
        CampaignLookup campaignLookup,
        IMusterRoll musterRoll,
        CallFeudMustersUseCase callFeudMustersUseCase,
        EndMusterUseCase endMusterUseCase,
        AnswerSummonsUseCase answerSummonsUseCase,
        NoteMusterBattleUseCase noteMusterBattleUseCase,
        MusterTidings musterTidings,
        MusterField musterField,
        ILogger<MusterRoundCampaignBehavior> logger)
    {
        _muster = muster;
        _campaignLookup = campaignLookup;
        _musterRoll = musterRoll;
        _callFeudMustersUseCase = callFeudMustersUseCase;
        _endMusterUseCase = endMusterUseCase;
        _answerSummonsUseCase = answerSummonsUseCase;
        _noteMusterBattleUseCase = noteMusterBattleUseCase;
        _musterTidings = musterTidings;
        _musterField = musterField;
        _logger = logger;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
        CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, OnHourlyTick);
        CampaignEvents.OnPartyAddedToMapEventEvent.AddNonSerializedListener(this, OnPartyAddedToMapEvent);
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

        float today = _campaignLookup.Today;
        IReadOnlyList<MusterEnding> endings = _endMusterUseCase.EndDue(today);
        _musterTidings.TellEndings(endings, _campaignLookup.PlayerClanId);
        _musterField.Rouse(endings.SelectMany(ending => ending.Call.CalledClanIds));

        IReadOnlyList<MusterCall> called = _callFeudMustersUseCase.Execute(_campaignLookup.PlayerClanId, today);
        _musterTidings.TellCalled(called);
        _musterField.Rouse(called.SelectMany(musterCall => musterCall.CalledClanIds));

        if (endings.Count > 0 || called.Count > 0)
        {
            _logger.LogInformation(
                "Affinities musters: {Called} called ({CalledLords}), {Ended} ended ({EndedLords}), {Running} running.",
                called.Count, string.Join(", ", called.Select(musterCall => musterCall.LordClanId)),
                endings.Count, string.Join(", ", endings.Select(ending => ending.Call.LordClanId)), _musterRoll.All().Count);
        }
    }

    private void OnHourlyTick()
    {
        string? playerHeroId = _campaignLookup.PlayerHeroId;
        string? playerClanId = _campaignLookup.PlayerClanId;

        if (_musterRoll.IsEmpty || !_muster.IsReady || playerHeroId is null || playerClanId is null)
        {
            return;
        }

        _musterTidings.TellSummons(_answerSummonsUseCase.Execute(playerHeroId, playerClanId, _campaignLookup.Today));
    }

    private void OnPartyAddedToMapEvent(PartyBase party)
    {
        if (_musterRoll.IsEmpty || !_muster.IsReady || party.MapEvent is null)
        {
            return;
        }

        List<string> clanIdsOnSide = party.MapEvent.PartiesOnSide(party.Side)
            .Select(each => each.Party.LeaderHero?.Clan?.StringId)
            .Where(clanId => clanId is not null)
            .Select(clanId => clanId!)
            .Distinct()
            .ToList();
        _noteMusterBattleUseCase.Execute(clanIdsOnSide);
    }
}
