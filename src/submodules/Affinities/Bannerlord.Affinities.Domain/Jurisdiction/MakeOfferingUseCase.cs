using System;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Jurisdiction;

public enum OfferingResult
{
    Offered,
    NotASee,
    TooSoon,
    CannotAfford
}

/// <summary>
/// A hero makes an offering to a bishop's see. A see has no battles to be won at its side, so
/// gold laid on its altar is how a layman earns its favour and, with it, the see's offices. The
/// see takes notice of one offering a week from the same man, so favour is not simply bought.
/// </summary>
public sealed class MakeOfferingUseCase
{
    private readonly ShireMap _shireMap;
    private readonly IPurse _purse;
    private readonly ISeeTreasury _seeTreasury;
    private readonly IDeedLog _deedLog;
    private readonly RecordDeedUseCase _recordDeedUseCase;
    private readonly ServiceRules _serviceRules;

    public MakeOfferingUseCase(
        ShireMap shireMap,
        IPurse purse,
        ISeeTreasury seeTreasury,
        IDeedLog deedLog,
        RecordDeedUseCase recordDeedUseCase,
        ServiceRules serviceRules)
    {
        _shireMap = shireMap;
        _purse = purse;
        _seeTreasury = seeTreasury;
        _deedLog = deedLog;
        _recordDeedUseCase = recordDeedUseCase;
        _serviceRules = serviceRules;
    }

    public int Cost => 1000;

    public float IntervalDays => _serviceRules.OfferingIntervalDays;

    /// <summary>The days until the see will notice another offering of the hero's; zero when it would today.</summary>
    public int DaysToWait(string heroId, string seeId, float day)
    {
        Deed? last = _deedLog.DeedsOf(heroId)
            .LastOrDefault(deed => deed.Kind == DeedKind.Offering && deed.PatronId == seeId);

        if (last is null || day >= last.Day + IntervalDays)
        {
            return 0;
        }

        return (int)Math.Ceiling(last.Day + IntervalDays - day);
    }

    public OfferingResult Execute(string heroId, string seeId, float day)
    {
        if (!_shireMap.IsSee(seeId))
        {
            return OfferingResult.NotASee;
        }

        if (DaysToWait(heroId, seeId, day) > 0)
        {
            return OfferingResult.TooSoon;
        }

        if (_purse.GoldOf(heroId) < Cost)
        {
            return OfferingResult.CannotAfford;
        }

        _purse.Take(heroId, Cost);
        _seeTreasury.Deposit(seeId, Cost);
        _recordDeedUseCase.Execute(heroId, seeId, DeedKind.Offering, day);

        return OfferingResult.Offered;
    }
}
