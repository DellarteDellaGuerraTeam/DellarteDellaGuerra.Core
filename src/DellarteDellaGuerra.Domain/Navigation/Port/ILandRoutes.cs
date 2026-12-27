namespace DellarteDellaGuerra.Domain.Navigation.Port
{
    /// <summary>
    /// What the campaign map's baked distance cache knows about going by land: which settlement
    /// entrance each navigation face is closest to, and whether two entrances are joined by land.
    /// </summary>
    public interface ILandRoutes
    {
        /// <summary>The id of the settlement whose land entrance the face goes by, or null when it has none.</summary>
        string? FindClosestEntrance(int face);

        bool HasWayByLand(string fromSettlementId, string toSettlementId);
    }
}
