using DellarteDellaGuerra.Integration.DI;
using Microsoft.Extensions.DependencyInjection;

namespace DellarteDellaGuerra.Integration.Tests.DI
{
    /// <summary>
    /// Guards the composition root against the one mistake it invites: adding a dependency to a
    /// service and forgetting to register it, which the game only reports as a crash on load.
    /// </summary>
    public class DadgServiceContainerTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void EveryServiceTheContainerRegistersCanBeBuiltFromWhatElseItRegisters(bool warSailsActive)
        {
            // Composition reads nothing from the running game, so the whole graph can be validated
            // out of process. The logger's config path and the War Sails check are the exceptions
            // and are handed in; null is what the game itself passes when the file is missing.
            IServiceCollection services = new DadgServiceContainer().Compose(loggerConfigPath: null, warSailsActive);

            services.BuildServiceProvider(new ServiceProviderOptions
            {
                ValidateOnBuild = true,
                ValidateScopes = true
            });
        }
    }
}
