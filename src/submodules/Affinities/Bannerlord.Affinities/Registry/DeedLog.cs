using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The deeds heroes are remembered for. Only the most recent ones are kept, so the log and the
/// save stay small. Line: HeroId|PatronId|Kind|Day.
/// </summary>
public sealed class DeedLog : IDeedLog, ISavedState
{
    private const int DeedsRemembered = 60;

    private readonly SaveLine _saveLine;
    private readonly List<Deed> _deeds = new();

    public DeedLog(SaveLine saveLine)
    {
        _saveLine = saveLine;
    }

    public string Key => "AffinitiesDeeds";

    public void Record(Deed deed)
    {
        _deeds.Add(deed);

        if (_deeds.Count > DeedsRemembered)
        {
            _deeds.RemoveAt(0);
        }
    }

    public IReadOnlyList<Deed> DeedsOf(string heroId) => _deeds.Where(deed => deed.HeroId == heroId).ToList();

    public List<string> Write() =>
        _deeds.Select(deed => _saveLine.Write(deed.HeroId, deed.PatronId, deed.Kind, deed.Day)).ToList();

    public void Read(List<string> lines)
    {
        _deeds.Clear();

        foreach (string line in lines)
        {
            string[] fields = _saveLine.Read(line);
            DeedKind? kind = fields.Length < 4 ? null : _saveLine.Enum<DeedKind>(fields[2]);

            if (kind is null)
            {
                continue;
            }

            _deeds.Add(new Deed(fields[0], fields[1], kind.Value, _saveLine.Number(fields[3]) ?? 0f));
        }
    }
}
