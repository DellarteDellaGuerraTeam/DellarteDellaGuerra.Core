using System.Collections.Generic;
using System.Linq;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// Remembers which houses took the field on each side of every battle still under way. A beaten
/// lord is led away and his party broken up before the battle is closed, so by then the field
/// itself no longer shows that a house fought there. Nothing of it is saved: a battle under way
/// when a campaign is loaded is read from the field alone.
/// </summary>
public sealed class BattleRoll
{
    private readonly Dictionary<(object Battle, bool Attacking), HashSet<string>> _housesBySide = new();

    /// <summary>Writes down that the house took the field in the battle, with the attackers or with the defenders.</summary>
    public void Note(object battle, bool attacking, string clanId)
    {
        if (!_housesBySide.TryGetValue((battle, attacking), out HashSet<string>? houses))
        {
            houses = new HashSet<string>();
            _housesBySide[(battle, attacking)] = houses;
        }

        houses.Add(clanId);
    }

    /// <summary>The houses written down on that side of the battle; none for a battle nobody was noted in.</summary>
    public IReadOnlyList<string> HousesOn(object battle, bool attacking) =>
        _housesBySide.TryGetValue((battle, attacking), out HashSet<string>? houses)
            ? houses.ToList()
            : new List<string>();

    /// <summary>Forgets a battle that is over.</summary>
    public void Close(object battle)
    {
        _housesBySide.Remove((battle, true));
        _housesBySide.Remove((battle, false));
    }

    /// <summary>Forgets every battle, when a campaign is left for another.</summary>
    public void Clear()
    {
        _housesBySide.Clear();
    }
}
