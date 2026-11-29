using System.Collections.Generic;
using System.Linq;

namespace Bannerlord.Affinities.Registry;

/// <summary>A whole number kept for each id, such as a see's treasury. Line: Id|Amount.</summary>
public sealed class SingleTally
{
    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, int> _amounts = new();

    public SingleTally(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public int? Find(string id) => _amounts.TryGetValue(id, out int amount) ? amount : null;

    public void Set(string id, int amount) => _amounts[id] = amount;

    public List<string> Write() => _amounts.Select(cell => _saveLine.Write(cell.Key, cell.Value)).ToList();

    public void Read(List<string> lines)
    {
        _amounts.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);

            if (fields.Length < 2)
            {
                continue;
            }

            Set(fields[0], _saveLine.Whole(fields[1]));
        }
    }
}
