using System.Collections.Generic;

namespace Bannerlord.Affinities.Ledger;

/// <summary>One page of the player's ledger, written out afresh each time it is read.</summary>
public interface ILedgerPage
{
    string Name { get; }

    IReadOnlyList<LedgerRow> Rows();
}
