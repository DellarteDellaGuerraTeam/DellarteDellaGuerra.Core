using System.Collections.Generic;
using System.Linq;

namespace Bannerlord.Affinities.Domain.Accounts;

/// <summary>
/// The day's accounts as last drawn up, one summed line per party and kind. The finance model
/// reads it on every gold calculation, so it only ever looks things up. The game's daily round
/// does not fall at midnight, so the book also keeps the day it was drawn up on: until the next
/// round it still shows that day's figures, even after the date has turned.
/// </summary>
public sealed class AccountBook
{
    private static readonly IReadOnlyList<AccountLine> NoLines = new AccountLine[0];

    private Dictionary<string, List<AccountLine>> _linesByPartyId = new();

    /// <summary>The day the book was last drawn up on, or nothing before the first drawing.</summary>
    public float? DrawnUpOn { get; private set; }

    public IReadOnlyList<AccountLine> LinesOf(string partyId) =>
        _linesByPartyId.TryGetValue(partyId, out List<AccountLine>? lines) ? lines : NoLines;

    public IReadOnlyCollection<string> Parties() => _linesByPartyId.Keys;

    public int NetOf(string partyId) => LinesOf(partyId).Sum(line => line.Amount);

    public void Replace(IEnumerable<AccountLine> lines, float? day = null)
    {
        DrawnUpOn = day;

        // Lines are summed first and dropped after, so two entries that cancel leave nothing behind.
        _linesByPartyId = lines
            .GroupBy(line => line.PartyId)
            .Select(party => party
                .GroupBy(line => line.Kind)
                .Select(kind => new AccountLine(party.Key, kind.Key, kind.Sum(line => line.Amount)))
                .Where(line => line.Amount != 0)
                .ToList())
            .Where(partyLines => partyLines.Count > 0)
            .ToDictionary(partyLines => partyLines[0].PartyId);
    }
}
