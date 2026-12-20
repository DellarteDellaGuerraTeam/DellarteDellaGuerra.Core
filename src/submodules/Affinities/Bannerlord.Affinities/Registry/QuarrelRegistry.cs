using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Quarrels.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The open quarrels and the day the player was last drawn into one. Lines:
/// Q|Id|FirstHouseId|SecondHouseId|ThingId|PlaceId|ShireId|StartDay|SettleDay|LapseDay|RightWithFirst|Part|HoldingId|AskedLord
/// for a quarrel, N|NextId for the next number, and P|Day for the player. A save from before the
/// quarrels has none of them, which reads as nobody at law.
/// </summary>
public sealed class QuarrelRegistry : IQuarrelRoll, IContestedHoldings, ISavedState
{
    private readonly SaveLine _saveLine;
    private readonly Dictionary<int, Quarrel> _quarrels = new();
    private int _nextId = 1;
    private float? _lastTouchingThePlayer;

    public QuarrelRegistry(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesQuarrels";

    public Quarrel? Find(int quarrelId) => _quarrels.TryGetValue(quarrelId, out Quarrel? quarrel) ? quarrel : null;

    public IReadOnlyList<Quarrel> All() => _quarrels.Values.OrderBy(quarrel => quarrel.Id).ToList();

    public int NextId() => _nextId++;

    public void Save(Quarrel quarrel)
    {
        _quarrels[quarrel.Id] = quarrel;

        if (quarrel.Id >= _nextId)
        {
            _nextId = quarrel.Id + 1;
        }
    }

    public void Remove(int quarrelId) => _quarrels.Remove(quarrelId);

    public float? LastTouchingThePlayer() => _lastTouchingThePlayer;

    public void NoteTouchingThePlayer(float day) => _lastTouchingThePlayer = day;

    public bool IsContested(string holdingId) => _quarrels.Values.Any(quarrel => quarrel.HoldingId == holdingId);

    public List<string> Write()
    {
        List<string> lines = All()
            .Select(quarrel => _saveLine.Write(
                "Q", quarrel.Id, quarrel.FirstHouseId, quarrel.SecondHouseId, quarrel.ThingId, quarrel.PlaceId, quarrel.ShireId,
                quarrel.StartDay, quarrel.SettleDay, quarrel.LapseDay, quarrel.RightWithFirst, quarrel.Part, quarrel.HoldingId,
                quarrel.AskedLord))
            .ToList();
        lines.Add(_saveLine.Write("N", _nextId));

        if (_lastTouchingThePlayer is not null)
        {
            lines.Add(_saveLine.Write("P", _lastTouchingThePlayer.Value));
        }

        return lines;
    }

    public void Read(List<string> lines)
    {
        _quarrels.Clear();
        _nextId = 1;
        _lastTouchingThePlayer = null;

        foreach (string line in lines)
        {
            ReadLine(_saveLine.Read(line));
        }
    }

    private void ReadLine(string[] fields)
    {
        if (fields[0] == "Q" && fields.Length >= 14)
        {
            ReadQuarrel(fields);
        }
        else if (fields[0] == "N" && fields.Length >= 2)
        {
            _nextId = System.Math.Max(_nextId, _saveLine.Whole(fields[1]));
        }
        else if (fields[0] == "P" && fields.Length >= 2)
        {
            _lastTouchingThePlayer = _saveLine.Number(fields[1]);
        }
    }

    private void ReadQuarrel(string[] fields)
    {
        QuarrelPart? part = _saveLine.Enum<QuarrelPart>(fields[11]);

        if (part is null)
        {
            return;
        }

        Save(new Quarrel(
            _saveLine.Whole(fields[1]), fields[2], fields[3], fields[4], fields[5], fields[6],
            _saveLine.Number(fields[7]) ?? 0f, _saveLine.Number(fields[8]) ?? 0f, _saveLine.Number(fields[9]) ?? 0f,
            _saveLine.Flag(fields[10]), part.Value, _saveLine.Text(fields[12]), _saveLine.Flag(fields[13])));
    }
}
