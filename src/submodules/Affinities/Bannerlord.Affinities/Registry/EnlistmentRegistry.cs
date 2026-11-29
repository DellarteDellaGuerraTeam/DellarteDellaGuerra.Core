using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// Who is soldiering for whom. Line: HeroId|LordHeroId|LordClanId|SinceDay|LastAttendedDay|DaysServed.
/// </summary>
public sealed class EnlistmentRegistry : IEnlistmentRepository, ISavedState
{
    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, Enlistment> _enlistments = new();

    public EnlistmentRegistry(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesEnlistments";

    public Enlistment? Find(string heroId) =>
        _enlistments.TryGetValue(heroId, out Enlistment? enlistment) ? enlistment : null;

    public void Save(Enlistment enlistment) => _enlistments[enlistment.HeroId] = enlistment;

    public void Remove(string heroId) => _enlistments.Remove(heroId);

    public List<string> Write() =>
        _enlistments.Values
            .Select(enlistment => _saveLine.Write(
                enlistment.HeroId, enlistment.LordHeroId, enlistment.LordClanId,
                enlistment.SinceDay, enlistment.LastAttendedDay, enlistment.DaysServed))
            .ToList();

    public void Read(List<string> lines)
    {
        _enlistments.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);

            if (fields.Length < 6)
            {
                continue;
            }

            Save(new Enlistment(
                fields[0], fields[1], fields[2],
                _saveLine.Number(fields[3]) ?? 0f, _saveLine.Number(fields[4]) ?? 0f, _saveLine.Whole(fields[5])));
        }
    }
}
