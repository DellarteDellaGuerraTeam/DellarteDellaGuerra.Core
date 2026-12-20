using System.Collections.Generic;

namespace Bannerlord.Affinities.Seen;

/// <summary>
/// The affinity lines under a lord's party on the map, three at most: whose badge he wears (or how
/// many houses wear his), his greatest office, and how he stands to the player.
/// </summary>
public sealed class PartyLinesWords
{
    public IReadOnlyList<MapLine> Lines(HouseFacts house)
    {
        var lines = new List<MapLine>();

        if (house.LordName is not null)
        {
            lines.Add(new MapLine("Livery", "wears the badge of " + house.LordName));
        }
        else if (house.RetainerNames.Count > 0)
        {
            lines.Add(new MapLine("Livery", "retains " + Houses(house.RetainerNames.Count)));
        }

        if (house.OfficeNames.Count > 0)
        {
            int more = house.OfficeNames.Count - 1;
            lines.Add(new MapLine("Office", house.OfficeNames[0] + (more > 0 ? " +" + more + " more" : "")));
        }

        string? circle = CircleWords(house.Circle);

        if (circle is not null)
        {
            lines.Add(new MapLine("", circle));
        }

        return lines;
    }

    private static string Houses(int count) => count == 1 ? "1 house" : count + " houses";

    private static string? CircleWords(Circle circle) =>
        circle == Circle.YourLord ? "Your lord" :
        circle == Circle.YourRetainer ? "Your retainer" :
        circle == Circle.OfYourAffinity ? "Of your affinity" :
        null;
}
