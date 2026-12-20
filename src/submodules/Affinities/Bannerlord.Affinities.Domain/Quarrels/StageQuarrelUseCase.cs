using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Quarrels;

public enum StageRefusal
{
    /// <summary>The two may not quarrel: one house, a see, of two realms, at war, gone, or of one livery.</summary>
    MayNotQuarrel,

    /// <summary>The place given lies in no shire, or the two hold nothing in one shire together.</summary>
    NoShire,

    /// <summary>The player's house is a party but holds no manor or office there to quarrel over.</summary>
    NothingHeld,

    /// <summary>A quarrel already touches the player.</summary>
    PlayerDrawnInAlready
}

/// <summary>
/// Begins a quarrel between two houses named by hand, as the weekly round would begin it, for a
/// test. Its place is the settlement given, else a place in a shire where both hold something.
/// When the player's house is a party, the thing is his manor or office there. A second quarrel
/// touching the player is refused, as the round refuses it; the fortnight between two is not kept.
/// </summary>
public sealed class StageQuarrelUseCase
{
    private readonly IQuarrelRoll _quarrelRoll;
    private readonly ShireMap _shireMap;
    private readonly Affinity _affinity;
    private readonly QuarrelBar _quarrelBar;
    private readonly QuarrelNeighbours _quarrelNeighbours;
    private readonly BeginQuarrelUseCase _beginQuarrelUseCase;

    public StageQuarrelUseCase(
        IQuarrelRoll quarrelRoll,
        ShireMap shireMap,
        Affinity affinity,
        QuarrelBar quarrelBar,
        QuarrelNeighbours quarrelNeighbours,
        BeginQuarrelUseCase beginQuarrelUseCase)
    {
        _quarrelRoll = quarrelRoll;
        _shireMap = shireMap;
        _affinity = affinity;
        _quarrelBar = quarrelBar;
        _quarrelNeighbours = quarrelNeighbours;
        _beginQuarrelUseCase = beginQuarrelUseCase;
    }

    public (Quarrel? Quarrel, StageRefusal? Refusal) Execute(
        string firstHouseId, string secondHouseId, string? placeId, string? playerClanId, float day)
    {
        if (!_quarrelBar.MayQuarrel(firstHouseId, secondHouseId))
        {
            return (null, StageRefusal.MayNotQuarrel);
        }

        Shire? shire = placeId is null ? SharedShire(firstHouseId, secondHouseId) : _shireMap.ShireOf(placeId);

        if (shire is null)
        {
            return (null, StageRefusal.NoShire);
        }

        bool touchesThePlayer = playerClanId is not null
                                && new[] { firstHouseId, secondHouseId }.Any(id => id == playerClanId || _affinity.LordOf(id) == playerClanId);

        if (touchesThePlayer && _quarrelRoll.All().Any(quarrel => quarrel.TouchesThePlayer))
        {
            return (null, StageRefusal.PlayerDrawnInAlready);
        }

        string? holdingId = null;

        if (playerClanId is not null && (firstHouseId == playerClanId || secondHouseId == playerClanId))
        {
            Holding? held = HeldBy(playerClanId, shire, placeId);

            if (held is null)
            {
                return (null, StageRefusal.NothingHeld);
            }

            holdingId = held.Value.HoldingId;
            placeId = held.Value.PlaceId;
        }

        string place = placeId ?? _quarrelNeighbours.PlaceOf(shire, firstHouseId, secondHouseId) ?? shire.Id;
        var pair = new NeighbourPair(firstHouseId, secondHouseId, place, shire.Id, holdingId);

        return (_beginQuarrelUseCase.Begin(pair, playerClanId, day), null);
    }

    private Holding? HeldBy(string clanId, Shire shire, string? placeId) =>
        _quarrelNeighbours.HoldingsIn(shire)
            .Where(holding => holding.HouseId == clanId && (placeId is null || holding.PlaceId == placeId))
            .Select(holding => (Holding?)holding)
            .FirstOrDefault();

    private Shire? SharedShire(string firstHouseId, string secondHouseId) =>
        _shireMap.All().FirstOrDefault(shire =>
        {
            var houses = _quarrelNeighbours.HoldingsIn(shire).Select(holding => holding.HouseId).ToList();

            return houses.Contains(firstHouseId) && houses.Contains(secondHouseId);
        });
}
