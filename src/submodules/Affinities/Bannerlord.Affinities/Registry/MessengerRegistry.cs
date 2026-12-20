using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Quarrels.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The messengers waiting on the player. Lines: M|Id|Kind|SubjectId|ArrivedDay|ShowAfterDay|LapseDay
/// for a messenger, N|NextId, L|Day for the last house that sought his fee, R|ClanId|Day for a
/// house he refused, and W|ClanId|Day for a house he told to wait. A save from before the
/// messengers has none, which reads as nobody waiting; one from before W reads as nobody told to wait.
/// </summary>
public sealed class MessengerRegistry : IMessengerQueue, ISavedState
{
    private readonly SaveLine _saveLine;
    private readonly Dictionary<int, Messenger> _messengers = new();
    private readonly Dictionary<string, float> _refusedByClan = new();
    private readonly Dictionary<string, float> _toldToWaitByClan = new();
    private int _nextId = 1;
    private float? _lastSuitor;

    public MessengerRegistry(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesMessengers";

    public IReadOnlyList<Messenger> All() => _messengers.Values.OrderBy(messenger => messenger.Id).ToList();

    public Messenger? Find(int messengerId) => _messengers.TryGetValue(messengerId, out Messenger? messenger) ? messenger : null;

    public int NextId() => _nextId++;

    public void Save(Messenger messenger)
    {
        _messengers[messenger.Id] = messenger;

        if (messenger.Id >= _nextId)
        {
            _nextId = messenger.Id + 1;
        }
    }

    public void Remove(int messengerId) => _messengers.Remove(messengerId);

    public float? LastSuitor() => _lastSuitor;

    public void NoteSuitor(float day) => _lastSuitor = day;

    public float? Refused(string clanId) => _refusedByClan.TryGetValue(clanId, out float day) ? day : null;

    public void NoteRefused(string clanId, float day) => _refusedByClan[clanId] = day;

    public float? ToldToWait(string clanId) => _toldToWaitByClan.TryGetValue(clanId, out float day) ? day : null;

    public void NoteToldToWait(string clanId, float day) => _toldToWaitByClan[clanId] = day;

    public List<string> Write()
    {
        List<string> lines = All()
            .Select(messenger => _saveLine.Write(
                "M", messenger.Id, messenger.Kind, messenger.SubjectId, messenger.ArrivedDay, messenger.ShowAfterDay, messenger.LapseDay))
            .ToList();
        lines.Add(_saveLine.Write("N", _nextId));
        lines.AddRange(_refusedByClan.Select(pair => _saveLine.Write("R", pair.Key, pair.Value)));
        lines.AddRange(_toldToWaitByClan.Select(pair => _saveLine.Write("W", pair.Key, pair.Value)));

        if (_lastSuitor is not null)
        {
            lines.Add(_saveLine.Write("L", _lastSuitor.Value));
        }

        return lines;
    }

    public void Read(List<string> lines)
    {
        _messengers.Clear();
        _refusedByClan.Clear();
        _toldToWaitByClan.Clear();
        _nextId = 1;
        _lastSuitor = null;

        foreach (string line in lines)
        {
            ReadLine(_saveLine.Read(line));
        }
    }

    private void ReadLine(string[] fields)
    {
        if (fields[0] == "M" && fields.Length >= 7)
        {
            ReadMessenger(fields);
        }
        else if (fields[0] == "N" && fields.Length >= 2)
        {
            _nextId = System.Math.Max(_nextId, _saveLine.Whole(fields[1]));
        }
        else if (fields[0] == "R" && fields.Length >= 3 && _saveLine.Number(fields[2]) is { } refused)
        {
            _refusedByClan[fields[1]] = refused;
        }
        else if (fields[0] == "W" && fields.Length >= 3 && _saveLine.Number(fields[2]) is { } toldToWait)
        {
            _toldToWaitByClan[fields[1]] = toldToWait;
        }
        else if (fields[0] == "L" && fields.Length >= 2)
        {
            _lastSuitor = _saveLine.Number(fields[1]);
        }
    }

    private void ReadMessenger(string[] fields)
    {
        MessengerKind? kind = _saveLine.Enum<MessengerKind>(fields[2]);

        if (kind is null)
        {
            return;
        }

        Save(new Messenger(
            _saveLine.Whole(fields[1]), kind.Value, fields[3], _saveLine.Number(fields[4]) ?? 0f,
            _saveLine.Number(fields[5]) ?? 0f, _saveLine.Number(fields[6]) ?? 0f));
    }
}
