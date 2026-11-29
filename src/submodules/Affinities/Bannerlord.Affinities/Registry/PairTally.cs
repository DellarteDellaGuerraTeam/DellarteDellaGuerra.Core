using System.Collections.Generic;
using System.Linq;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// A whole number kept for each pair of ids, such as a hero's favour with a patron. Line:
/// FirstId|SecondId|Amount.
/// </summary>
public sealed class PairTally
{
    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, Dictionary<string, int>> _amounts = new();

    public PairTally(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public int Get(string firstId, string secondId) =>
        _amounts.TryGetValue(firstId, out Dictionary<string, int>? row) && row.TryGetValue(secondId, out int amount)
            ? amount
            : 0;

    public void Set(string firstId, string secondId, int amount)
    {
        if (!_amounts.TryGetValue(firstId, out Dictionary<string, int>? row))
        {
            row = new Dictionary<string, int>();
            _amounts[firstId] = row;
        }

        row[secondId] = amount;
    }

    public IReadOnlyList<string> SecondIdsOf(string firstId) =>
        _amounts.TryGetValue(firstId, out Dictionary<string, int>? row) ? row.Keys.ToList() : new List<string>();

    public List<string> Write() =>
        _amounts
            .SelectMany(row => row.Value.Select(cell => _saveLine.Write(row.Key, cell.Key, cell.Value)))
            .ToList();

    public void Read(List<string> lines)
    {
        _amounts.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);

            if (fields.Length < 3)
            {
                continue;
            }

            Set(fields[0], fields[1], _saveLine.Whole(fields[2]));
        }
    }
}
