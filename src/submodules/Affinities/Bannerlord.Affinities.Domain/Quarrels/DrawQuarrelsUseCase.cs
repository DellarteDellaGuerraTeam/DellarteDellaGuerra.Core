using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// The weekly round of quarrels. First the player may be drawn in, by chance, when no quarrel
/// touches him and the last that did began long enough ago: a house of his livery falls out with
/// a neighbour of another livery, or a neighbour disputes his own manor or office. Then each realm,
/// by chance, may have one new quarrel among the other houses, while it and the shire have room.
/// A shire holds only so many quarrels at once, and a manor or office is the thing of one only.
/// </summary>
public sealed class DrawQuarrelsUseCase
{
    private readonly IQuarrelRoll _quarrelRoll;
    private readonly IQuarrelDraw _quarrelDraw;
    private readonly ShireMap _shireMap;
    private readonly IRealms _realms;
    private readonly Affinity _affinity;
    private readonly QuarrelNeighbours _quarrelNeighbours;
    private readonly BeginQuarrelUseCase _beginQuarrelUseCase;
    private readonly QuarrelRules _quarrelRules;

    public DrawQuarrelsUseCase(
        IQuarrelRoll quarrelRoll,
        IQuarrelDraw quarrelDraw,
        ShireMap shireMap,
        IRealms realms,
        Affinity affinity,
        QuarrelNeighbours quarrelNeighbours,
        BeginQuarrelUseCase beginQuarrelUseCase,
        QuarrelRules quarrelRules)
    {
        _quarrelRoll = quarrelRoll;
        _quarrelDraw = quarrelDraw;
        _shireMap = shireMap;
        _realms = realms;
        _affinity = affinity;
        _quarrelNeighbours = quarrelNeighbours;
        _beginQuarrelUseCase = beginQuarrelUseCase;
        _quarrelRules = quarrelRules;
    }

    public IReadOnlyList<Quarrel> Execute(string? playerClanId, float day)
    {
        var begun = new List<Quarrel>();

        if (playerClanId is not null && MayDrawInThePlayer(day) && Chance(_quarrelRules.ChanceForThePlayerAWeek))
        {
            IReadOnlyList<NeighbourPair> pairs = PlayersPairs(playerClanId);

            if (pairs.Count > 0)
            {
                begun.Add(_beginQuarrelUseCase.Begin(pairs[_quarrelDraw.Below(pairs.Count)], playerClanId, day));
            }
        }

        foreach (IGrouping<string, NeighbourPair> realm in OthersPairs(playerClanId))
        {
            if (OpenInRealm(realm.Key) < _quarrelRules.MostOpenInARealm && Chance(_quarrelRules.ChanceARealmAWeek))
            {
                List<NeighbourPair> pairs = realm.Where(pair => HasRoom(pair.ShireId)).ToList();

                if (pairs.Count > 0)
                {
                    begun.Add(_beginQuarrelUseCase.Begin(pairs[_quarrelDraw.Below(pairs.Count)], playerClanId, day));
                }
            }
        }

        return begun;
    }

    /// <summary>Whether a new quarrel may touch the player now: none touches him, and the last began long enough ago.</summary>
    public bool MayDrawInThePlayer(float day)
    {
        float? last = _quarrelRoll.LastTouchingThePlayer();

        return _quarrelRoll.All().All(quarrel => !quarrel.TouchesThePlayer)
               && (last is null || day - last.Value >= _quarrelRules.PlayerQuarrelEveryDays);
    }

    /// <summary>The quarrels that could touch the player: his men's with their neighbours, and his neighbours' over his holdings.</summary>
    public IReadOnlyList<NeighbourPair> PlayersPairs(string playerClanId)
    {
        var pairs = new List<NeighbourPair>();
        IReadOnlyList<string> retainers = _affinity.RetainersOf(playerClanId);

        foreach (Shire shire in _shireMap.All().Where(shire => HasRoom(shire.Id)))
        {
            IReadOnlyList<Holding> holdings = _quarrelNeighbours.HoldingsIn(shire);

            foreach (string retainerId in retainers.Where(retainerId => holdings.Any(holding => holding.HouseId == retainerId)))
            {
                pairs.AddRange(_quarrelNeighbours.NeighboursOf(retainerId, shire)
                    .Select(other => new NeighbourPair(retainerId, other, _quarrelNeighbours.PlaceOf(shire, retainerId, other)!, shire.Id)));
            }

            foreach (Holding holding in holdings.Where(holding => holding.HouseId == playerClanId && !IsContested(holding.HoldingId)))
            {
                pairs.AddRange(_quarrelNeighbours.NeighboursOf(playerClanId, shire)
                    .Select(other => new NeighbourPair(playerClanId, other, holding.PlaceId, shire.Id, holding.HoldingId)));
            }
        }

        return pairs;
    }

    // The pairs of every shire with room that do not touch the player, by the realm of the first house.
    private IEnumerable<IGrouping<string, NeighbourPair>> OthersPairs(string? playerClanId) =>
        _shireMap.All()
            .Where(shire => HasRoom(shire.Id))
            .SelectMany(shire => _quarrelNeighbours.PairsIn(shire))
            .Where(pair => !IsThePlayers(pair.FirstHouseId, playerClanId) && !IsThePlayers(pair.SecondHouseId, playerClanId))
            .GroupBy(pair => _realms.RealmOf(pair.FirstHouseId) ?? "")
            .OrderBy(realm => realm.Key, StringComparer.Ordinal);

    private bool IsThePlayers(string clanId, string? playerClanId) =>
        playerClanId is not null && (clanId == playerClanId || _affinity.LordOf(clanId) == playerClanId);

    private bool HasRoom(string shireId) =>
        _quarrelRoll.All().Count(quarrel => quarrel.ShireId == shireId) < _quarrelRules.MostOpenInAShire;

    private int OpenInRealm(string realmId) =>
        _quarrelRoll.All().Count(quarrel => _realms.RealmOf(quarrel.FirstHouseId) == realmId);

    private bool IsContested(string holdingId) => _quarrelRoll.All().Any(quarrel => quarrel.HoldingId == holdingId);

    private bool Chance(int hundredths) => _quarrelDraw.Below(100) < hundredths;
}
