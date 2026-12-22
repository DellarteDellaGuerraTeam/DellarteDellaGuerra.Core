using Bannerlord.ExpandedTemplate.API.HeroOutfits;
using DellarteDellaGuerra.Integration.UI.Inventory;
using Harmony.DependencyInjection.Patches;
using Microsoft.Extensions.DependencyInjection;

namespace DellarteDellaGuerra.Integration.DI;

public static class SiegeOutfitServiceContainer
{
    /// <summary>
    /// Registers the siege outfit's inventory preview. <paramref name="heroOutfitPreview" /> comes from the Expanded
    /// Template API, which SubModule sets up before this container is built.
    /// </summary>
    public static IServiceCollection AddDadgSiegeOutfit(this IServiceCollection services,
        HeroOutfitPreview heroOutfitPreview)
    {
        services.AddSingleton(heroOutfitPreview);
        services.AddSingleton<SiegeOutfitPreview>();
        services.AddSingleton<IPatch, SiegeOutfitPreviewAfterCharacterUpdatePatch>();
        services.AddSingleton<IPatch, SiegeOutfitPreviewAfterRefreshPatch>();
        return services;
    }
}
