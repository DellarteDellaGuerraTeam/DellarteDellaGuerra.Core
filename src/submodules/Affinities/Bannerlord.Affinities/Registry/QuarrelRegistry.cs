using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Quarrels.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The open quarrels and the day the player was last drawn into one. Lines:
/// Q|Id|FirstHouseId|SecondHouseId|ThingId|PlaceId|ShireId|StartDay|SettleDay|LapseDay|RightWithFirst|Part|HoldingId|AskedLord
/// for a quarrel, N|NextId for the next number, P|Day for the player, and K|HoldingId|KeeperId|UntilDay
/// for a holding another house keeps for a season, and T|ShireId|ThingId for the thing the last
/// quarrel of a shire was over. A save from before the quarrels has none of them, which reads as
/// nobody at law; one from before the seasons has no K, and one from before T no T, which read as none.
/// </summary>
public sealed class QuarrelRegistry : IQuarrelRoll, IContestedHoldings, ISavedState
{
    private readonly SaveLine _saveLine;
    private readonly Dictionary<int, Quarrel> _quarrels = new();
    private int _nextId = 1;
    private float? _lastTouchingThePlayer;
    private readonly Dictionary<string, ForfeitSeason> _seasons = new();
    private readonly Dictionary<string, string> _lastThingByShire = new();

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

    public ForfeitSeason? SeasonOf(string holdingId) => _seasons.TryGetValue(holdingId, out ForfeitSeason? season) ? season : null;

    public void Forfeit(ForfeitSeason season) => _seasons[season.HoldingId] = season;

    public IReadOnlyList<ForfeitSeason> Seasons() => _seasons.Values.OrderBy(season => season.HoldingId).ToList();

    public void EndSeason(string holdingId) => _seasons.Remove(holdingId);

    public string? LastThingIn(string shireId) => _lastThingByShire.TryGetValue(shireId, out string? thingId) ? thingId : null;

    public void NoteThing(string shireId, string thingId) => _lastThingByShire[shireId] = thingId;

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

        lines.AddRange(Seasons().Select(season => _saveLine.Write("K", season.HoldingId, season.KeeperId, season.UntilDay)));
        lines.AddRange(_lastThingByShire.OrderBy(entry => entry.Key).Select(entry => _saveLine.Write("T", entry.Key, entry.Value)));

        return lines;
    }

    public void Read(List<string> lines)
    {
        _quarrels.Clear();
        _nextId = 1;
        _lastTouchingThePlayer = null;
        _seasons.Clear();
        _lastThingByShire.Clear();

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
        else if (fields[0] == "K" && fields.Length >= 4)
        {
            Forfeit(new ForfeitSeason(fields[1], fields[2], _saveLine.Number(fields[3]) ?? 0f));
        }
        else if (fields[0] == "T" && fields.Length >= 3)
        {
            _lastThingByShire[fields[1]] = fields[2];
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
