using System;
using Bannerlord.ExpandedTemplate.API;
using DellarteDellaGuerra.Domain.SiegeOutfit;
using ApiMissionType = Bannerlord.ExpandedTemplate.API.HeroOutfits.MissionType;
using ApiOutfit = Bannerlord.ExpandedTemplate.API.HeroOutfits.Outfit;

namespace DellarteDellaGuerra.Integration.ExpandedTemplateApi.SiegeOutfit;

/// <summary>
/// Hands DADG's hero outfit routes to the Expanded Template, which dresses the heroes.
/// </summary>
public sealed class SiegeOutfitRouteAdapter
{
    private readonly SiegeOutfitRoutes _siegeOutfitRoutes;

    public SiegeOutfitRouteAdapter(SiegeOutfitRoutes siegeOutfitRoutes)
    {
        _siegeOutfitRoutes = siegeOutfitRoutes;
    }

    public void AddTo(BannerlordExpandedTemplateApi api)
    {
        foreach (HeroOutfitRoute route in _siegeOutfitRoutes.List())
        {
            ApiOutfit? fillEmptyGroupsFrom = route.FillEmptyGroupsFrom == null ? null : Map(route.FillEmptyGroupsFrom.Value);
            api.UseHeroOutfit(Map(route.MissionType), Map(route.Outfit), fillEmptyGroupsFrom);
        }
    }

    private static ApiMissionType Map(MissionType missionType) => missionType switch
    {
        MissionType.FieldBattle => ApiMissionType.FieldBattle,
        MissionType.Siege => ApiMissionType.Siege,
        MissionType.SallyOutBesieged => ApiMissionType.SallyOutBesieged,
        MissionType.SallyOutBesiegers => ApiMissionType.SallyOutBesiegers,
        MissionType.HideoutAttack => ApiMissionType.HideoutAttack,
        MissionType.SettlementStealth => ApiMissionType.SettlementStealth,
        _ => throw new ArgumentOutOfRangeException(nameof(missionType), missionType, null)
    };

    private static ApiOutfit Map(Outfit outfit) => outfit switch
    {
        Outfit.Battle => ApiOutfit.Battle,
        Outfit.Civilian => ApiOutfit.Civilian,
        Outfit.Stealth => ApiOutfit.Stealth,
        _ => throw new ArgumentOutOfRangeException(nameof(outfit), outfit, null)
    };
}
