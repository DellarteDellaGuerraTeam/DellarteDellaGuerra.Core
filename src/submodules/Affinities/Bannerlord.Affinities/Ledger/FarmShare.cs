using System.Collections.Generic;

namespace Bannerlord.Affinities.Ledger;

/// <summary>The farm the player pays in one shire: to whom, and on which of his places, all by name.</summary>
public sealed record FarmShare(string ShireName, string GovernorName, IReadOnlyList<string> PlaceNames);
