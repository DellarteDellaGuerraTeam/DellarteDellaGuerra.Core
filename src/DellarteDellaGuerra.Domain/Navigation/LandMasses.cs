using DellarteDellaGuerra.Domain.Navigation.Port;

namespace DellarteDellaGuerra.Domain.Navigation
{
    /// <summary>
    /// Tells when two faces of the map lie on land masses that no way by land joins: each face goes by
    /// its closest settlement entrance, and the two entrances have no way by land between them.
    /// </summary>
    /// <remarks>
    /// For a face with no entrance to go by (the sea, an islet without a settlement) nothing is known,
    /// and the faces are not said to be apart. Asked from the game's parallel party ticks.
    /// </remarks>
    public sealed class LandMasses
    {
        private readonly ILandRoutes _landRoutes;

        public LandMasses(ILandRoutes landRoutes)
        {
            _landRoutes = landRoutes;
        }

        public bool AreApart(int fromFace, int toFace)
        {
            string? fromEntrance = _landRoutes.FindClosestEntrance(fromFace);
            string? toEntrance = _landRoutes.FindClosestEntrance(toFace);

            if (fromEntrance is null || toEntrance is null || fromEntrance == toEntrance)
            {
                return false;
            }

            return !_landRoutes.HasWayByLand(fromEntrance, toEntrance);
        }
    }
}
