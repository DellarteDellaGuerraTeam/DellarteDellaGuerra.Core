using System;
using Microsoft.Extensions.Logging;

namespace Bannerlord.Affinities.DI;

/// <summary>
/// Holds the module's service provider once the game has loaded it, for the public API factory and
/// the console commands, which the game creates outside the container.
/// </summary>
public static class AffinitiesRuntimeServices
{
    public static IServiceProvider? Current { get; private set; }

    /// <summary>The host's logger factory, when a host supplied one before the module loaded.</summary>
    public static ILoggerFactory? ExternalLoggerFactory { get; private set; }

    public static void Set(IServiceProvider serviceProvider)
    {
        Current = serviceProvider;
    }

    public static void SetExternalLoggerFactory(ILoggerFactory loggerFactory)
    {
        ExternalLoggerFactory = loggerFactory;
    }
}
