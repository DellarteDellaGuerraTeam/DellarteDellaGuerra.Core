using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// The centres of the navmesh faces of each face group of a scene, read once.
/// </summary>
public class LadderFaceCentres
{
    private readonly Dictionary<int, List<(float X, float Y, float Z)>> _centres = new();

    public LadderFaceCentres(TaleWorlds.Engine.Scene scene)
    {
        var count = scene.GetNavMeshFaceCount();

        for (var face = 0; face < count; face++)
        {
            var group = scene.GetNavMeshPathFaceRecord(face).FaceGroupIndex;
            var centre = Vec3.Zero;
            scene.GetNavMeshCenterPosition(face, ref centre);

            if (!_centres.TryGetValue(group, out var centres))
            {
                centres = new List<(float X, float Y, float Z)>();
                _centres[group] = centres;
            }

            centres.Add((centre.x, centre.y, centre.z));
        }
    }

    public IReadOnlyList<(float X, float Y, float Z)> Of(int faceGroup)
    {
        return _centres.TryGetValue(faceGroup, out var centres) ? centres : new List<(float X, float Y, float Z)>();
    }
}
