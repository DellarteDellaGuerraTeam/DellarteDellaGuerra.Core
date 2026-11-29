using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Domain.Standing;

public enum DistraintResult
{
    NotDue,
    CannotAfford,
    Knighted,
    Fined
}

/// <summary>
/// Distraint of knighthood: a gentleman or esquire whose manors bring in enough must take
/// knighthood, or pay a fine that buys a year's peace.
/// </summary>
public sealed class DistraintUseCase
{
    private readonly StandingLadder _standingLadder;
    private readonly IStandingRepository _standingRepository;
    private readonly IEstateIncome _estateIncome;
    private readonly IPurse _purse;
    private readonly StandingRules _standingRules;

    public DistraintUseCase(
        StandingLadder standingLadder,
        IStandingRepository standingRepository,
        IEstateIncome estateIncome,
        IPurse purse,
        StandingRules standingRules)
    {
        _standingLadder = standingLadder;
        _standingRepository = standingRepository;
        _estateIncome = estateIncome;
        _purse = purse;
        _standingRules = standingRules;
    }

    public bool IsDue(string heroId, string clanId, float day)
    {
        Dignity rank = _standingLadder.RankOf(heroId);

        if (rank != Dignity.Gentleman && rank != Dignity.Esquire)
        {
            return false;
        }

        float? finedUntilDay = _standingRepository.Find(heroId)?.DistraintFinedUntilDay;

        if (finedUntilDay is not null && day < finedUntilDay)
        {
            return false;
        }

        return _estateIncome.AnnualIncomeOf(clanId) >= _standingRules.DistraintAnnualIncome;
    }

    public DistraintResult TakeKnighthood(string heroId, string clanId, float day)
    {
        if (!IsDue(heroId, clanId, day))
        {
            return DistraintResult.NotDue;
        }

        if (_purse.GoldOf(heroId) < _standingRules.KnightingFee)
        {
            return DistraintResult.CannotAfford;
        }

        _purse.Take(heroId, _standingRules.KnightingFee);
        _standingLadder.Raise(heroId, Dignity.Knight, day);

        return DistraintResult.Knighted;
    }

    public DistraintResult PayFine(string heroId, string clanId, float day)
    {
        if (!IsDue(heroId, clanId, day))
        {
            return DistraintResult.NotDue;
        }

        if (_purse.GoldOf(heroId) < _standingRules.DistraintFine)
        {
            return DistraintResult.CannotAfford;
        }

        _purse.Take(heroId, _standingRules.DistraintFine);

        // IsDue passed, so the hero has a standing record.
        GentryStanding standing = _standingRepository.Find(heroId)!;
        _standingRepository.Save(standing with { DistraintFinedUntilDay = day + FeudalYear.Days });

        return DistraintResult.Fined;
    }
}
