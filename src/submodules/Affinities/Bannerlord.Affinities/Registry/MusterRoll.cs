using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Mustering.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The musters running and what is remembered of those past. Lines:
/// C|LordClanId|Cause|WarId|EnemyClanId|StartDay|EndDay|Summons|AnswerByDay|Called,..|Fought,..|Rode,..|SummonsWeighedDay
/// for a muster (a line without the last two reads as nobody ridden yet and weighed on its first day), G|LordClanId|Day for a lord's last general call, E|LordClanId|Day for the day his
/// last muster ended, and S|LordClanId|Day for the muster the player last shirked. A save from
/// before musters has none of them, which reads as nobody ever called out.
/// </summary>
public sealed class MusterRoll : IMusterRoll, IMusterMemory, ISavedState
{
    private const char ListDelimiter = ',';

    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, MusterCall> _musterCalls = new();
    private readonly Dictionary<string, float> _lastGeneralCallByLord = new();
    private readonly Dictionary<string, float> _lastEndedByLord = new();
    private MusterShirk? _musterShirk;

    public MusterRoll(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesMusters";

    public bool IsEmpty => _musterCalls.Count == 0;

    public MusterCall? Find(string lordClanId) =>
        _musterCalls.TryGetValue(lordClanId, out MusterCall? musterCall) ? musterCall : null;

    public IReadOnlyList<MusterCall> All() => _musterCalls.Values.ToList();

    public void Save(MusterCall musterCall) => _musterCalls[musterCall.LordClanId] = musterCall;

    public void Remove(string lordClanId) => _musterCalls.Remove(lordClanId);

    public float? LastGeneralCall(string lordClanId) =>
        _lastGeneralCallByLord.TryGetValue(lordClanId, out float day) ? day : null;

    public void NoteGeneralCall(string lordClanId, float day) => _lastGeneralCallByLord[lordClanId] = day;

    public float? LastEnded(string lordClanId) =>
        _lastEndedByLord.TryGetValue(lordClanId, out float day) ? day : null;

    public void NoteEnded(string lordClanId, float day) => _lastEndedByLord[lordClanId] = day;

    public MusterShirk? Shirk() => _musterShirk;

    public void NoteShirk(MusterShirk musterShirk) => _musterShirk = musterShirk;

    public List<string> Write()
    {
        List<string> lines = _musterCalls.Values
            .Select(call => _saveLine.Write(
                "C", call.LordClanId, call.Cause, call.WarId, call.EnemyClanId, call.StartDay, call.EndDay,
                call.PlayerSummons, call.AnswerByDay, string.Join(ListDelimiter.ToString(), call.CalledClanIds),
                string.Join(ListDelimiter.ToString(), call.BattleClanIds),
                string.Join(ListDelimiter.ToString(), call.RodeClanIds), call.SummonsWeighedDay))
            .ToList();
        lines.AddRange(_lastGeneralCallByLord.Select(pair => _saveLine.Write("G", pair.Key, pair.Value)));
        lines.AddRange(_lastEndedByLord.Select(pair => _saveLine.Write("E", pair.Key, pair.Value)));

        if (_musterShirk is not null)
        {
            lines.Add(_saveLine.Write("S", _musterShirk.LordClanId, _musterShirk.Day));
        }

        return lines;
    }

    public void Read(List<string> lines)
    {
        _musterCalls.Clear();
        _lastGeneralCallByLord.Clear();
        _lastEndedByLord.Clear();
        _musterShirk = null;

        foreach (string line in lines)
        {
            ReadLine(_saveLine.Read(line));
        }
    }

    private void ReadLine(string[] fields)
    {
        float? day = fields.Length < 3 ? null : _saveLine.Number(fields[2]);

        if (fields[0] == "C")
        {
            ReadCall(fields);
        }
        else if (fields[0] == "G" && day is not null)
        {
            _lastGeneralCallByLord[fields[1]] = day.Value;
        }
        else if (fields[0] == "E" && day is not null)
        {
            _lastEndedByLord[fields[1]] = day.Value;
        }
        else if (fields[0] == "S" && day is not null)
        {
            _musterShirk = new MusterShirk(fields[1], day.Value);
        }
    }

    private void ReadCall(string[] fields)
    {
        MusterCause? cause = fields.Length < 11 ? null : _saveLine.Enum<MusterCause>(fields[2]);
        SummonsState? summons = fields.Length < 11 ? null : _saveLine.Enum<SummonsState>(fields[7]);

        if (cause is null || summons is null)
        {
            return;
        }

        Save(new MusterCall(
            fields[1], cause.Value, _saveLine.Text(fields[3]), _saveLine.Text(fields[4]),
            _saveLine.Number(fields[5]) ?? 0f, _saveLine.Number(fields[6]) ?? 0f,
            List(fields[9]), List(fields[10]), summons.Value, _saveLine.Number(fields[8]) ?? 0f)
        {
            RodeClanIds = fields.Length > 11 ? List(fields[11]) : new List<string>(),
            SummonsWeighedDay = (fields.Length > 12 ? _saveLine.Number(fields[12]) : null) ?? 0f
        });
    }

    private static List<string> List(string field) =>
        field.Split(ListDelimiter).Where(id => id.Length > 0).ToList();
}
