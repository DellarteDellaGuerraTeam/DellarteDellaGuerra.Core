using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.EstatesTests;

public sealed class ReviewManorsHouseGoneTests
{
    private readonly Rig _rig = ManorScene.Create();

    [Fact]
    public void Execute_ReturnsTheManorToTheLordOfTheVillage_WhenItsHoldersHouseIsNoMore()
    {
        _rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { HostileSinceDay = 3f });
        _rig.World.FallenHouses.Add(ManorScene.Holder);

        _rig.ReviewManors.Execute(10f);

        Manor manor = _rig.Manors.Find("m1")!;
        Assert.Equal(ManorScene.Lord, manor.HolderClanId);
        Assert.Equal(ManorStatus.Held, manor.Status);
        Assert.Null(manor.HostileSinceDay);
    }

    [Theory]
    [InlineData(ManorStatus.InLivery)]
    [InlineData(ManorStatus.InWardship)]
    public void Execute_ReturnsAManorInTheLordsHandsToHimOutright_WhenItsHoldersHouseIsNoMore(ManorStatus status)
    {
        _rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { Status = status, GuardianClanId = ManorScene.Lord });
        _rig.World.FallenHouses.Add(ManorScene.Holder);

        _rig.ReviewManors.Execute(10f);

        Manor manor = _rig.Manors.Find("m1")!;
        Assert.Equal((ManorScene.Lord, ManorStatus.Held), (manor.HolderClanId, manor.Status));
        Assert.Null(manor.GuardianClanId);
    }

    [Fact]
    public void Execute_DoesNotCountAManorOfAHouseThatIsNoMoreAsForfeit()
    {
        _rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder));
        _rig.World.FallenHouses.Add(ManorScene.Holder);

        Assert.Empty(_rig.ReviewManors.Execute(10f));
    }

    [Fact]
    public void Execute_LeavesTheManorWithNoHolder_WhenTheHouseIsNoMoreAndTheVillageHasNoLord()
    {
        _rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder));
        _rig.World.FallenHouses.Add(ManorScene.Holder);
        _rig.World.LordBySettlement.Remove(ManorScene.Village);

        _rig.ReviewManors.Execute(10f);

        Assert.Null(_rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_LeavesTheManorWithItsHolder_WhileTheHouseStands()
    {
        _rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder));

        _rig.ReviewManors.Execute(10f);

        Assert.Equal(ManorScene.Holder, _rig.Manors.Find("m1")!.HolderClanId);
    }
}
