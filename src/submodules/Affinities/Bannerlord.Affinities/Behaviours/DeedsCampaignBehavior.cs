using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Service;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// Turns what the player does in the world into deeds: a battle fought beside a lord, bandits
/// beaten in a shire, a tournament won in a lord's town. A victory beside a lord may also bring
/// that lord's offer. Whether a fight won was a battle or a skirmish is for the domain to say: it
/// is told which houses stood on the other side.
/// </summary>
public sealed class DeedsCampaignBehavior : CampaignBehaviorBase
{
    private readonly CampaignLookup _campaignLookup;
    private readonly ShireMap _shireMap;
    private readonly Whereabouts _whereabouts;
    private readonly RecordDeedUseCase _recordDeedUseCase;
    private readonly RecordBattleDeedUseCase _recordBattleDeedUseCase;
    private readonly PatronOffers _patronOffers;
    private readonly Notifier _notifier;
    private readonly Names _names;

    public DeedsCampaignBehavior(
        CampaignLookup campaignLookup,
        ShireMap shireMap,
        Whereabouts whereabouts,
        RecordDeedUseCase recordDeedUseCase,
        RecordBattleDeedUseCase recordBattleDeedUseCase,
        PatronOffers patronOffers,
        Notifier notifier,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _shireMap = shireMap;
        _whereabouts = whereabouts;
        _recordDeedUseCase = recordDeedUseCase;
        _recordBattleDeedUseCase = recordBattleDeedUseCase;
        _patronOffers = patronOffers;
        _notifier = notifier;
        _names = names;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, OnPlayerBattleEnd);
        CampaignEvents.TournamentFinished.AddNonSerializedListener(this, OnTournamentFinished);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnPlayerBattleEnd(MapEvent mapEvent)
    {
        if (!mapEvent.HasWinner || _campaignLookup.PlayerHeroId is null)
        {
            return;
        }

        bool won = mapEvent.WinningSide == mapEvent.PlayerSide;
        List<string> lordClanIds = LordsBesideThePlayer(mapEvent);
        List<string> enemyClanIds = HousesAgainstThePlayer(mapEvent);

        foreach (string lordClanId in lordClanIds)
        {
            int favour = _recordBattleDeedUseCase.Execute(
                _campaignLookup.PlayerHeroId, lordClanId, won, enemyClanIds, _campaignLookup.Today);
            _notifier.Log(_names.Patron(lordClanId) + " saw you fight. Your favour with them is now " + favour + ".");
        }

        if (!won)
        {
            return;
        }

        KeepThePeace(mapEvent);

        // One offer at a time: the first lord with something to offer makes it.
        foreach (string lordClanId in lordClanIds)
        {
            if (_patronOffers.AfterVictoryWith(lordClanId))
            {
                break;
            }
        }
    }

    private List<string> LordsBesideThePlayer(MapEvent mapEvent) =>
        mapEvent.PartiesOnSide(mapEvent.PlayerSide)
            .Select(party => party.Party.LeaderHero?.Clan)
            .Where(clan => clan is not null && clan != Clan.PlayerClan && !clan.IsBanditFaction)
            .Select(clan => clan!.StringId)
            .Distinct()
            .ToList();

    private List<string> HousesAgainstThePlayer(MapEvent mapEvent) =>
        mapEvent.PartiesOnSide(EnemySideOf(mapEvent))
            .Select(party => party.Party.LeaderHero?.Clan)
            .Where(clan => clan is not null && !clan.IsBanditFaction)
            .Select(clan => clan!.StringId)
            .Distinct()
            .ToList();

    private BattleSideEnum EnemySideOf(MapEvent mapEvent) =>
        mapEvent.PlayerSide == BattleSideEnum.Attacker ? BattleSideEnum.Defender : BattleSideEnum.Attacker;

    private void KeepThePeace(MapEvent mapEvent)
    {
        if (mapEvent.GetMapEventSide(EnemySideOf(mapEvent)).MapFaction?.IsBanditFaction != true)
        {
            return;
        }

        Shire? shire = _whereabouts.ShireAt(mapEvent.Position.ToVec2());
        string? governorId = shire is null ? null : _shireMap.GovernorOf(shire);

        if (governorId is null || governorId == _campaignLookup.PlayerClanId)
        {
            return;
        }

        int favour = _recordDeedUseCase.Execute(
            _campaignLookup.PlayerHeroId!, governorId, DeedKind.PeaceKept, _campaignLookup.Today);
        _notifier.Log("You kept the peace of " + shire!.Name + ". Your favour with "
                      + _names.Patron(governorId) + " is now " + favour + ".");
    }

    private void OnTournamentFinished(
        CharacterObject winner, MBReadOnlyList<CharacterObject> participants, Town town, ItemObject prize)
    {
        string? lordClanId = town.OwnerClan?.StringId;

        if (winner != CharacterObject.PlayerCharacter || lordClanId is null || lordClanId == _campaignLookup.PlayerClanId)
        {
            return;
        }

        int favour = _recordDeedUseCase.Execute(
            _campaignLookup.PlayerHeroId!, lordClanId, DeedKind.TournamentWon, _campaignLookup.Today);
        _notifier.Log("Your victory in the lists at " + town.Name + " is noticed. Your favour with "
                      + _names.Patron(lordClanId) + " is now " + favour + ".");
    }
}
