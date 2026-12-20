namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>What must be done with a house's fealty before it can be given a barony.</summary>
public enum FealtyStep
{
    /// <summary>The house may hold the barony as it is.</summary>
    None,

    /// <summary>The house is sworn to the barony's realm first.</summary>
    SwearIn,

    /// <summary>The house cannot hold the barony without leaving its own realm, so it is not given.</summary>
    Refuse
}

/// <summary>
/// A baron holds of the realm his barony lies in. A landless man or a hired sword is sworn to that
/// realm before he is given the barony, but a grant never moves a house out of the realm it is
/// sworn to: its fiefs, and its throne if it rules, would go with it.
/// </summary>
public sealed class BaronFealty
{
    /// <summary>
    /// The step before the grant, for a house of the given realm, under mercenary service or not,
    /// given a barony whose seat stands in the given realm (null when it stands in none).
    /// </summary>
    public FealtyStep Before(string? clanRealmId, bool underMercenaryService, string? seatRealmId)
    {
        if (seatRealmId is null)
        {
            return FealtyStep.None;
        }

        if (clanRealmId is null || underMercenaryService)
        {
            return FealtyStep.SwearIn;
        }

        return clanRealmId == seatRealmId ? FealtyStep.None : FealtyStep.Refuse;
    }
}
