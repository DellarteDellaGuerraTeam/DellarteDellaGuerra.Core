using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// How the Shires page tells the player what farm he pays: as lord of which places, to whom, and
/// how much of their taxes. At most three places are named; the rest are counted.
/// </summary>
public sealed class ShireFarmWords
{
    private const int PlacesNamed = 3;

    private readonly PowerRules _powerRules;

    public ShireFarmWords(PowerRules powerRules)
    {
        _powerRules = powerRules;
    }

    /// <summary>A heading and a row for each share, in the order given; nothing when there is none.</summary>
    public IReadOnlyList<LedgerRow> Rows(IReadOnlyList<FarmShare> shares)
    {
        var rows = new List<LedgerRow>();

        if (shares.Count == 0)
        {
            return rows;
        }

        rows.Add(LedgerRow.Heading("The farm you pay"));
        rows.AddRange(shares.Select(share => new LedgerRow(share.ShireName, For(share.GovernorName, share.PlaceNames))));

        return rows;
    }

    public string For(string governorName, IReadOnlyList<string> placeNames)
    {
        int percent = (int)(_powerRules.FarmRate * 100f + 0.5f);

        return "As lord of " + Places(placeNames) + " you pay " + governorName + " the farm of the shire: "
               + percent + " in the 100 of " + (placeNames.Count == 1 ? "its" : "their") + " taxes.";
    }

    private static string Places(IReadOnlyList<string> placeNames)
    {
        List<string> named = placeNames.Take(PlacesNamed).ToList();
        int rest = placeNames.Count - named.Count;

        if (rest > 0)
        {
            return string.Join(", ", named) + " and " + rest + " more";
        }

        return named.Count <= 1
            ? string.Join("", named)
            : string.Join(", ", named.Take(named.Count - 1)) + " and " + named[named.Count - 1];
    }
}
