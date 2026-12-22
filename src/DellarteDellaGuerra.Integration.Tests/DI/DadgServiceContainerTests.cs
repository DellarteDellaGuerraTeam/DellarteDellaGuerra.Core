using Bannerlord.ExpandedTemplate.API.HeroOutfits;
using Bannerlord.ExpandedTemplate.Domain.HeroOutfits;
using Bannerlord.ExpandedTemplate.Integration.HeroOutfits;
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
            // SubModule gets the hero outfit preview from the Expanded Template API. Its parts need no game either.
            var heroOutfitPreview = new HeroOutfitPreview(
                new FightingOutfitComposer(new HeroOutfitRoutes(), new OutfitPlanner(), new HeroEquipmentSets()),
                new HeroOutfitRouteMapper());

            IServiceCollection services =
                new DadgServiceContainer(heroOutfitPreview).Compose(loggerConfigPath: null, warSailsActive);

            services.BuildServiceProvider(new ServiceProviderOptions
            {
                ValidateOnBuild = true,
                ValidateScopes = true
            });
        }
    }
}
