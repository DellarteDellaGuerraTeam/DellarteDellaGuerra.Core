using Bannerlord.Affinities.Domain.Duties.Port;
using TaleWorlds.Core;

namespace Bannerlord.Affinities.Adapters;

/// <summary>The game's own chance, for the duties.</summary>
public sealed class RandomDutyDraw : IDutyDraw
{
    public int Below(int count) => count <= 1 ? 0 : MBRandom.RandomInt(count);
}
