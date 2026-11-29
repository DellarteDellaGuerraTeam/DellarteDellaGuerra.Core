using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;

namespace Bannerlord.Affinities.Spi;

/// <summary>
/// The shires, from the host when it supplies them and otherwise worked out from the game's own
/// fiefs.
/// </summary>
public sealed class HostShires : IShireProvider
{
    private readonly FiefShireProvider _fiefShireProvider;
    private IShireProvider? _shireProvider;

    public HostShires(FiefShireProvider fiefShireProvider)
    {
        _fiefShireProvider = fiefShireProvider;
    }

    public void Set(IShireProvider shireProvider) => _shireProvider = shireProvider;

    public IReadOnlyList<Shire> GetShires() => (_shireProvider ?? _fiefShireProvider).GetShires();
}
