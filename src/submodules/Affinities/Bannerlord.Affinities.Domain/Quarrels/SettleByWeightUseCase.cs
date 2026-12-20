using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// A quarrel nobody else settles is settled by the weight of the lords whose liveries the two
/// houses wear, each going to law with its own lord, or alone when it wears none.
/// </summary>
public sealed class SettleByWeightUseCase
{
    private readonly Affinity _affinity;
    private readonly QuarrelWeight _quarrelWeight;
    private readonly QuarrelEnding _quarrelEnding;

    public SettleByWeightUseCase(Affinity affinity, QuarrelWeight quarrelWeight, QuarrelEnding quarrelEnding)
    {
        _affinity = affinity;
        _quarrelWeight = quarrelWeight;
        _quarrelEnding = quarrelEnding;
    }

    /// <summary>Both sides as they go to law with their own lords.</summary>
    public QuarrelScales Scales(Quarrel quarrel) =>
        _quarrelWeight.Weigh(quarrel.ShireId, SideOf(quarrel.FirstHouseId), SideOf(quarrel.SecondHouseId));

    public QuarrelOutcome Execute(Quarrel quarrel, string? playerClanId, float day)
    {
        QuarrelScales scales = Scales(quarrel);
        bool firstWins = _quarrelWeight.FirstWins(scales);

        return new QuarrelOutcome(
            _quarrelEnding.Won(quarrel, QuarrelEndKind.ByWeight, firstWins, scales, playerClanId, day), scales.FirstChance);
    }

    public QuarrelSide SideOf(string houseId) => new(houseId, _affinity.LordOf(houseId));
}
