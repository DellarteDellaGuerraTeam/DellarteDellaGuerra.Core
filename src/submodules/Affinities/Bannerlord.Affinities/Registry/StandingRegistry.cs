using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>The gentry ladder in memory. Line: HeroId|Rank|SinceDay|DistraintFinedUntilDay.</summary>
public sealed class StandingRegistry : IStandingRepository, ISavedState
{
    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, GentryStanding> _standings = new();

    public StandingRegistry(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesStandings";

    public GentryStanding? Find(string heroId) =>
        _standings.TryGetValue(heroId, out GentryStanding? standing) ? standing : null;

    public IReadOnlyList<GentryStanding> GetAll() => _standings.Values.ToList();

    public void Save(GentryStanding standing) => _standings[standing.HeroId] = standing;

    public void Remove(string heroId) => _standings.Remove(heroId);

    public List<string> Write() =>
        _standings.Values
            .Select(standing => _saveLine.Write(
                standing.HeroId, standing.Rank, standing.SinceDay, standing.DistraintFinedUntilDay))
            .ToList();

    public void Read(List<string> lines)
    {
        _standings.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);
            Dignity? rank = fields.Length < 4 ? null : _saveLine.Enum<Dignity>(fields[1]);

            if (rank is null)
            {
                continue;
            }

            Save(new GentryStanding(
                fields[0], rank.Value, _saveLine.Number(fields[2]) ?? 0f, _saveLine.Number(fields[3])));
        }
    }
}
