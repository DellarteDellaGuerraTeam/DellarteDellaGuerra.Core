using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Duties.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The duties of each office the player has done, as they are saved: whether each was done
/// corruptly, oldest first. Only the newest few of each office are kept, more than any rule looks
/// back on. A save made before there was a roll, or one whose lines name no office, loads with none.
/// Line: OfficeId|1 for a corrupt act, OfficeId|0 for a duty done honestly.
/// </summary>
public sealed class JudgementRoll : IJudgementRoll, ISavedState
{
    private const int Kept = 20;

    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, List<bool>> _corruptByOffice = new();

    public JudgementRoll(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesJudgements";

    public void Record(string officeId, bool corrupt)
    {
        if (!_corruptByOffice.TryGetValue(officeId, out List<bool>? roll))
        {
            roll = new List<bool>();
            _corruptByOffice[officeId] = roll;
        }

        roll.Add(corrupt);

        if (roll.Count > Kept)
        {
            roll.RemoveAt(0);
        }
    }

    public IReadOnlyList<bool> Recent(string officeId) =>
        _corruptByOffice.TryGetValue(officeId, out List<bool>? roll) ? roll.ToList() : new List<bool>();

    public List<string> Write() =>
        _corruptByOffice.SelectMany(pair => pair.Value.Select(corrupt => _saveLine.Write(pair.Key, corrupt))).ToList();

    public void Read(List<string> lines)
    {
        _corruptByOffice.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);

            if (fields.Length >= 2 && fields[0].Length > 0)
            {
                Record(fields[0], _saveLine.Flag(fields[1]));
            }
        }
    }
}
