using System.Collections.Generic;

namespace Bannerlord.Affinities.Seen;

/// <summary>
/// The affinity lines under a town, castle or village on the map: its shire and who governs it,
/// the sheriff of the shire, the steward, constable or bailiff of the place, and a village's manors.
/// </summary>
public sealed class SeatLinesWords
{
    public IReadOnlyList<MapLine> Lines(SeatFacts seat)
    {
        var lines = new List<MapLine>
        {
            new("Shire", seat.ShireName + " (" + seat.Government + ")"),
            new("Governed by", seat.GovernorName ?? "nobody")
        };

        if (seat.Sheriff is not null)
        {
            lines.Add(new MapLine("Sheriff", Holder(seat.Sheriff)));
        }

        if (seat.PlaceOfficer is not null)
        {
            lines.Add(new MapLine(seat.PlaceOfficer.Kind.ToString(), Holder(seat.PlaceOfficer)));
        }

        if (seat.Manors is not null)
        {
            lines.Add(new MapLine("Manors", Manors(seat.Manors)));
        }

        return lines;
    }

    private static string Holder(OfficeHeld office) =>
        office.HeldByYou ? "you" : office.HolderName ?? "vacant";

    private static string Manors(ManorsHeld manors)
    {
        string count = manors.Count == 1 ? "1 manor" : manors.Count + " manors";

        if (manors.IsChurchLand)
        {
            return count + ", church land";
        }

        return manors.HeldOfTheLord == 0
            ? count + ", all in the lord's hand"
            : count + ", " + manors.HeldOfTheLord + " held of the lord, most by " + manors.MostHeldBy;
    }
}
