using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Seen;

/// <summary>
/// The affinity lines of a house's page in the encyclopedia, and of the page of one of its
/// people: degree, lord, the houses it retains, its offices and how its lordship is spoken of.
/// The labels end in a colon, as the game's own lines there do.
/// </summary>
public sealed class HouseRecordWords
{
    private const int HousesNamed = 3;
    private const int OfficesNamed = 2;

    public IReadOnlyList<MapLine> ForHouse(HouseSeen house)
    {
        var lines = new List<MapLine> { new("Degree:", house.Degree.ToString()) };
        lines.AddRange(AffinityLines(house));

        return lines;
    }

    /// <summary>The head of the house carries its degree; anyone else of it is "of a knight's house".</summary>
    public IReadOnlyList<MapLine> ForPerson(HouseSeen house, bool isHead)
    {
        var lines = new List<MapLine>
        {
            isHead
                ? new MapLine("Degree:", house.Degree.ToString())
                : new MapLine("House:", house.HouseName + ", " + OfADegree(house.Degree))
        };
        lines.AddRange(AffinityLines(house));

        return lines;
    }

    private IEnumerable<MapLine> AffinityLines(HouseSeen house)
    {
        yield return new MapLine("Lord:", Lord(house));
        yield return new MapLine("Retains:", house.RetainerNames.Count == 0 ? "no house" : Listed(house.RetainerNames, HousesNamed));
        yield return new MapLine("Offices:", house.OfficeNames.Count == 0 ? "none" : Listed(house.OfficeNames, OfficesNamed));
        yield return new MapLine("Good lordship:", ReputeWords(house.Repute));
    }

    private static string Lord(HouseSeen house) =>
        house.LordName is not null ? "wears the badge of " + house.LordName :
        house.RulesARealm ? "rules the realm, wears no lord's livery" :
        "wears no lord's livery";

    /// <summary>Names as a sentence does, past the most named counted: "Percy, Neville, Grey and 2 more".</summary>
    private static string Listed(IReadOnlyList<string> names, int mostNamed)
    {
        List<string> named = names.Take(mostNamed).ToList();
        int rest = names.Count - named.Count;

        if (rest > 0)
        {
            return string.Join(", ", named) + " and " + rest + " more";
        }

        return named.Count == 1
            ? named[0]
            : string.Join(", ", named.Take(named.Count - 1)) + " and " + named[named.Count - 1];
    }

    private static string OfADegree(Dignity degree) =>
        (degree == Dignity.Esquire || degree == Dignity.Earl ? "an " : "a ")
        + degree.ToString().ToLowerInvariant() + "'s house";

    private static string ReputeWords(Repute repute) =>
        repute == Repute.Great ? "famed as a good lord" :
        repute == Repute.Good ? "well thought of" :
        repute == Repute.Middling ? "neither praised nor blamed" :
        repute == Repute.Poor ? "little trusted" :
        "thought a bad lord; men leave such a lord";
}
