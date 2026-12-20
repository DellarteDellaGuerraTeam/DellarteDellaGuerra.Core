using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The talk of the shire as it is saved, oldest first. A save made before there was any talk
/// loads with none. A line of a kind this build does not know is left out.
/// Line: Serial|Day|Kind|HouseId|OtherHouseId|PlaceId|ThingId|ShireId|RealmId.
/// </summary>
public sealed class RumourLog : IRumourLog, ISavedState
{
    private readonly SaveLine _saveLine;
    private readonly List<Rumour> _rumours = new();

    public RumourLog(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesRumours";

    public IReadOnlyList<Rumour> All() => _rumours.ToList();

    public void Add(Rumour rumour) => _rumours.Add(rumour);

    public void Forget(int serial) => _rumours.RemoveAll(rumour => rumour.Serial == serial);

    public List<string> Write() =>
        _rumours
            .Select(rumour => _saveLine.Write(
                rumour.Serial, rumour.Day, rumour.Kind, rumour.HouseId, rumour.OtherHouseId,
                rumour.PlaceId, rumour.ThingId, rumour.ShireId, rumour.RealmId))
            .ToList();

    public void Read(List<string> lines)
    {
        _rumours.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);
            RumourKind? kind = fields.Length < 9 ? null : _saveLine.Enum<RumourKind>(fields[2]);

            if (kind is null || fields[3].Length == 0)
            {
                continue;
            }

            _rumours.Add(new Rumour(
                _saveLine.Whole(fields[0]), _saveLine.Number(fields[1]) ?? 0f, kind.Value, fields[3],
                _saveLine.Text(fields[4]), _saveLine.Text(fields[5]), _saveLine.Text(fields[6]),
                _saveLine.Text(fields[7]), _saveLine.Text(fields[8])));
        }
    }
}
