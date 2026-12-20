using Bannerlord.Affinities.Domain.Quarrels.Port;
using TaleWorlds.Core;

namespace Bannerlord.Affinities.Adapters;

/// <summary>The game's own chance, for the quarrels.</summary>
public sealed class RandomQuarrelDraw : IQuarrelDraw
{
    public int Below(int count) => count <= 1 ? 0 : MBRandom.RandomInt(count);
}
