using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The bars on petitions laid by a turning-out for neglect, as they are saved. A save made before
/// there were bars loads with none.
/// Line: ClanId|OfficeId|PatronId|UntilDay.
/// </summary>
public sealed class PetitionBarRegistry : IPetitionBars, ISavedState
{
    private readonly SaveLine _saveLine;
    private readonly Dictionary<string, float> _untilByKey = new();

    public PetitionBarRegistry(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesPetitionBars";

    public float? BarredUntil(string clanId, string officeId, string patronId) =>
        _untilByKey.TryGetValue(KeyOf(clanId, officeId, patronId), out float until) ? until : null;

    public void Bar(string clanId, string officeId, string patronId, float untilDay) =>
        _untilByKey[KeyOf(clanId, officeId, patronId)] = untilDay;

    public void LiftBy(float day)
    {
        foreach (string key in _untilByKey.Where(pair => pair.Value <= day).Select(pair => pair.Key).ToList())
        {
            _untilByKey.Remove(key);
        }
    }

    public List<string> Write() =>
        _untilByKey.Select(pair => pair.Key + "|" + _saveLine.Write(pair.Value)).ToList();

    public void Read(List<string> lines)
    {
        _untilByKey.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);
            float? until = fields.Length >= 4 ? _saveLine.Number(fields[3]) : null;

            if (until is not null && fields[0].Length > 0 && fields[1].Length > 0 && fields[2].Length > 0)
            {
                Bar(fields[0], fields[1], fields[2], until.Value);
            }
        }
    }

    private string KeyOf(string clanId, string officeId, string patronId) => _saveLine.Write(clanId, officeId, patronId);
}
