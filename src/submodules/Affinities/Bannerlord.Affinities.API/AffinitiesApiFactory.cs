using Bannerlord.Affinities.DI;
using Microsoft.Extensions.Logging;

namespace Bannerlord.Affinities.Api;

public static class AffinitiesApiFactory
{
    /// <summary>
    /// Creates the affinities API. Pass a logger factory to have the module log through the host's
    /// logger; that only takes effect when this is called before the module itself loads, so list
    /// the host's SubModule before <c>Bannerlord.Affinities</c> and call this as the host loads.
    /// </summary>
    public static IAffinitiesApi Create(ILoggerFactory? loggerFactory = null)
    {
        if (loggerFactory is not null)
        {
            AffinitiesRuntimeServices.SetExternalLoggerFactory(loggerFactory);
        }

        return new AffinitiesApi(() => AffinitiesRuntimeServices.Current);
    }
}
