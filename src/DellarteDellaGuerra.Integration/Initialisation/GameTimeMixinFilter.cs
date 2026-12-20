using System;

namespace DellarteDellaGuerra.Integration.Initialisation;

/// <summary>Tells the types that must wait for a game from those registered while the module loads.</summary>
public sealed class GameTimeMixinFilter
{
    /// <summary>Whether the type is a mixin marked <see cref="IGameTimeMixin"/>, to be registered only once a game has initialised.</summary>
    public bool HoldsBack(Type type) => typeof(IGameTimeMixin).IsAssignableFrom(type) && !type.IsInterface;
}
