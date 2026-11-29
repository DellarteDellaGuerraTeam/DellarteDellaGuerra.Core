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
        [InlineData(false)]
        [InlineData(true)]
        public void EveryServiceTheContainerRegistersCanBeBuiltFromWhatElseItRegisters(bool landOnlyMap)
        {
            // Composition reads nothing from the running game, so the whole graph can be validated
            // out of process. What the game decides is handed in: the logger's config path (null is
            // what the game itself passes when the file is missing) and which campaign map is run.
            IServiceCollection services = new DadgServiceContainer().Compose(loggerConfigPath: null, landOnlyMap);

            services.BuildServiceProvider(new ServiceProviderOptions
            {
                ValidateOnBuild = true,
                ValidateScopes = true
            });
        }
    }
}
