using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Tests.DutiesTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class QuarrelWeightTests
{
    private readonly QuarrelParts _parts = new();

    private QuarrelScales Weigh(string? firstLordId = "warwick", string? secondLordId = "willoughby") =>
        _parts.Weight.Weigh(DutyRig.Shire, new QuarrelSide("beaumont", firstLordId), new QuarrelSide("clinton", secondLordId));

    [Fact]
    public void Weigh_TwoLordsOfEqualWeight_AreEven()
    {
        Assert.Equal(50, Weigh().FirstChance);
    }

    [Fact]
    public void Weigh_TheLordWhoCountsForMoreInTheShire_HasTheBetterChance_ButNeverACertainOne()
    {
        _parts.Rig.World.LordBySettlement["kenilworth"] = "warwick";

        QuarrelScales scales = Weigh();

        Assert.True(scales.FirstWeight > scales.SecondWeight);
        Assert.Equal(90, scales.FirstChance);
    }

    [Fact]
    public void Weigh_TheSheriffsPlace_TipsTheScalesToItsHoldersSide()
    {
        _parts.Appoint(OfficeKind.Sheriff, "willoughby");

        QuarrelScales scales = Weigh();

        Assert.Equal("willoughby", scales.SheriffId);
        Assert.Null(scales.JusticeId);
        Assert.Equal(10, scales.FirstChance);
    }

    [Fact]
    public void Weigh_TheJusticesPlace_HeldByTheHouseItself_CountsForItsSide()
    {
        _parts.Appoint(OfficeKind.JusticeOfThePeace, "beaumont");

        QuarrelScales scales = Weigh();

        Assert.Equal("beaumont", scales.JusticeId);
        Assert.True(scales.FirstChance > 50);
    }

    [Fact]
    public void Weigh_AHouseGoingToLawAlone_WeighsOnlyItself()
    {
        _parts.Rig.World.LordBySettlement["kenilworth"] = "warwick";

        Assert.Equal(90, Weigh().FirstChance);
        Assert.Equal(50, Weigh(firstLordId: null, secondLordId: null).FirstChance);
    }

    [Fact]
    public void Weigh_ASideWithItsLord_WeighsTheLordsPowerInTheShire_WhichCountsHisManOnce()
    {
        float warwick = _parts.Rig.RegionalPower.Assess(_parts.Shire).Houses
            .Where(house => house.ClanId == "warwick").Sum(house => house.Points);

        QuarrelScales scales = Weigh();

        Assert.True(warwick > 0f);
        Assert.Equal(warwick, scales.FirstWeight);
        Assert.Equal("warwick", scales.FirstLordId);
        Assert.Equal("willoughby", scales.SecondLordId);
    }

    [Fact]
    public void FirstWins_ByTheFirstSidesChance()
    {
        var scales = new QuarrelScales(1f, 1f, 30, null, null);

        _parts.Draw.Then(29, 30);

        Assert.True(_parts.Weight.FirstWins(scales));
        Assert.False(_parts.Weight.FirstWins(scales));
    }
}
