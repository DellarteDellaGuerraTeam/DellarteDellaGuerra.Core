using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The deeds heroes are remembered for. A deed is kept for as long as any rule looks back for it:
/// the longer of the days in which a battle won earns a dubbing and the days between two
/// offerings a see takes notice of, as the rules have them. Older deeds are forgotten when a new
/// one is recorded, so the log and the save stay small however busy the days are.
/// Line: HeroId|PatronId|Kind|Day.
/// </summary>
public sealed class DeedLog : IDeedLog, ISavedState
{
    private readonly SaveLine _saveLine;
    private readonly StandingRules _standingRules;
    private readonly ServiceRules _serviceRules;
    private readonly List<Deed> _deeds = new();

    public DeedLog(SaveLine saveLine, StandingRules standingRules, ServiceRules serviceRules)
    {
        _saveLine = saveLine;
        _standingRules = standingRules;
        _serviceRules = serviceRules;
    }

    public string Key => "AffinitiesDeeds";

    /// <summary>How many days a deed is remembered: the longest any rule looks back.</summary>
    public float DaysRemembered =>
        Math.Max(_standingRules.DubbingBattleWindowDays, _serviceRules.OfferingIntervalDays);

    public void Record(Deed deed)
    {
        _deeds.Add(deed);
        _deeds.RemoveAll(old => old.Day < deed.Day - DaysRemembered);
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
