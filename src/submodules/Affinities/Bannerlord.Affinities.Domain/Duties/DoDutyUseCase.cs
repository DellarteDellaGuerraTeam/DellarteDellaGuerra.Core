using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Duties;

public enum DutyResultKind
{
    Done,

    /// <summary>The office has no open duty, or is not the player's.</summary>
    NoDuty,

    /// <summary>The duty is not done that way.</summary>
    NoSuchChoice,

    /// <summary>The player has too little of what the way asks for.</summary>
    TooLittle
}

/// <summary>What came of doing a duty: the way it was done, the patron and his favour after it.</summary>
public readonly struct DutyResult
{
    public DutyResult(DutyResultKind kind, Duty? duty = null, Office? office = null, DutyOption? option = null,
        string? patronId = null, int? favourAfter = null)
    {
        Kind = kind;
        Duty = duty;
        Office = office;
        Option = option;
        PatronId = patronId;
        FavourAfter = favourAfter;
    }

    public DutyResultKind Kind { get; }
    public Duty? Duty { get; }
    public Office? Office { get; }
    public DutyOption? Option { get; }
    public string? PatronId { get; }
    public int? FavourAfter { get; }
}

/// <summary>
/// The player does an open duty of one of his offices one of its ways. What the way asks for is
/// weighed afresh, the food or men are handed over, the purse paid or filled, the walls' money put
/// into the place's works, the favour moved, the duty written on the office's roll (pickings as a
/// corrupt act, which may make a habit the patron hears of), and the duty closed. A judgement is
/// given through <see cref="JudgeCaseUseCase"/>.
/// </summary>
public sealed class DoDutyUseCase
{
    private readonly IDutyRepository _dutyRepository;
    private readonly IOfficeRepository _officeRepository;
    private readonly DutyOptions _dutyOptions;
    private readonly JudgeCaseUseCase _judgeCaseUseCase;
    private readonly DutyDischarge _dutyDischarge;
    private readonly CorruptionHabit _corruptionHabit;
    private readonly IProvisions _provisions;
    private readonly ISettlementWorks _settlementWorks;
    private readonly IPurse _purse;
    private readonly IFavourLedger _favourLedger;
    private readonly DutyPlans _dutyPlans;
    private readonly DutyRules _dutyRules;

    public DoDutyUseCase(
        IDutyRepository dutyRepository,
        IOfficeRepository officeRepository,
        DutyOptions dutyOptions,
        JudgeCaseUseCase judgeCaseUseCase,
        DutyDischarge dutyDischarge,
        IProvisions provisions,
        IPurse purse,
        IFavourLedger favourLedger,
        DutyPlans dutyPlans,
        CorruptionHabit corruptionHabit,
        ISettlementWorks settlementWorks,
        DutyRules dutyRules)
    {
        _dutyRepository = dutyRepository;
        _officeRepository = officeRepository;
        _dutyOptions = dutyOptions;
        _judgeCaseUseCase = judgeCaseUseCase;
        _dutyDischarge = dutyDischarge;
        _corruptionHabit = corruptionHabit;
        _provisions = provisions;
        _settlementWorks = settlementWorks;
        _purse = purse;
        _favourLedger = favourLedger;
        _dutyPlans = dutyPlans;
        _dutyRules = dutyRules;
    }

    public DutyResult Execute(string heroId, string clanId, string officeId, DutyChoice choice, float day)
    {
        Office? office = _officeRepository.Find(officeId);
        Duty? duty = _dutyRepository.Find(officeId);

        if (office is null || duty is null || office.HolderClanId != clanId)
        {
            return new DutyResult(DutyResultKind.NoDuty);
        }

        IReadOnlyList<DutyOption> options = _dutyOptions.Of(duty, office, heroId);

        if (!options.Any(each => each.Choice == choice))
        {
            return new DutyResult(DutyResultKind.NoSuchChoice, duty, office);
        }

        DutyOption option = options.First(each => each.Choice == choice);

        if (!option.IsOpen)
        {
            return new DutyResult(DutyResultKind.TooLittle, duty, office, option);
        }

        Do(heroId, clanId, office, duty, option, day);
        _dutyDischarge.PayPerquisites(heroId, office);
        _dutyDischarge.Close(office.Id, day);
        string? patronId = _dutyDischarge.PatronOf(office, clanId);

        return new DutyResult(
            DutyResultKind.Done, duty, office, option, patronId,
            patronId is null ? null : _favourLedger.FavourWith(heroId, patronId));
    }

    /// <summary>
    /// A fight won in the shire: does the one open duty of the field there that such a fight
    /// answers, the soonest due; bandits for all of them, a realm's enemies for riding the march.
    /// The beaten side must have counted a band of men when the fight began. Null when it did none.
    /// </summary>
    public DutyResult? FoughtIn(
        string heroId, string clanId, string shireId, bool bandits, bool enemies, float day, int beatenAtStart)
    {
        if (beatenAtStart < _dutyRules.OutlawBandAtLeast)
        {
            return null;
        }

        Duty? duty = _dutyRepository.All()
            .Where(each => _dutyPlans.IsInTheField(each.Kind) && (bandits || (enemies && _dutyPlans.CountsEnemies(each.Kind))))
            .Where(each => _officeRepository.Find(each.OfficeId)?.ShireId == shireId)
            .OrderBy(each => each.DueDay)
            .FirstOrDefault();

        if (duty is null)
        {
            return null;
        }

        DutyResult result = Execute(heroId, clanId, duty.OfficeId, DutyChoice.Fight, day);

        return result.Kind == DutyResultKind.Done ? result : null;
    }

    private void Do(string heroId, string clanId, Office office, Duty duty, DutyOption option, float day)
    {
        if (option.Stakes is not null && duty.Case is not null)
        {
            _judgeCaseUseCase.Execute(heroId, clanId, office, duty.Case, option.Choice == DutyChoice.ForFirst, day);
            return;
        }

        if (option.Choice == DutyChoice.HandOver && _dutyPlans.WantsFood(duty.Kind))
        {
            _provisions.HandOverFood(heroId, duty.PlaceId!, duty.Amount);
        }
        else if (option.Choice == DutyChoice.HandOver)
        {
            _provisions.HandOverMen(heroId, duty.PlaceId!, duty.Amount);
        }

        if (option.Cost > 0)
        {
            _purse.Take(heroId, option.Cost);
        }

        if (option.Choice == DutyChoice.Pay && duty.PlaceId is not null)
        {
            _settlementWorks.FundRepairs(duty.PlaceId, option.Cost);
        }

        if (option.Gain > 0)
        {
            _purse.Give(heroId, option.Gain);
        }

        Judge(heroId, clanId, office, option, day);
    }

    private void Judge(string heroId, string clanId, Office office, DutyOption option, float day)
    {
        bool corrupt = option.Choice == DutyChoice.TakePickings;
        _corruptionHabit.Record(office.Id, corrupt);

        if (option.PatronFavour > 0)
        {
            _dutyDischarge.Deed(heroId, office, clanId, DeedKind.DutyDone, day);
        }
        else if (corrupt && option.PatronFavour < 0)
        {
            _dutyDischarge.Deed(heroId, office, clanId, DeedKind.JusticeSold, day);
        }
    }
}
