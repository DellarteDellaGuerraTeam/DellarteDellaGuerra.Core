using Bannerlord.Affinities.Domain.Estates;
using Xunit;

namespace Bannerlord.Affinities.Tests.EstatesTests;

public sealed class ReviewManorsUseCaseTests
{
    [Fact]
    public void Execute_HandsTheDemesneToTheNewLord_WhenTheVillageChangesLord()
    {
        var rig = ManorScene.Create();
        rig.World.AddHouse("newlord", "newlordH");
        rig.Manors.Save(ManorScene.Demesne("d1", ManorScene.Lord));
        rig.World.LordBySettlement[ManorScene.Village] = "newlord";

        rig.ReviewManors.Execute(10f);

        Assert.Equal("newlord", rig.Manors.Find("d1")!.HolderClanId);
    }

    [Fact]
    public void Execute_LeavesTheDemesneWithTheLord_WhenTheLordshipIsUnchanged()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Demesne("d1", ManorScene.Lord));

        rig.ReviewManors.Execute(10f);

        Assert.Equal(ManorScene.Lord, rig.Manors.Find("d1")!.HolderClanId);
    }

    [Fact]
    public void Execute_TakesTheDemesneFromItsHolder_WhenTheVillageHasNoLordLeft()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Demesne("d1", ManorScene.Lord));
        rig.World.LordBySettlement.Remove(ManorScene.Village);

        rig.ReviewManors.Execute(10f);

        Assert.Null(rig.Manors.Find("d1")!.HolderClanId);
    }

    [Fact]
    public void Execute_LeavesChurchDemesneAlone_WhenTheVillageHasALord()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Demesne("d1", null) with { IsChurchLand = true });

        rig.ReviewManors.Execute(10f);

        Assert.Null(rig.Manors.Find("d1")!.HolderClanId);
    }

    [Fact]
    public void Execute_ForfeitsNothingOfTheDemesne_WhenTheLordIsAtWarWithItsHolder()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Demesne("d1", ManorScene.Lord));
        rig.World.SetAtWar(ManorScene.Lord, ManorScene.Holder);

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(10f);

        Assert.Empty(forfeited);
        Assert.Null(rig.Manors.Find("d1")!.HostileSinceDay);
    }

    [Fact]
    public void Execute_StartsTheHostileClock_WhenTheHolderIsFirstFoundAtWarWithTheLord()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder));
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(10f);

        Assert.Empty(forfeited);
        Assert.Equal(10f, rig.Manors.Find("m1")!.HostileSinceDay);
        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_KeepsTheClockWhereItWas_WhenTheWarContinues()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder));
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);
        rig.ReviewManors.Execute(10f);

        rig.ReviewManors.Execute(20f);

        Assert.Equal(10f, rig.Manors.Find("m1")!.HostileSinceDay);
    }

    [Fact]
    public void Execute_KeepsTheManorWithItsHolder_OnTheTwentyNinthDayOfWar()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { HostileSinceDay = 10f });
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(39f);

        Assert.Empty(forfeited);
        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void FollowTheLords_HandsTheDemesneToTheNewLord_WhenTheSeatChangesHands()
    {
        var rig = ManorScene.Create();
        rig.World.AddHouse("newlord", "newlordH");
        rig.Manors.Save(ManorScene.Demesne("d1", ManorScene.Lord));
        rig.World.LordBySettlement[ManorScene.Village] = "newlord";

        rig.ReviewManors.FollowTheLords();

        Assert.Equal("newlord", rig.Manors.Find("d1")!.HolderClanId);
    }

    [Fact]
    public void FollowTheLords_LeavesChurchDemesneAlone_WhenTheVillageHasALord()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Demesne("d1", null) with { IsChurchLand = true });

        rig.ReviewManors.FollowTheLords();

        Assert.Null(rig.Manors.Find("d1")!.HolderClanId);
    }

    [Fact]
    public void FollowTheLords_ForfeitsNothingAndStartsNoClock_ThoughAHolderIsLongAtWarWithTheLord()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { HostileSinceDay = 10f });
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder));
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        rig.ReviewManors.FollowTheLords();

        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m1")!.HolderClanId);
        Assert.Equal(10f, rig.Manors.Find("m1")!.HostileSinceDay);
        Assert.Null(rig.Manors.Find("m2")!.HostileSinceDay);
    }

    [Fact]
    public void Execute_ForfeitsTheManorToTheLord_OnTheThirtiethDayOfWar()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { HostileSinceDay = 10f });
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(40f);

        Assert.Single(forfeited);
        Assert.Equal(ManorScene.Lord, rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_ClearsTheHostileClockOfAForfeitedManor_WhenItPassesToTheLord()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { HostileSinceDay = 10f });
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        rig.ReviewManors.Execute(40f);

        Assert.Null(rig.Manors.Find("m1")!.HostileSinceDay);
    }

    [Fact]
    public void Execute_ReturnsTheForfeitedManorAsItStoodBefore_WhenItPassesToTheLord()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { HostileSinceDay = 10f });
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(40f);

        Manor before = Assert.Single(forfeited);
        Assert.Equal(ManorScene.Holder, before.HolderClanId);
        Assert.Equal(10f, before.HostileSinceDay);
    }

    [Fact]
    public void Execute_ForfeitsTheManorToTheCurrentLord_WhenTheLordshipChangedDuringTheWar()
    {
        var rig = ManorScene.Create();
        rig.World.AddHouse("newlord", "newlordH");
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { HostileSinceDay = 10f });
        rig.World.LordBySettlement[ManorScene.Village] = "newlord";
        rig.World.SetAtWar(ManorScene.Holder, "newlord");

        rig.ReviewManors.Execute(40f);

        Assert.Equal("newlord", rig.Manors.Find("m1")!.HolderClanId);
    }

    [Fact]
    public void Execute_ResetsTheClock_WhenPeaceIsMade()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { HostileSinceDay = 10f });
        rig.World.SetAtPeace(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(20f);

        Assert.Empty(forfeited);
        Assert.Null(rig.Manors.Find("m1")!.HostileSinceDay);
    }

    [Fact]
    public void Execute_RestartsTheClockFromTheNewWar_WhenWarBreaksOutAfterPeace()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder));
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);
        rig.ReviewManors.Execute(10f);
        rig.World.SetAtPeace(ManorScene.Holder, ManorScene.Lord);
        rig.ReviewManors.Execute(20f);
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(45f);

        Assert.Empty(forfeited);
        Assert.Equal(45f, rig.Manors.Find("m1")!.HostileSinceDay);
    }

    [Theory]
    [InlineData(ManorStatus.InLivery)]
    [InlineData(ManorStatus.InWardship)]
    public void Execute_DoesNotStartAHostileClock_ForAManorInLiveryOrWardship(ManorStatus status)
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { Status = status, GuardianClanId = ManorScene.Lord });
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(10f);

        Assert.Empty(forfeited);
        Assert.Null(rig.Manors.Find("m1")!.HostileSinceDay);
    }

    [Theory]
    [InlineData(ManorStatus.InLivery)]
    [InlineData(ManorStatus.InWardship)]
    public void Execute_DoesNotForfeit_ForAManorInLiveryOrWardshipAfterALongWar(ManorStatus status)
    {
        var rig = ManorScene.Create();
        var manor = ManorScene.Lesser("m1", ManorScene.Holder) with
        {
            Status = status,
            GuardianClanId = ManorScene.Lord,
            HostileSinceDay = 10f
        };
        rig.Manors.Save(manor);
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(100f);

        Assert.Empty(forfeited);
        Assert.Equal(manor, rig.Manors.Find("m1"));
    }

    [Fact]
    public void Execute_ForfeitsAHeldManorButNotOneInWardship_WhenBothHoldersAreLongAtWar()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { HostileSinceDay = 10f });
        rig.Manors.Save(ManorScene.Lesser("m2", ManorScene.Holder) with
        {
            Status = ManorStatus.InWardship,
            GuardianClanId = ManorScene.Lord,
            HostileSinceDay = 10f
        });
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(40f);

        Assert.Equal("m1", Assert.Single(forfeited).Id);
        Assert.Equal(ManorStatus.InWardship, rig.Manors.Find("m2")!.Status);
        Assert.Equal(ManorScene.Holder, rig.Manors.Find("m2")!.HolderClanId);
    }

    [Fact]
    public void Execute_LeavesChurchLandAlone_WhenItsNominalHolderIsAtWar()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("c1", ManorScene.Holder) with { IsChurchLand = true });
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(10f);

        Assert.Empty(forfeited);
        Assert.Null(rig.Manors.Find("c1")!.HostileSinceDay);
    }

    [Fact]
    public void Execute_LeavesManorsAlone_WhenTheLordHoldsThemHimself()
    {
        var rig = ManorScene.Create();
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Lord));

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(10f);

        Assert.Empty(forfeited);
        Assert.Null(rig.Manors.Find("m1")!.HostileSinceDay);
    }

    [Fact]
    public void Execute_ForfeitsOnlyTheManorsOfTheHostileHolder_WhenSeveralHoldersOweTheLord()
    {
        var rig = ManorScene.Create();
        rig.World.AddHouse("friend", "friendH");
        rig.Manors.Save(ManorScene.Lesser("m1", ManorScene.Holder) with { HostileSinceDay = 1f });
        rig.Manors.Save(ManorScene.Lesser("m2", "friend") with { HostileSinceDay = 1f });
        rig.World.SetAtWar(ManorScene.Holder, ManorScene.Lord);

        IReadOnlyList<Manor> forfeited = rig.ReviewManors.Execute(31f);

        Assert.Equal("m1", Assert.Single(forfeited).Id);
        Assert.Equal("friend", rig.Manors.Find("m2")!.HolderClanId);
        Assert.Null(rig.Manors.Find("m2")!.HostileSinceDay);
    }
}
