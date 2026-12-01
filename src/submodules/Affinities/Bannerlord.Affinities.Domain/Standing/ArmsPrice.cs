using System;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Standing;

/// <summary>
/// What the heralds ask of a hero for a grant of arms today. Every day he has served a lord as a
/// soldier, whoever the lord was, takes something off the full price, down to a floor. The days
/// are his own: a discharge does not lose them, and an heir does not inherit them.
/// </summary>
public sealed class ArmsPrice
{
    private readonly IServiceRoll _serviceRoll;
    private readonly StandingRules _standingRules;

    public ArmsPrice(IServiceRoll serviceRoll, StandingRules standingRules)
    {
        _serviceRoll = serviceRoll;
        _standingRules = standingRules;
    }

    public int Of(string heroId)
    {
        long reduced = _standingRules.ArmsGrantCost
                       - (long)_standingRules.ArmsDiscountPerDayServed * DaysServed(heroId);

        return (int)Math.Max(_standingRules.ArmsGrantFloor, reduced);
    }

    /// <summary>The days the hero has served as a soldier, under every lord together.</summary>
    public int DaysServed(string heroId) => _serviceRoll.TotalDaysServed(heroId);

    /// <summary>What his days under arms have taken off the full price so far.</summary>
    public int SavedBy(string heroId) => _standingRules.ArmsGrantCost - Of(heroId);
}
