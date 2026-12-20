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
/// weighed afresh, the food or men are handed over, the purse paid or filled, the favour moved,
/// and the duty closed. A judgement is given through <see cref="JudgeCaseUseCase"/>.
/// </summary>
public sealed class DoDutyUseCase
{
    private readonly IDutyRepository _dutyRepository;
    private readonly IOfficeRepository _officeRepository;
    private readonly DutyOptions _dutyOptions;
    private readonly JudgeCaseUseCase _judgeCaseUseCase;
    private readonly DutyDischarge _dutyDischarge;
    private readonly IProvisions _provisions;
    private readonly IPurse _purse;
    private readonly IFavourLedger _favourLedger;
    private readonly DutyPlans _dutyPlans;

    public DoDutyUseCase(
        IDutyRepository dutyRepository,
        IOfficeRepository officeRepository,
        DutyOptions dutyOptions,
        JudgeCaseUseCase judgeCaseUseCase,
        DutyDischarge dutyDischarge,
        IProvisions provisions,
        IPurse purse,
        IFavourLedger favourLedger,
        DutyPlans dutyPlans)
    {
        _dutyRepository = dutyRepository;
        _officeRepository = officeRepository;
        _dutyOptions = dutyOptions;
        _judgeCaseUseCase = judgeCaseUseCase;
        _dutyDischarge = dutyDischarge;
        _provisions = provisions;
        _purse = purse;
        _favourLedger = favourLedger;
        _dutyPlans = dutyPlans;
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
    /// A fight won in the shire: does every open duty of the field there that such a fight answers,
    /// bandits for all of them, a realm's enemies for riding the march.
    /// </summary>
    public IReadOnlyList<DutyResult> FoughtIn(string heroId, string clanId, string shireId, bool bandits, bool enemies, float day) =>
        _dutyRepository.All()
            .Where(duty => _dutyPlans.IsInTheField(duty.Kind) && (bandits || (enemies && _dutyPlans.CountsEnemies(duty.Kind))))
            .Where(duty => _officeRepository.Find(duty.OfficeId)?.ShireId == shireId)
            .ToList()
            .Select(duty => Execute(heroId, clanId, duty.OfficeId, DutyChoice.Fight, day))
            .Where(result => result.Kind == DutyResultKind.Done)
            .ToList();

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

        if (option.Gain > 0)
        {
            _purse.Give(heroId, option.Gain);
        }

        if (option.PatronFavour > 0)
        {
            _dutyDischarge.Deed(heroId, office, clanId, DeedKind.DutyDone, day);
        }
    }
}
