using System;

namespace Bannerlord.Affinities.Spi;

/// <summary>
/// Which villages are church land, as the host knows it. Until a host says otherwise, none is.
/// </summary>
public sealed class HostChurchLands
{
    private Func<string, bool>? _isChurchLand;

    public void Set(Func<string, bool> isChurchLand) => _isChurchLand = isChurchLand;

    public bool IsChurchLand(string villageId) => _isChurchLand is not null && _isChurchLand(villageId);
}
