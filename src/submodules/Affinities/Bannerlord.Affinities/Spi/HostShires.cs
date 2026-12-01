using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;

namespace Bannerlord.Affinities.Spi;

/// <summary>
/// The shires, from the host when it supplies them and otherwise worked out from the game's own
/// fiefs. A host that keeps its drawing between askings says so by being a drawing too, and is
/// told to forget it with the rest. A host that can say whether its drawing is all the map yields
/// is asked; one that cannot is taken at its word, as the game's own fiefs are.
/// </summary>
public sealed class HostShires : IShireProvider, IShireDrawing, IShireAuthority
{
    private readonly FiefShireProvider _fiefShireProvider;
    private IShireProvider? _shireProvider;

    public HostShires(FiefShireProvider fiefShireProvider)
    {
        _fiefShireProvider = fiefShireProvider;
    }

    public void Set(IShireProvider shireProvider) => _shireProvider = shireProvider;

    public IReadOnlyList<Shire> GetShires() => (_shireProvider ?? _fiefShireProvider).GetShires();

    public bool IsAuthoritative() => (_shireProvider as IShireAuthority)?.IsAuthoritative() ?? true;

    public void Forget()
    {
        _fiefShireProvider.Forget();
        (_shireProvider as IShireDrawing)?.Forget();
    }
}
