using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// The part of the Shires page that tells the player what farm he pays: one row for each shire
/// whose towns or villages he holds and whose governor is someone else. It reads the shires and
/// the names from the running campaign; the words are <see cref="ShireFarmWords"/>.
/// </summary>
public sealed class ShireFarmSection
{
    private readonly ShireMap _shireMap;
    private readonly FarmOwed _farmOwed;
    private readonly ShireFarmWords _shireFarmWords;
    private readonly Names _names;

    public ShireFarmSection(ShireMap shireMap, FarmOwed farmOwed, ShireFarmWords shireFarmWords, Names names)
    {
        _shireMap = shireMap;
        _farmOwed = farmOwed;
        _shireFarmWords = shireFarmWords;
        _names = names;
    }

    public IReadOnlyList<LedgerRow> Rows(string clanId)
    {
        var shares = new List<FarmShare>();

        foreach (Shire shire in _shireMap.All().OrderBy(shire => shire.Name, System.StringComparer.Ordinal))
        {
            IReadOnlyList<string> owing = _farmOwed.SettlementsOf(shire, clanId);

            if (owing.Count > 0)
            {
                shares.Add(new FarmShare(
                    shire.Name, _names.Patron(_shireMap.GovernorOf(shire)), owing.Select(_names.Settlement).ToList()));
            }
        }

        return _shireFarmWords.Rows(shares);
    }
}
