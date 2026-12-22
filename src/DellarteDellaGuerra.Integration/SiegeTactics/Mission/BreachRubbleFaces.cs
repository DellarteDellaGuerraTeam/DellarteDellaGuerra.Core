using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeTactics.Mission;

/// <summary>
/// The navmesh face ids a breach enables when its wall falls: the rubble slope outside, the rubble
/// slope inside and the rubble across the gap. A man barred from these cannot path through that
/// breach. WallSegment keeps them private.
/// </summary>
public class BreachRubbleFaces
{
    private static readonly FieldInfo[] RubbleFields = new[]
        {
            "_overDebrisOutsideNavmeshID",
            "_overDebrisInsideNavmeshID",
            "_overDebrisGenericNavmeshID"
        }
        .Select(name => typeof(WallSegment).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!)
        .ToArray();

    private static readonly FieldInfo OutsideRubbleField = RubbleFields[0];

    private readonly Dictionary<WallSegment, IReadOnlyList<int>> _facesOfWall = new();

    public IReadOnlyList<int> Of(WallSegment wall)
    {
        if (!_facesOfWall.TryGetValue(wall, out var faces))
        {
            faces = RubbleFields.Select(field => (int)field.GetValue(wall)).ToList();
            _facesOfWall[wall] = faces;
        }

        return faces;
    }

    // The rubble slope outside the wall alone: a man barred from it cannot step out of the castle
    // through that breach.
    public int OutsideOf(WallSegment wall)
    {
        return (int)OutsideRubbleField.GetValue(wall);
    }
}
