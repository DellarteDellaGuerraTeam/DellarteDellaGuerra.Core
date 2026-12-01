using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The last battle each retained house won at its lord's side. One line a house, so the save
/// stays small. Line: RetainerClanId|LordClanId|Day.
/// </summary>
public sealed class VictoryRoll : IVictoryRoll, ISavedState
{
    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, SharedVictory> _victories = new();

    public VictoryRoll(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesVictories";

    public SharedVictory? Find(string retainerClanId) =>
        _victories.TryGetValue(retainerClanId, out SharedVictory? victory) ? victory : null;

    public void Save(SharedVictory sharedVictory) => _victories[sharedVictory.RetainerClanId] = sharedVictory;

    public List<string> Write() =>
        _victories.Values
            .Select(victory => _saveLine.Write(victory.RetainerClanId, victory.LordClanId, victory.Day))
            .ToList();

    public void Read(List<string> lines)
    {
        _victories.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);
            float? day = fields.Length < 3 ? null : _saveLine.Number(fields[2]);

            if (day is null)
            {
                continue;
            }

            Save(new SharedVictory(fields[0], fields[1], day.Value));
        }
    }
}
