using System;
using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Spi;

/// <summary>
/// The houses that open a campaign as esquire's houses, as the host knows them. Until a host says
/// otherwise there are none, and every house without a title is a knight's house.
/// </summary>
public sealed class HostLesserGentry : ILesserGentry
{
    private ILesserGentry? _lesserGentry;

    public void Set(ILesserGentry lesserGentry) => _lesserGentry = lesserGentry;

    public IReadOnlyList<string> GetEsquireHouses() => _lesserGentry?.GetEsquireHouses() ?? Array.Empty<string>();
}
