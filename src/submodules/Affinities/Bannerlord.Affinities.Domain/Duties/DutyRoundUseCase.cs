using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// The daily round of the player's duties. A duty of an office he no longer holds is dropped
/// unspoken, and so is one of an office he lost and got back, whose duties start afresh. Each
/// office he holds lays its first duty a few days after he took it and the next a cadence after
/// that. A duty near its day is warned of once. A duty past its day is neglect, which costs favour
/// with the patron and, a second time in a row, the office itself, which the talk of the shire
/// hears of, and the patron will not hear him for that office again for a year. A duty that was hindered is no neglect: with the player a prisoner it is laid again;
/// at a place besieged, raided or held by his enemy, or in the field with no band abroad, it is set
/// aside and the next duty comes in its turn. Only the player's offices raise duties.
/// </summary>
public sealed class DutyRoundUseCase
{
    private readonly IDutyRepository _dutyRepository;
    private readonly IOfficeRepository _officeRepository;
    private readonly LayDutyUseCase _layDutyUseCase;
    private readonly DutyGround _dutyGround;
    private readonly DutyDischarge _dutyDischarge;
    private readonly OfficeRegister _officeRegister;
    private readonly IRumourMill _rumourMill;
    private readonly DutyRules _dutyRules;
    private readonly IPetitionBars _petitionBars;

    public DutyRoundUseCase(
        IDutyRepository dutyRepository,
        IOfficeRepository officeRepository,
        LayDutyUseCase layDutyUseCase,
        DutyGround dutyGround,
        DutyDischarge dutyDischarge,
        OfficeRegister officeRegister,
        IRumourMill rumourMill,
        DutyRules dutyRules,
        IPetitionBars petitionBars)
    {
        _petitionBars = petitionBars;
        _dutyRepository = dutyRepository;
        _officeRepository = officeRepository;
        _layDutyUseCase = layDutyUseCase;
        _dutyGround = dutyGround;
        _dutyDischarge = dutyDischarge;
        _officeRegister = officeRegister;
        _rumourMill = rumourMill;
        _dutyRules = dutyRules;
    }

    public IReadOnlyList<DutyEvent> Execute(string heroId, string clanId, float day)
    {
        _petitionBars.LiftBy(day);
        IReadOnlyList<Office> held = _officeRepository.HeldBy(clanId);
        DropOrphans(held);
        var events = new List<DutyEvent>();

        foreach (Office office in held)
        {
            DutyCycle cycle = CycleOf(office, day);
            Duty? duty = _dutyRepository.Find(office.Id);

            if (duty is null)
            {
                Lay(office, cycle, clanId, day, events);
            }
            else if (day >= duty.DueDay)
            {
                events.Add(Lapse(heroId, clanId, office, duty, day));
            }
            else if (!duty.Warned && day >= duty.DueDay - _dutyRules.WarningDaysBefore)
            {
                _dutyRepository.Save(duty with { Warned = true });
                events.Add(new DutyEvent(DutyEventKind.Warned, office, duty));
            }
        }

        return events;
    }

    /// <summary>Lapses the open duty of the office now, as the round does on its day; null when none is open.</summary>
    public DutyEvent? LapseNow(string heroId, string clanId, string officeId, float day)
    {
        Office? office = _officeRepository.Find(officeId);
        Duty? duty = _dutyRepository.Find(officeId);

        if (office is null || duty is null || office.HolderClanId != clanId)
        {
            return null;
        }

        return Lapse(heroId, clanId, office, duty, day);
    }

    /// <summary>The office's cycle, begun afresh for an office newly taken or got back.</summary>
    public DutyCycle CycleOf(Office office, float day)
    {
        DutyCycle? cycle = _dutyRepository.FindCycle(office.Id);

        if (cycle is not null && cycle.HeldSinceDay == office.HeldSinceDay)
        {
            return cycle;
        }

        float first = (office.HeldSinceDay ?? day) + _dutyRules.FirstDutyAfterDays;

        // A save made before there were duties holds old offices: their first duty comes a few days from now.
        if (first < day)
        {
            first = day + _dutyRules.FirstDutyAfterDays;
        }

        var fresh = new DutyCycle(office.Id, office.HeldSinceDay, first);
        _dutyRepository.Remove(office.Id);
        _dutyRepository.SaveCycle(fresh);

        return fresh;
    }

    private void DropOrphans(IReadOnlyList<Office> held)
    {
        var heldIds = new HashSet<string>(held.Select(office => office.Id));

        foreach (Duty duty in _dutyRepository.All().Where(duty => !heldIds.Contains(duty.OfficeId)))
        {
            _dutyRepository.Remove(duty.OfficeId);
        }

        foreach (DutyCycle cycle in _dutyRepository.Cycles().Where(cycle => !heldIds.Contains(cycle.OfficeId)))
        {
            _dutyRepository.RemoveCycle(cycle.OfficeId);
        }
    }

    private void Lay(Office office, DutyCycle cycle, string clanId, float day, List<DutyEvent> events)
    {
        if (day < cycle.NextLayDay)
        {
            return;
        }

        Duty? laid = _layDutyUseCase.Execute(office, cycle, clanId, day);

        if (laid is null)
        {
            _dutyRepository.SaveCycle(cycle with { NextLayDay = day + _dutyRules.FirstDutyAfterDays });
            return;
        }

        events.Add(new DutyEvent(DutyEventKind.Laid, office, laid, _dutyDischarge.PatronOf(office, clanId)));
    }

    private DutyEvent Lapse(string heroId, string clanId, Office office, Duty duty, float day)
    {
        DutyHindrance hindrance = _dutyGround.HindranceOf(duty, heroId, clanId, office.ShireId);

        if (hindrance == DutyHindrance.Captive)
        {
            Duty again = duty with { LaidDay = day, DueDay = day + _dutyRules.DaysToDo, Warned = false };
            _dutyRepository.Save(again);

            return new DutyEvent(DutyEventKind.Hindered, office, again, Hindrance: hindrance);
        }

        // A place that cannot be reached, or a shire with nobody to fight, would only hinder the same duty again.
        if (hindrance != DutyHindrance.None)
        {
            _dutyRepository.Remove(office.Id);

            return new DutyEvent(DutyEventKind.SetAside, office, duty, Hindrance: hindrance);
        }

        _dutyRepository.Remove(office.Id);
        string? patronId = _dutyDischarge.PatronOf(office, clanId);
        int? favour = _dutyDischarge.Deed(heroId, office, clanId, DeedKind.DutyNeglected, day);
        DutyCycle cycle = CycleOf(office, day);
        int neglected = cycle.NeglectedInARow + 1;

        if (neglected < _dutyRules.NeglectsBeforeTurnedOut)
        {
            _dutyRepository.SaveCycle(cycle with { NeglectedInARow = neglected });

            return new DutyEvent(DutyEventKind.Neglected, office, duty, patronId, favour);
        }

        // The office is emptied as a patron's take-back empties it, but its patron is not blamed for it.
        _officeRegister.Vacate(office);
        _dutyRepository.RemoveCycle(office.Id);
        _rumourMill.Spread(RumourKind.TurnedOutForNeglect, day, clanId, patronId, office.SeatId, office.Id);

        if (patronId is not null)
        {
            _petitionBars.Bar(clanId, office.Id, patronId, day + _dutyRules.BarredForNeglectDays);
        }

        return new DutyEvent(DutyEventKind.TurnedOut, office, duty, patronId, favour);
    }
}
