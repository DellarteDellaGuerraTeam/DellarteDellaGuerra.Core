using Bannerlord.ExpandedTemplate.API.HeroOutfits;
using DellarteDellaGuerra.Domain.SiegeOutfit;
using DellarteDellaGuerra.Integration.SiegeOutfit;
using DellarteDellaGuerra.Integration.Tutorials;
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

        // Transient: it holds a per-save flag, so each campaign needs its own instance.
        services.AddTransient<SiegeOutfitResetCampaignBehavior>();

        // Transient too: whether the tutorial has been seen is kept per save.
        services.AddTransient<SiegeOutfitTutorial>();
        services.AddTransient<SiegeOutfitTutorialCampaignBehavior>();
        services.AddSingleton<CampaignTutorialSystem>();
        return services;
    }
}
