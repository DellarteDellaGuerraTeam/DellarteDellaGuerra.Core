using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Patronage.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The promises patrons have made. Line: Id|PatronClanId|HeroId|ClanId|TitleId|WarId|MadeDay|Status.
/// </summary>
public sealed class PromiseRegistry : IPromiseRepository, ISavedState
{
    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, Promise> _promises = new();

    public PromiseRegistry(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesPromises";

    public IReadOnlyList<Promise> GetAll() => _promises.Values.ToList();

    public void Save(Promise promise) => _promises[promise.Id] = promise;

    public List<string> Write() =>
        _promises.Values
            .Select(promise => _saveLine.Write(
                promise.Id, promise.PatronClanId, promise.HeroId, promise.ClanId,
                promise.TitleId, promise.WarId, promise.MadeDay, promise.Status))
            .ToList();

    public void Read(List<string> lines)
    {
        _promises.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);
            PromiseStatus? status = fields.Length < 8 ? null : _saveLine.Enum<PromiseStatus>(fields[7]);

            if (status is null)
            {
                continue;
            }

            Save(new Promise(
                fields[0], fields[1], fields[2], fields[3], fields[4], fields[5],
                _saveLine.Number(fields[6]) ?? 0f, status.Value));
        }
    }
}
