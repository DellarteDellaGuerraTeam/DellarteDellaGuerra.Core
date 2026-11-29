using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.JurisdictionTests;

public class RegionalPowerTests
{
    private const float Tolerance = 0.001f;

    private readonly Rig _rig = new();

    private static float PointsOf(ShirePower power, string clanId) =>
        power.Houses.Where(house => house.ClanId == clanId).Select(house => house.Points).FirstOrDefault();

    private void ManorOf(string id, string villageId, string? holderClanId, int rent)
    {
        _rig.Manors.Save(new Manor(id, id, villageId, holderClanId, rent, false));
    }

    private void Retain(string retainerClanId, string lordClanId)
    {
        _rig.Indentures.Save(new Indenture(retainerClanId, lordClanId, 0, 0f));
    }

    private static Shire VillageShire(string id = "essex") =>
        ShireFixtures.Royal(id, "york", ShireFixtures.Village("v1"));

    [Fact]
    public void Assess_FindsNoHouses_ForAnEmptyShire()
    {
        ShirePower power = _rig.RegionalPower.Assess(ShireFixtures.Royal("essex", "york"));

        Assert.Equal("essex", power.ShireId);
        Assert.Empty(power.Houses);
        Assert.Null(power.DominantClanId);
    }

    [Theory]
    [InlineData(3000, 3f)]
    [InlineData(1500, 1.5f)]
    [InlineData(500, 0.5f)]
    public void Assess_CountsARentPerThousandAsAPoint_ForAManor(int rent, float points)
    {
        ManorOf("m", "v1", "clan_a", rent);

        ShirePower power = _rig.RegionalPower.Assess(VillageShire());

        Assert.Equal(points, PointsOf(power, "clan_a"), Tolerance);
    }

    [Fact]
    public void Assess_AddsUpTheManorsOfAHouse_AcrossVillages()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Village("v1"), ShireFixtures.Village("v2"));
        ManorOf("m1", "v1", "clan_a", 2000);
        ManorOf("m2", "v2", "clan_a", 3000);

        ShirePower power = _rig.RegionalPower.Assess(shire);

        Assert.Equal(5f, PointsOf(power, "clan_a"), Tolerance);
    }

    [Fact]
    public void Assess_CountsNobody_ForAManorWithNoLayHolder()
    {
        ManorOf("m", "v1", null, 5000);

        ShirePower power = _rig.RegionalPower.Assess(VillageShire());

        Assert.Empty(power.Houses);
    }

    [Fact]
    public void Assess_IgnoresManorsOfVillagesInOtherShires_Always()
    {
        ManorOf("m", "v_elsewhere", "clan_a", 5000);

        ShirePower power = _rig.RegionalPower.Assess(VillageShire());

        Assert.Empty(power.Houses);
    }

    [Fact]
    public void Assess_CountsFifteenPoints_ForTheLordOfATown()
    {
        _rig.World.LordBySettlement["t1"] = "clan_a";

        ShirePower power = _rig.RegionalPower.Assess(ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")));

        Assert.Equal(15f, PointsOf(power, "clan_a"), Tolerance);
    }

    [Fact]
    public void Assess_CountsTenPoints_ForTheLordOfACastle()
    {
        _rig.World.LordBySettlement["c1"] = "clan_a";

        ShirePower power = _rig.RegionalPower.Assess(ShireFixtures.Royal("essex", "york", ShireFixtures.Castle("c1")));

        Assert.Equal(10f, PointsOf(power, "clan_a"), Tolerance);
    }

    [Fact]
    public void Assess_CountsNothingForTheLordOfAVillage_BeyondHisManors()
    {
        _rig.World.LordBySettlement["v1"] = "clan_a";

        ShirePower power = _rig.RegionalPower.Assess(VillageShire());

        Assert.Empty(power.Houses);
    }

    [Fact]
    public void Assess_CountsNobody_ForATownWithNoLord()
    {
        ShirePower power = _rig.RegionalPower.Assess(ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")));

        Assert.Empty(power.Houses);
    }

    [Theory]
    [InlineData(OfficeKind.Bailiff, 2f)]
    [InlineData(OfficeKind.Steward, 8f)]
    [InlineData(OfficeKind.Constable, 10f)]
    [InlineData(OfficeKind.JusticeOfThePeace, 8f)]
    [InlineData(OfficeKind.Sheriff, 20f)]
    [InlineData(OfficeKind.WardenOfTheMarches, 30f)]
    public void Assess_CountsThePowerOfTheOffice_ForItsHolder(OfficeKind kind, float points)
    {
        _rig.Offices.Save(new Office("o", kind, "essex", "essex", "clan_a", "york"));

        ShirePower power = _rig.RegionalPower.Assess(ShireFixtures.Royal("essex", "york"));

        Assert.Equal(points, PointsOf(power, "clan_a"), Tolerance);
    }

    [Fact]
    public void Assess_CountsNobody_ForAVacantOffice()
    {
        _rig.Offices.Save(new Office("o", OfficeKind.Sheriff, "essex", "essex"));

        ShirePower power = _rig.RegionalPower.Assess(ShireFixtures.Royal("essex", "york"));

        Assert.Empty(power.Houses);
    }

    [Fact]
    public void Assess_IgnoresOfficesOfOtherShires_Always()
    {
        _rig.Offices.Save(new Office("o", OfficeKind.Sheriff, "kent", "kent", "clan_a", "york"));

        ShirePower power = _rig.RegionalPower.Assess(ShireFixtures.Royal("essex", "york"));

        Assert.Empty(power.Houses);
    }

    [Fact]
    public void Assess_CountsFortyPoints_ForThePalatineLordOfACountyPalatine()
    {
        ShirePower power = _rig.RegionalPower.Assess(ShireFixtures.Palatine("durham", "york", "clan_palatine"));

        Assert.Equal(40f, PointsOf(power, "clan_palatine"), Tolerance);
    }

    [Fact]
    public void Assess_CountsNobody_ForACountyPalatineWithNoPalatineLord()
    {
        ShirePower power = _rig.RegionalPower.Assess(ShireFixtures.Palatine("durham", "york", null));

        Assert.Empty(power.Houses);
    }

    [Fact]
    public void Assess_CountsNoPalatineRight_ForARoyalShireOrAnEcclesiasticalOne()
    {
        var royal = new Shire("a", "a", JurisdictionKind.Royal, new List<ShireSeat>(), "york", "clan_palatine");
        var church = new Shire("b", "b", JurisdictionKind.Ecclesiastical, new List<ShireSeat>(), "york", "clan_palatine", "see_b", "B");

        Assert.Empty(_rig.RegionalPower.Assess(royal).Houses);
        Assert.Empty(_rig.RegionalPower.Assess(church).Houses);
    }

    [Fact]
    public void Assess_CreditsALordWithHalfOfWhatARetainerCounts_WhenTheLordOwnsNothing()
    {
        ManorOf("m", "v1", "clan_a", 10000);
        Retain("clan_a", "clan_lord");

        ShirePower power = _rig.RegionalPower.Assess(VillageShire());

        Assert.Equal(10f, PointsOf(power, "clan_a"), Tolerance);
        Assert.Equal(5f, PointsOf(power, "clan_lord"), Tolerance);
    }

    [Fact]
    public void Assess_AddsTheCreditToTheLordsOwnPoints_WhenTheLordOwnsSomething()
    {
        ManorOf("m1", "v1", "clan_a", 10000);
        _rig.World.LordBySettlement["t1"] = "clan_lord";
        Retain("clan_a", "clan_lord");
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Village("v1"), ShireFixtures.Town("t1"));

        ShirePower power = _rig.RegionalPower.Assess(shire);

        Assert.Equal(20f, PointsOf(power, "clan_lord"), Tolerance);
    }

    [Fact]
    public void Assess_CreditsEveryLordUpTheChainWithHalfOfTheRetainersOwnPoints_Always()
    {
        ManorOf("m", "v1", "clan_a", 10000);
        Retain("clan_a", "clan_b");
        Retain("clan_b", "clan_c");

        ShirePower power = _rig.RegionalPower.Assess(VillageShire());

        Assert.Equal(5f, PointsOf(power, "clan_b"), Tolerance);
        Assert.Equal(5f, PointsOf(power, "clan_c"), Tolerance);
    }

    [Fact]
    public void Assess_StopsAtTheCycle_WhenTheAffinityLoopsBackOnItself()
    {
        ManorOf("m", "v1", "clan_a", 10000);
        Retain("clan_a", "clan_b");
        Retain("clan_b", "clan_a");

        ShirePower power = _rig.RegionalPower.Assess(VillageShire());

        Assert.Equal(10f, PointsOf(power, "clan_a"), Tolerance);
        Assert.Equal(5f, PointsOf(power, "clan_b"), Tolerance);
    }

    [Fact]
    public void Assess_CreditsEachSideOnce_WhenTwoHousesOwningPointsRetainEachOther()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Village("v1"), ShireFixtures.Village("v2"));
        ManorOf("m1", "v1", "clan_a", 10000);
        ManorOf("m2", "v2", "clan_b", 4000);
        Retain("clan_a", "clan_b");
        Retain("clan_b", "clan_a");

        ShirePower power = _rig.RegionalPower.Assess(shire);

        Assert.Equal(12f, PointsOf(power, "clan_a"), Tolerance);
        Assert.Equal(9f, PointsOf(power, "clan_b"), Tolerance);
    }

    [Fact]
    public void Assess_GivesSharesThatSumToOne_WhenSeveralHousesCount()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Village("v1"), ShireFixtures.Town("t1"));
        ManorOf("m", "v1", "clan_a", 7000);
        _rig.World.LordBySettlement["t1"] = "clan_b";
        Retain("clan_a", "clan_c");

        ShirePower power = _rig.RegionalPower.Assess(shire);

        Assert.Equal(3, power.Houses.Count);
        Assert.Equal(1f, power.Houses.Sum(house => house.Share), Tolerance);
    }

    [Fact]
    public void Assess_ListsTheStrongestHouseFirst_AndBreaksTiesById()
    {
        Shire shire = ShireFixtures.Royal(
            "essex", "york", ShireFixtures.Village("v1"), ShireFixtures.Village("v2"), ShireFixtures.Village("v3"));
        ManorOf("m1", "v1", "clan_z", 5000);
        ManorOf("m2", "v2", "clan_a", 5000);
        ManorOf("m3", "v3", "clan_m", 9000);

        ShirePower power = _rig.RegionalPower.Assess(shire);

        Assert.Equal(new[] { "clan_m", "clan_a", "clan_z" }, power.Houses.Select(house => house.ClanId));
    }

    [Fact]
    public void Assess_OmitsAHouseWithNoPoints_Always()
    {
        ManorOf("m", "v1", "clan_a", 0);

        ShirePower power = _rig.RegionalPower.Assess(VillageShire());

        Assert.Empty(power.Houses);
        Assert.Null(power.DominantClanId);
    }

    [Fact]
    public void Assess_FindsTheSingleHouseDominant_WhateverItsPoints()
    {
        ManorOf("m", "v1", "clan_a", 1000);

        ShirePower power = _rig.RegionalPower.Assess(VillageShire());

        Assert.Equal("clan_a", power.DominantClanId);
        Assert.Equal(1f, power.Houses[0].Share, Tolerance);
    }

    [Fact]
    public void Assess_FindsNoDominantHouse_WhenTheStrongestStandsJustUnderThirtyFivePercent()
    {
        Shire shire = ShireFixtures.Royal(
            "essex", "york", ShireFixtures.Village("v1"), ShireFixtures.Village("v2"),
            ShireFixtures.Village("v3"), ShireFixtures.Village("v4"));
        ManorOf("m1", "v1", "clan_a", 34000);
        ManorOf("m2", "v2", "clan_b", 28000);
        ManorOf("m3", "v3", "clan_c", 28000);
        ManorOf("m4", "v4", "clan_d", 10000);

        ShirePower power = _rig.RegionalPower.Assess(shire);

        Assert.Null(power.DominantClanId);
    }

    [Fact]
    public void Assess_FindsTheHouseDominant_WhenItHoldsExactlyThirtyFivePercentAndLeadsByAQuarter()
    {
        Shire shire = ShireFixtures.Royal(
            "essex", "york", ShireFixtures.Village("v1"), ShireFixtures.Village("v2"),
            ShireFixtures.Village("v3"), ShireFixtures.Village("v4"));
        ManorOf("m1", "v1", "clan_a", 35000);
        ManorOf("m2", "v2", "clan_b", 28000);
        ManorOf("m3", "v3", "clan_c", 28000);
        ManorOf("m4", "v4", "clan_d", 9000);

        ShirePower power = _rig.RegionalPower.Assess(shire);

        Assert.Equal("clan_a", power.DominantClanId);
    }

    [Fact]
    public void Assess_FindsTheHouseDominant_WhenItLeadsTheRunnerUpByExactlyAQuarter()
    {
        Shire shire = ShireFixtures.Royal(
            "essex", "york", ShireFixtures.Village("v1"), ShireFixtures.Village("v2"), ShireFixtures.Village("v3"));
        ManorOf("m1", "v1", "clan_a", 40000);
        ManorOf("m2", "v2", "clan_b", 32000);
        ManorOf("m3", "v3", "clan_c", 28000);

        ShirePower power = _rig.RegionalPower.Assess(shire);

        Assert.Equal("clan_a", power.DominantClanId);
    }

    [Fact]
    public void Assess_FindsNoDominantHouse_WhenItLeadsTheRunnerUpByLessThanAQuarter()
    {
        Shire shire = ShireFixtures.Royal(
            "essex", "york", ShireFixtures.Village("v1"), ShireFixtures.Village("v2"), ShireFixtures.Village("v3"));
        ManorOf("m1", "v1", "clan_a", 40000);
        ManorOf("m2", "v2", "clan_b", 32400);
        ManorOf("m3", "v3", "clan_c", 27600);

        ShirePower power = _rig.RegionalPower.Assess(shire);

        Assert.Null(power.DominantClanId);
    }

    [Fact]
    public void Assess_FindsNoDominantHouse_WhenTwoHousesAreEqual()
    {
        Shire shire = ShireFixtures.Royal("essex", "york", ShireFixtures.Village("v1"), ShireFixtures.Village("v2"));
        ManorOf("m1", "v1", "clan_a", 5000);
        ManorOf("m2", "v2", "clan_b", 5000);

        ShirePower power = _rig.RegionalPower.Assess(shire);

        Assert.Null(power.DominantClanId);
    }

    [Fact]
    public void Assess_FindsAMagnateDominant_WhenHisAffinityLiftsHimAboveTheRest()
    {
        Shire shire = ShireFixtures.Royal(
            "essex", "york", ShireFixtures.Village("v1"), ShireFixtures.Village("v2"), ShireFixtures.Village("v3"));
        ManorOf("m1", "v1", "clan_magnate", 10000);
        ManorOf("m2", "v2", "clan_r1", 20000);
        ManorOf("m3", "v3", "clan_r2", 20000);
        Retain("clan_r1", "clan_magnate");
        Retain("clan_r2", "clan_magnate");

        ShirePower power = _rig.RegionalPower.Assess(shire);

        Assert.Equal("clan_magnate", power.DominantClanId);
        Assert.Equal(30f, PointsOf(power, "clan_magnate"), Tolerance);
    }
}
