using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Tests.EstatesTests;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.InheritanceTests;

public sealed class ComeOfAgeUseCaseTests
{
    private const string House = "house";

    private static Rig SceneWithWard()
    {
        var rig = new Rig();
        rig.World.AddHouse(House, "ward");
        rig.World.AddHouse("lord", "lordH");
        rig.Manors.Save(ManorScene.Lesser("m1", House) with
        {
            Status = ManorStatus.InWardship,
            GuardianClanId = "lord"
        });

        return rig;
    }

    [Fact]
    public void Execute_ReleasesTheWardshipIntoLivery_WhenTheHeadIsExactlyEighteen()
    {
        var rig = SceneWithWard();

        int released = rig.ComeOfAge.Execute(House, 18f);

        Assert.Equal(1, released);
        Assert.Equal(ManorStatus.InLivery, rig.Manors.Find("m1")!.Status);
    }

    [Fact]
    public void Execute_KeepsTheGuardian_WhenTheWardshipEnds()
    {
        var rig = SceneWithWard();

        rig.ComeOfAge.Execute(House, 18f);

        Assert.Equal("lord", rig.Manors.Find("m1")!.GuardianClanId);
    }

    [Fact]
    public void Execute_ReleasesNothing_WhenTheHeadIsJustUnderEighteen()
    {
        var rig = SceneWithWard();

        int released = rig.ComeOfAge.Execute(House, 17.99f);

        Assert.Equal(0, released);
        Assert.Equal(ManorStatus.InWardship, rig.Manors.Find("m1")!.Status);
    }

    [Fact]
    public void Execute_ReleasesTheWardship_WhenTheHeadIsOlderThanEighteen()
    {
        var rig = SceneWithWard();

        int released = rig.ComeOfAge.Execute(House, 30f);

        Assert.Equal(1, released);
    }

    [Fact]
    public void Execute_CountsEveryManorReleased_ForSeveralWardships()
    {
        var rig = SceneWithWard();
        rig.Manors.Save(ManorScene.Lesser("m2", House, village: "v2") with
        {
            Status = ManorStatus.InWardship,
            GuardianClanId = "lord"
        });

        int released = rig.ComeOfAge.Execute(House, 18f);

        Assert.Equal(2, released);
    }

    [Fact]
    public void Execute_LeavesManorsHeldOutrightAlone_WhenTheHeadComesOfAge()
    {
        var rig = SceneWithWard();
        rig.Manors.Save(ManorScene.Lesser("m2", House));

        int released = rig.ComeOfAge.Execute(House, 18f);

        Assert.Equal(1, released);
        Assert.Equal(ManorStatus.Held, rig.Manors.Find("m2")!.Status);
    }

    [Fact]
    public void Execute_LeavesManorsAlreadyInLiveryAlone_WhenTheHeadComesOfAge()
    {
        var rig = SceneWithWard();
        rig.Manors.Save(ManorScene.Lesser("m2", House) with { Status = ManorStatus.InLivery, GuardianClanId = "lord" });

        int released = rig.ComeOfAge.Execute(House, 18f);

        Assert.Equal(1, released);
    }

    [Fact]
    public void Execute_LeavesOtherHousesWardsAlone_WhenOneHouseComesOfAge()
    {
        var rig = SceneWithWard();
        rig.Manors.Save(ManorScene.Lesser("m2", "other") with { Status = ManorStatus.InWardship, GuardianClanId = "lord" });

        rig.ComeOfAge.Execute(House, 18f);

        Assert.Equal(ManorStatus.InWardship, rig.Manors.Find("m2")!.Status);
    }

    [Fact]
    public void Execute_ReleasesNothing_WhenTheHouseHasNoManors()
    {
        var rig = SceneWithWard();

        int released = rig.ComeOfAge.Execute("other", 18f);

        Assert.Equal(0, released);
    }
}
