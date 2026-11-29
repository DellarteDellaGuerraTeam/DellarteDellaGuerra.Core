using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Domain.Standing;

public enum ArmsGrantResult
{
    Granted,
    AlreadyGentle,
    NotEnoughRenown,
    CannotAfford
}

/// <summary>
/// The first rung: a commoner becomes a gentleman by a grant of arms, earned through renown or
/// bought from the heralds.
/// </summary>
public sealed class GrantArmsUseCase
{
    private readonly StandingLadder _standingLadder;
    private readonly IRenown _renown;
    private readonly IPurse _purse;
    private readonly StandingRules _standingRules;

    public GrantArmsUseCase(
        StandingLadder standingLadder,
        IRenown renown,
        IPurse purse,
        StandingRules standingRules)
    {
        _standingLadder = standingLadder;
        _renown = renown;
        _purse = purse;
        _standingRules = standingRules;
    }

    /// <summary>Grants arms on the strength of the hero's renown.</summary>
    public ArmsGrantResult EarnByRenown(string heroId, float day)
    {
        if (_standingLadder.RankOf(heroId) >= Dignity.Gentleman)
        {
            return ArmsGrantResult.AlreadyGentle;
        }

        if (_renown.RenownOf(heroId) < _standingRules.RenownForArms)
        {
            return ArmsGrantResult.NotEnoughRenown;
        }

        _standingLadder.Raise(heroId, Dignity.Gentleman, day);

        return ArmsGrantResult.Granted;
    }

    /// <summary>Buys a grant of arms from the heralds.</summary>
    public ArmsGrantResult Purchase(string heroId, float day)
    {
        if (_standingLadder.RankOf(heroId) >= Dignity.Gentleman)
        {
            return ArmsGrantResult.AlreadyGentle;
        }

        if (_purse.GoldOf(heroId) < _standingRules.ArmsGrantCost)
        {
            return ArmsGrantResult.CannotAfford;
        }

        _purse.Take(heroId, _standingRules.ArmsGrantCost);
        _standingLadder.Raise(heroId, Dignity.Gentleman, day);

        return ArmsGrantResult.Granted;
    }
}
