using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Registry;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// Lords make and lose their name in the world. A battle between lords counts (beating bandits
/// proves nothing to the men who follow a lord), so does a town or castle won or lost, and so
/// does the head of a house being led away a prisoner. Each week every name fades a step back
/// towards the middle. Such a battle won by a retained house at its lord's side is written down
/// too, for the day the lord thinks of dubbing an esquire. The houses of a battle are noted as
/// they take the field, because a beaten lord's party is gone before the battle is closed.
/// </summary>
public sealed class GoodLordshipCampaignBehavior : CampaignBehaviorBase
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Muster _muster;
    private readonly IOverlords _overlords;
    private readonly GoodLordship _goodLordship;
    private readonly FadeGoodLordshipUseCase _fadeGoodLordshipUseCase;
    private readonly RecordSharedVictoriesUseCase _recordSharedVictoriesUseCase;
    private readonly BattleRoll _battleRoll;
    private readonly ILogger<GoodLordshipCampaignBehavior> _logger;

    public GoodLordshipCampaignBehavior(
        CampaignLookup campaignLookup,
        Muster muster,
        IOverlords overlords,
        GoodLordship goodLordship,
        FadeGoodLordshipUseCase fadeGoodLordshipUseCase,
        RecordSharedVictoriesUseCase recordSharedVictoriesUseCase,
        BattleRoll battleRoll,
        ILogger<GoodLordshipCampaignBehavior> logger)
    {
        _campaignLookup = campaignLookup;
        _muster = muster;
        _overlords = overlords;
        _goodLordship = goodLordship;
        _fadeGoodLordshipUseCase = fadeGoodLordshipUseCase;
        _recordSharedVictoriesUseCase = recordSharedVictoriesUseCase;
        _battleRoll = battleRoll;
        _logger = logger;
    }

    public override void RegisterEvents()
    {
        // The battles of the campaign that was left are not this one's.
        _battleRoll.Clear();
        CampaignEvents.OnPartyAddedToMapEventEvent.AddNonSerializedListener(this, OnPartyAddedToMapEvent);
        CampaignEvents.MapEventEnded.AddNonSerializedListener(this, OnMapEventEnded);
        CampaignEvents.HeroPrisonerTaken.AddNonSerializedListener(this, OnHeroPrisonerTaken);
        CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, OnSettlementOwnerChanged);
        CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, OnWeeklyTick);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnPartyAddedToMapEvent(PartyBase party)
    {
        Clan? clan = party.LeaderHero?.Clan;

        if (clan is null || clan.IsBanditFaction || party.MapEvent is null)
        {
            return;
        }

        _battleRoll.Note(party.MapEvent, party.Side == BattleSideEnum.Attacker, clan.StringId);
    }

    private void OnMapEventEnded(MapEvent mapEvent)
    {
        List<string> attackers = LordHouses(mapEvent, BattleSideEnum.Attacker);
        List<string> defenders = LordHouses(mapEvent, BattleSideEnum.Defender);
        _battleRoll.Close(mapEvent);

        if (!mapEvent.HasWinner)
        {
            return;
        }

        bool attackersWon = mapEvent.WinningSide == BattleSideEnum.Attacker;
        List<string> winners = attackersWon ? attackers : defenders;
        List<string> losers = attackersWon ? defenders : attackers;

        if (_muster.IsReady)
        {
            int recorded = _recordSharedVictoriesUseCase.Execute(winners, losers, _campaignLookup.Today);

            if (recorded > 0)
            {
                _logger.LogInformation(
                    "Affinities: {Recorded} retained houses won a battle at their lord's side ({Winners} beat {Losers}).",
                    recorded, string.Join(", ", winners), string.Join(", ", losers));
            }
        }

        if (winners.Count == 0 || losers.Count == 0)
        {
            return;
        }

        foreach (string clanId in winners)
        {
            _goodLordship.Judge(clanId, LordshipEvent.BattleWon);
        }

        foreach (string clanId in losers)
        {
            _goodLordship.Judge(clanId, LordshipEvent.BattleLost);
        }
    }

    private void OnHeroPrisonerTaken(PartyBase capturer, Hero prisoner)
    {
        // Only the head of a house carries its name; a captured cousin costs it nothing.
        if (_muster.IsReady && prisoner.Clan is not null && prisoner.Clan.Leader == prisoner && !prisoner.Clan.IsBanditFaction)
        {
            _goodLordship.Judge(prisoner.Clan.StringId, LordshipEvent.Captured);
        }
    }

    private void OnSettlementOwnerChanged(
        Settlement settlement,
        bool openToClaim,
        Hero newOwner,
        Hero oldOwner,
        Hero capturerHero,
        ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
    {
        Clan? winner = newOwner?.Clan;
        Clan? loser = oldOwner?.Clan;

        if (!_muster.IsReady || !settlement.IsFortification || winner == loser)
        {
            return;
        }

        if (winner is not null && !winner.IsBanditFaction)
        {
            _goodLordship.Judge(winner.StringId, LordshipEvent.SeatWon);
        }

        if (loser is not null && !loser.IsBanditFaction)
        {
            _goodLordship.Judge(loser.StringId, LordshipEvent.SeatLost);
        }

        _logger.LogInformation(
            "Affinities: {Seat} passes from {Loser} to {Winner}; a seat won or lost moves a name for good lordship.",
            settlement.StringId, loser?.StringId ?? "nobody", winner?.StringId ?? "nobody");
    }

    private void OnWeeklyTick()
    {
        if (!_muster.IsReady)
        {
            return;
        }

        // The host leaves a house out of its list while it is a mercenary or of no realm. The
        // player's house can be a lord all the same, so its name fades like any other.
        string? playerClanId = _campaignLookup.PlayerClanId;
        IReadOnlyList<string> houses = playerClanId is null
            ? _overlords.GetHouses()
            : _overlords.GetHouses().Append(playerClanId).Distinct().ToList();
        int faded = _fadeGoodLordshipUseCase.Execute(houses);
        List<int> scores = houses.Select(_goodLordship.ScoreOf).ToList();
        _logger.LogInformation(
            "Affinities week: {Faded} names for good lordship faded a step; they run from {Lowest} to {Highest}.",
            faded, scores.Count == 0 ? 0 : scores.Min(), scores.Count == 0 ? 0 : scores.Max());
    }

    /// <summary>The houses still in the field on that side, and those noted there when they joined.</summary>
    private List<string> LordHouses(MapEvent mapEvent, BattleSideEnum side) =>
        mapEvent.PartiesOnSide(side)
            .Select(party => party.Party.LeaderHero?.Clan)
            .Where(clan => clan is not null && !clan.IsBanditFaction)
            .Select(clan => clan!.StringId)
            .Concat(_battleRoll.HousesOn(mapEvent, side == BattleSideEnum.Attacker))
            .Distinct()
            .ToList();
}
