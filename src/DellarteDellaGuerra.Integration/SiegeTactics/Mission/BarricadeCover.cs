using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.SiegeTactics;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// The scene's siege cover (barricades, pavises, gabions) and the places behind it where a ladder
/// lane's waiting men take cover (BarricadeCoverRule). The castle's own street barricades lie inside
/// the walls and are left out by the rule.
/// </summary>
public class BarricadeCover
{
    // Siege pieces only: a village wattle fence comes to the knee.
    private static readonly string[] CoverNames = { "barricade", "pavise", "gabion", "siege_wattlefence" };

    // Pieces stand side by side, and the places past one end of a piece fall on its neighbour's.
    private const float ClosestPlacesMetres = 0.8f;

    private readonly BarricadeCoverRule _barricadeCoverRule = new();
    private readonly WaitingStanceRule _waitingStanceRule = new();
    private List<(Vec3 Centre, List<Vec2> Corners)>? _barricades;

    /// <summary>
    /// The places behind every barricade sheltering the lane whose men wait at
    /// <paramref name="waitingSpot"/> for the ladders at <paramref name="ladders"/>: each with its rank
    /// back from the barricade and the way its man faces, over the barricade to the ladders.
    /// </summary>
    public List<(Vec3 Position, int Rank, Vec2 Facing)> PlacesFor(Vec2 waitingSpot, Vec2 ladders, IReadOnlyList<Vec2> otherWaitingSpots)
    {
        var places = new List<(Vec3 Position, int Rank, Vec2 Facing)>();

        foreach (var (centre, corners) in Barricades())
        {
            var metresToOther = otherWaitingSpots.Count == 0 ? float.MaxValue : otherWaitingSpots.Min(spot => spot.Distance(centre.AsVec2));

            if (!_barricadeCoverRule.IsCoverFor((centre.x, centre.y), (waitingSpot.x, waitingSpot.y), (ladders.x, ladders.y), metresToOther))
            {
                continue;
            }

            var toward = (ladders - centre.AsVec2).Normalized();
            var right = new Vec2(toward.y, -toward.x);
            var across = corners.Select(corner => (corner - centre.AsVec2).DotProduct(right)).ToList();
            var width = across.Max() - across.Min();
            var (facingX, facingY) = _waitingStanceRule.Facing((centre.x, centre.y), (ladders.x, ladders.y));
            var facing = new Vec2(facingX, facingY);
            var behind = _barricadeCoverRule.Places((centre.x, centre.y), (ladders.x, ladders.y), width)
                .Select(place => (Position: new Vec3(place.X, place.Y, centre.z), Rank: place.Arc, Facing: facing))
                .Where(place => places.All(taken => taken.Position.AsVec2.Distance(place.Position.AsVec2) >= ClosestPlacesMetres));
            places.AddRange(behind.ToList());
        }

        return places;
    }

    private List<(Vec3 Centre, List<Vec2> Corners)> Barricades()
    {
        if (_barricades != null)
        {
            return _barricades;
        }

        var entities = new List<GameEntity>();
        TaleWorlds.MountAndBlade.Mission.Current.Scene.GetEntities(ref entities);
        _barricades = entities.SelectMany(CoverPieces)
            .GroupBy(entity => entity.Pointer)
            .Select(same => same.First())
            .Select(Footprint)
            .ToList();

        return _barricades;
    }

    // Only siege_barricade_c counted at first: Caister's lanes filled their 80 and 64 places behind
    // its few barricades and left 170 men each standing in the open beside rows of pavises. A piece
    // of cover is any barricade, pavise, gabion or siege wattle fence with a body; a pavise group
    // (dadg_siege_pavise_mix_*) is searched for its pieces, and a piece's own parts are not.
    private static IEnumerable<GameEntity> CoverPieces(GameEntity entity)
    {
        if (IsCoverPiece(entity))
        {
            yield return entity;
            yield break;
        }

        foreach (var piece in entity.GetChildren().SelectMany(CoverPieces))
        {
            yield return piece;
        }
    }

    private static bool IsCoverPiece(GameEntity entity)
    {
        var name = entity.Name;
        var isCoverName = CoverNames.Any(name.Contains) && !name.Contains("_mix_");

        return isCoverName && entity.GetBodyShape() != null;
    }


    // Its centre and the four corners of its box on the ground.
    private static (Vec3 Centre, List<Vec2> Corners) Footprint(GameEntity barricade)
    {
        var frame = barricade.GetGlobalFrame();
        var min = barricade.GetBoundingBoxMin();
        var max = barricade.GetBoundingBoxMax();
        var corners = new[] { new Vec3(min.x, min.y), new Vec3(max.x, min.y), new Vec3(max.x, max.y), new Vec3(min.x, max.y) }
            .Select(corner => frame.TransformToParent(corner).AsVec2)
            .ToList();
        var centre = frame.TransformToParent((min + max) * 0.5f);

        return (centre, corners);
    }
}
