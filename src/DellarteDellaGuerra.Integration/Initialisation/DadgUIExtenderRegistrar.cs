using System;
using System.Linq;
using Bannerlord.UIExtenderEx;

namespace DellarteDellaGuerra.Integration.Initialisation;

/// <summary>
/// Owns the UIExtender instances for the Integration assembly. Registration is assembly-wide,
/// so every prefab extension and mixin is enabled here; optional features disable their own
/// extensions afterwards. Mixins marked <see cref="IGameTimeMixin"/> are held back until a game
/// has finished initialising.
/// </summary>
public class DadgUIExtenderRegistrar
{
    private const string UiExtenderModuleName = "DellarteDellaGuerra.Core";
    private const string GameTimeUiExtenderModuleName = "DellarteDellaGuerra.Core.GameTime";

    private readonly UIExtender _uiExtender = UIExtender.Create(UiExtenderModuleName);
    private readonly UIExtender _gameTimeUiExtender = UIExtender.Create(GameTimeUiExtenderModuleName);

    private bool _gameTimeMixinsRegistered;

    public void RegisterAndEnable()
    {
        _uiExtender.Register(typeof(DadgUIExtenderRegistrar).Assembly.GetTypes().Where(type => !IsGameTimeMixin(type)));
        _uiExtender.Enable();
    }

    /// <summary>
    /// Registers the held-back mixins, once per process. Call it only after a game has finished
    /// initialising, when the game's texts are loaded.
    /// </summary>
    public void RegisterGameTimeMixins()
    {
        if (_gameTimeMixinsRegistered)
        {
            return;
        }

        _gameTimeMixinsRegistered = true;
        _gameTimeUiExtender.Register(typeof(DadgUIExtenderRegistrar).Assembly.GetTypes().Where(IsGameTimeMixin));
        _gameTimeUiExtender.Enable();
    }

    public void Disable(Type extensionType)
    {
        _uiExtender.Disable(extensionType);
    }

    private static bool IsGameTimeMixin(Type type) => typeof(IGameTimeMixin).IsAssignableFrom(type) && !type.IsInterface;
}
