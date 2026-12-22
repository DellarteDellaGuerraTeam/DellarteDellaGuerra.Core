using System.Linq;
using DellarteDellaGuerra.Domain.SiegeOutfit;

namespace DellarteDellaGuerra.Domain.Tests.SiegeOutfit;

public class SiegeOutfitRoutesTests
{
    private readonly SiegeOutfitRoutes _siegeOutfitRoutes = new();

    [Theory]
    [InlineData(MissionType.Siege)]
    [InlineData(MissionType.SallyOutBesiegers)]
    [InlineData(MissionType.HideoutAttack)]
    public void HeroesFightOnFootInTheSiegeOutfitFilledFromTheBattleSet(MissionType missionType)
    {
        HeroOutfitRoute route = Find(missionType);

        Assert.Equal(Outfit.Stealth, route.Outfit);
        Assert.Equal(Outfit.Battle, route.FillEmptyGroupsFrom);
    }

    [Fact]
    public void SettlementStealthUsesThePlainCivilianSet()
    {
        HeroOutfitRoute route = Find(MissionType.SettlementStealth);

        Assert.Equal(Outfit.Civilian, route.Outfit);
        Assert.Null(route.FillEmptyGroupsFrom);
    }

    [Theory]
    [InlineData(MissionType.FieldBattle)]
    [InlineData(MissionType.SallyOutBesieged)]
    public void MountedFightsKeepTheGamesBattleSet(MissionType missionType)
    {
        Assert.DoesNotContain(_siegeOutfitRoutes.List(), route => route.MissionType == missionType);
    }

    [Fact]
    public void EachMissionTypeHasAtMostOneRoute()
    {
        var missionTypes = _siegeOutfitRoutes.List().Select(route => route.MissionType).ToList();

        Assert.Equal(missionTypes.Count, missionTypes.Distinct().Count());
    }

    private HeroOutfitRoute Find(MissionType missionType) =>
        _siegeOutfitRoutes.List().Single(route => route.MissionType == missionType);
}
