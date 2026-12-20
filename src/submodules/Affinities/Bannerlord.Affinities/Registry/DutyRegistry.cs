using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Duties.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The open duties of the player's offices and how each office's duties run, as they are saved. A
/// save made before there were duties loads with none, and the round begins them. A line of a kind
/// this build does not know is left out.
/// Duty line: D|OfficeId|Kind|LaidDay|DueDay|PlaceId|Amount|Warned|FirstHouseId|SecondHouseId|ThingId|CasePlaceId|RightWithFirst|LordsManId|LordId|BetweenTenants.
/// Cycle line: C|OfficeId|HeldSinceDay|NextLayDay|Turn|NeglectedInARow|LastCaseThingId|LastCasePlaceId.
/// An older line without the last fields reads as a case between houses and a cycle with no last case.
/// </summary>
public sealed class DutyRegistry : IDutyRepository, ISavedState
{
    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, Duty> _duties = new();
    private readonly Dictionary<string, DutyCycle> _cycles = new();

    public DutyRegistry(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesDuties";

    public Duty? Find(string officeId) => _duties.TryGetValue(officeId, out Duty? duty) ? duty : null;

    public IReadOnlyList<Duty> All() => _duties.Values.ToList();

    public void Save(Duty duty) => _duties[duty.OfficeId] = duty;

    public void Remove(string officeId) => _duties.Remove(officeId);

    public DutyCycle? FindCycle(string officeId) => _cycles.TryGetValue(officeId, out DutyCycle? cycle) ? cycle : null;

    public IReadOnlyList<DutyCycle> Cycles() => _cycles.Values.ToList();

    public void SaveCycle(DutyCycle cycle) => _cycles[cycle.OfficeId] = cycle;

    public void RemoveCycle(string officeId) => _cycles.Remove(officeId);

    public List<string> Write() =>
        _duties.Values.Select(WriteDuty).Concat(_cycles.Values.Select(WriteCycle)).ToList();

    public void Read(List<string> lines)
    {
        _duties.Clear();
        _cycles.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);

            if (fields.Length >= 15 && fields[0] == "D")
            {
                ReadDuty(fields);
            }
            else if (fields.Length >= 6 && fields[0] == "C" && fields[1].Length > 0)
            {
                _cycles[fields[1]] = new DutyCycle(
                    fields[1], _saveLine.Number(fields[2]), _saveLine.Number(fields[3]) ?? 0f,
                    _saveLine.Whole(fields[4]), _saveLine.Whole(fields[5]),
                    fields.Length >= 8 ? _saveLine.Text(fields[6]) : null, fields.Length >= 8 ? _saveLine.Text(fields[7]) : null);
            }
        }
    }

    private string WriteDuty(Duty duty)
    {
        CourtCase? courtCase = duty.Case;

        return _saveLine.Write(
            "D", duty.OfficeId, duty.Kind, duty.LaidDay, duty.DueDay, duty.PlaceId, duty.Amount, duty.Warned,
            courtCase?.FirstHouseId, courtCase?.SecondHouseId, courtCase?.ThingId, courtCase?.PlaceId,
            courtCase?.RightWithFirst, courtCase?.LordsManId, courtCase?.LordId, courtCase?.BetweenTenants);
    }

    private string WriteCycle(DutyCycle cycle) =>
        _saveLine.Write(
            "C", cycle.OfficeId, cycle.HeldSinceDay, cycle.NextLayDay, cycle.Turn, cycle.NeglectedInARow,
            cycle.LastCaseThingId, cycle.LastCasePlaceId);

    private void ReadDuty(string[] fields)
    {
        DutyKind? kind = _saveLine.Enum<DutyKind>(fields[2]);

        if (kind is null || fields[1].Length == 0)
        {
            return;
        }

        CourtCase? courtCase = fields[8].Length == 0 || fields[11].Length == 0
            ? null
            : new CourtCase(
                fields[8], _saveLine.Text(fields[9]), fields[10], fields[11], _saveLine.Flag(fields[12]),
                _saveLine.Text(fields[13]), _saveLine.Text(fields[14]), fields.Length >= 16 && _saveLine.Flag(fields[15]));

        _duties[fields[1]] = new Duty(
            fields[1], kind.Value, _saveLine.Number(fields[3]) ?? 0f, _saveLine.Number(fields[4]) ?? 0f,
            _saveLine.Text(fields[5]), _saveLine.Whole(fields[6]), _saveLine.Flag(fields[7]), courtCase);
    }
}
