using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.EstatesTests;

public sealed class WhyNoRentTests
{
    private readonly Rig _rig = ManorScene.Create();
    private readonly Manor _manor = ManorScene.Lesser("m1", ManorScene.Holder);

    [Fact]
    public void WhyNoRent_IsNull_WhenTheLordOfTheVillagePaysTheRent()
    {
        Assert.Null(_rig.EstateIncome.WhyNoRent(_manor));
    }

    [Fact]
    public void WhyNoRent_IsRavaged_WhenTheVillageIsRavaged()
    {
        _rig.World.RavagedVillages.Add(ManorScene.Village);

        Assert.Equal(RentBar.Ravaged, _rig.EstateIncome.WhyNoRent(_manor));
    }

    [Fact]
    public void WhyNoRent_IsAtWarWithLord_WhenTheHolderIsAtWarWithTheLordOfTheVillage()
    {
        _rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        Assert.Equal(RentBar.AtWarWithLord, _rig.EstateIncome.WhyNoRent(_manor));
    }

    [Fact]
    public void WhyNoRent_IsNoLord_WhenTheVillageHasNoLord()
    {
        _rig.World.LordBySettlement.Remove(ManorScene.Village);

        Assert.Equal(RentBar.NoLord, _rig.EstateIncome.WhyNoRent(_manor));
    }

    [Fact]
    public void WhyNoRent_IsNull_ForAManorInTheHoldersOwnVillage()
    {
        Assert.Null(_rig.EstateIncome.WhyNoRent(ManorScene.Lesser("m2", ManorScene.Lord)));
    }

    [Fact]
    public void WhyNoRent_IsRavaged_BeforeTheWarWithTheLord()
    {
        _rig.World.RavagedVillages.Add(ManorScene.Village);
        _rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        Assert.Equal(RentBar.Ravaged, _rig.EstateIncome.WhyNoRent(_manor));
    }
}
