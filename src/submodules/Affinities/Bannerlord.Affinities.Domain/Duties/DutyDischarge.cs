using System;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Service;

namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// What every way of doing a duty shares: whose favour it moves (the patron who gave the office,
/// else whoever has it in his gift today, never the officer's own house), the perquisites it
/// pays, and closing it, which clears the neglects and keeps the next duty at least a few days off.
/// </summary>
public sealed class DutyDischarge
{
    private readonly IDutyRepository _dutyRepository;
    private readonly OfficePatrons _officePatrons;
    private readonly RecordDeedUseCase _recordDeedUseCase;
    private readonly IPurse _purse;
    private readonly DutyRules _dutyRules;

    public DutyDischarge(
        IDutyRepository dutyRepository,
        OfficePatrons officePatrons,
        RecordDeedUseCase recordDeedUseCase,
        IPurse purse,
        DutyRules dutyRules)
    {
        _dutyRepository = dutyRepository;
        _officePatrons = officePatrons;
        _recordDeedUseCase = recordDeedUseCase;
        _purse = purse;
        _dutyRules = dutyRules;
    }

    public string? PatronOf(Office office, string clanId)
    {
        string? patronId = office.GrantedByPatronId ?? _officePatrons.PatronOf(office);

        return patronId == clanId ? null : patronId;
    }

    /// <summary>Records a deed with the office's patron and returns the hero's favour after it, or null when nobody saw it.</summary>
    public int? Deed(string heroId, Office office, string clanId, DeedKind kind, float day)
    {
        string? patronId = PatronOf(office, clanId);

        return patronId is null ? null : _recordDeedUseCase.Execute(heroId, patronId, kind, day);
    }

    /// <summary>Pays the office's perquisites into the hero's purse and returns them.</summary>
    public int PayPerquisites(string heroId, Office office)
    {
        int perquisites = _dutyRules.PerquisitesOf(office.Kind);
        _purse.Give(heroId, perquisites);

        return perquisites;
    }

    public void Close(string officeId, float day)
    {
        _dutyRepository.Remove(officeId);
        DutyCycle? cycle = _dutyRepository.FindCycle(officeId);

        if (cycle is null)
        {
            return;
        }

        _dutyRepository.SaveCycle(cycle with
        {
            NeglectedInARow = 0,
            NextLayDay = Math.Max(cycle.NextLayDay, day + _dutyRules.FirstDutyAfterDays)
        });
    }
}
