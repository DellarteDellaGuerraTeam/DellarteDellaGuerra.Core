using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Talk.Port;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// The rumours the player has been told, by serial, remembered with the campaign. Only those still
/// in the talk of the shire are saved: a forgotten rumour cannot be told again anyway.
/// Line: Serial.
/// </summary>
public sealed class HeardRumours : IHeardRumours, ISavedState
{
    private readonly SaveLine _saveLine;
    private readonly IRumourLog _rumourLog;
    private readonly HashSet<int> _heard = new();

    public HeardRumours(SaveLine saveLine, IRumourLog rumourLog)
    {
        _saveLine = saveLine;
        _rumourLog = rumourLog;
    }

    public string Key => "AffinitiesRumoursHeard";

    public bool HasHeard(int serial) => _heard.Contains(serial);

    public void Hear(int serial) => _heard.Add(serial);

    public List<string> Write()
    {
        var remembered = new HashSet<int>(_rumourLog.All().Select(rumour => rumour.Serial));

        return _heard.Where(remembered.Contains).OrderBy(serial => serial).Select(serial => _saveLine.Write(serial)).ToList();
    }

    public void Read(List<string> lines)
    {
        _heard.Clear();

        foreach (string line in lines)
        {
            int serial = _saveLine.Whole(line);

            if (serial > 0)
            {
                _heard.Add(serial);
            }
        }
    }
}
