using Bannerlord.Affinities.Domain.Estates;
using Xunit;

namespace Bannerlord.Affinities.Tests.EstatesTests;

public sealed class ManorSurveyTests
{
    private static VillageFacts Village(int hearths, bool isChurchLand = false, string id = ManorScene.Village) =>
        new(id, "Wick", hearths, isChurchLand);

    [Theory]
    [InlineData(1, 1)]
    [InlineData(299, 1)]
    [InlineData(300, 2)]
    [InlineData(599, 2)]
    [InlineData(600, 3)]
    [InlineData(1000, 3)]
    public void Execute_CreatesManorsByHearths_AtTheSecondAndThirdManorThresholds(int hearths, int expected)
    {
        var rig = ManorScene.Create();

        int created = rig.ManorSurvey.Execute(new[] { Village(hearths) });

        Assert.Equal(expected, created);
        Assert.Equal(expected, rig.Manors.InVillage(ManorScene.Village).Count);
    }

    [Fact]
    public void Execute_CreatesOnlyTheDemesne_UnderThreeHundredHearths()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(299) });

        Manor demesne = Assert.Single(rig.Manors.InVillage(ManorScene.Village));
        Assert.True(demesne.IsDemesne);
        Assert.Equal("v1:demesne", demesne.Id);
    }

    [Fact]
    public void Execute_LaysOutDemesneAndGrange_AtThreeHundredHearths()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(300) });

        Assert.True(rig.Manors.Find("v1:demesne")!.IsDemesne);
        Assert.False(rig.Manors.Find("v1:grange")!.IsDemesne);
        Assert.Null(rig.Manors.Find("v1:hall"));
    }

    [Fact]
    public void Execute_LaysOutDemesneGrangeAndHall_AtSixHundredHearths()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(600) });

        Assert.True(rig.Manors.Find("v1:demesne")!.IsDemesne);
        Assert.False(rig.Manors.Find("v1:grange")!.IsDemesne);
        Assert.False(rig.Manors.Find("v1:hall")!.IsDemesne);
    }

    [Fact]
    public void Execute_SetsDemesneRentToTwentyPerHearth_ForAnyVillage()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(299) });

        Assert.Equal(5980, rig.Manors.Find("v1:demesne")!.AnnualRent);
    }

    [Fact]
    public void Execute_SetsLesserRentToSixtyPercentOfDemesne_AtThreeHundredHearths()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(300) });

        Assert.Equal(6000, rig.Manors.Find("v1:demesne")!.AnnualRent);
        Assert.Equal(3600, rig.Manors.Find("v1:grange")!.AnnualRent);
    }

    [Fact]
    public void Execute_SetsBothLesserManorsToSixtyPercent_AtSixHundredHearths()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(600) });

        Assert.Equal(12000, rig.Manors.Find("v1:demesne")!.AnnualRent);
        Assert.Equal(7200, rig.Manors.Find("v1:grange")!.AnnualRent);
        Assert.Equal(7200, rig.Manors.Find("v1:hall")!.AnnualRent);
    }

    [Fact]
    public void Execute_ChargesOneHearthOfRent_ForAVillageWithNoHearths()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(0) });

        Assert.Equal(20, rig.Manors.Find("v1:demesne")!.AnnualRent);
    }

    [Fact]
    public void Execute_GivesEveryManorToTheLordOfTheVillage_WhenTheVillageIsLorded()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(600) });

        Assert.All(rig.Manors.InVillage(ManorScene.Village), manor => Assert.Equal(ManorScene.Lord, manor.HolderClanId));
    }

    [Fact]
    public void Execute_LeavesManorsHeldByNobody_WhenTheVillageHasNoLord()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(600, id: "v2") });

        Assert.All(rig.Manors.InVillage("v2"), manor => Assert.Null(manor.HolderClanId));
    }

    [Fact]
    public void Execute_LeavesChurchManorsHeldByNobodyAndMarkedAsChurchLand_ForAChurchVillage()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(600, isChurchLand: true) });

        Assert.Equal(3, rig.Manors.InVillage(ManorScene.Village).Count);
        Assert.All(rig.Manors.InVillage(ManorScene.Village), manor =>
        {
            Assert.True(manor.IsChurchLand);
            Assert.Null(manor.HolderClanId);
        });
    }

    [Fact]
    public void Execute_MarksNoManorAsChurchLand_ForALayVillage()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(600) });

        Assert.All(rig.Manors.InVillage(ManorScene.Village), manor => Assert.False(manor.IsChurchLand));
    }

    [Fact]
    public void Execute_NamesManorsAfterTheVillage_ForEachKindOfManor()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(600) });

        Assert.Equal("Wick Manor", rig.Manors.Find("v1:demesne")!.Name);
        Assert.Equal("Wick Grange", rig.Manors.Find("v1:grange")!.Name);
        Assert.Equal("Wick Hall", rig.Manors.Find("v1:hall")!.Name);
    }

    [Fact]
    public void Execute_StartsManorsHeldWithNoGuardianOrHostileClock_ForANewVillage()
    {
        var rig = ManorScene.Create();

        rig.ManorSurvey.Execute(new[] { Village(600) });

        Assert.All(rig.Manors.InVillage(ManorScene.Village), manor =>
        {
            Assert.Equal(ManorStatus.Held, manor.Status);
            Assert.Null(manor.GuardianClanId);
            Assert.Null(manor.HostileSinceDay);
            Assert.Null(manor.LastLevyDay);
        });
    }

    [Fact]
    public void Execute_CreatesNothing_WhenTheSurveyIsRunAgain()
    {
        var rig = ManorScene.Create();
        rig.ManorSurvey.Execute(new[] { Village(600) });

        int created = rig.ManorSurvey.Execute(new[] { Village(600) });

        Assert.Equal(0, created);
        Assert.Equal(3, rig.Manors.GetAll().Count);
    }

    [Fact]
    public void Execute_LeavesAnAlteredManorAlone_WhenTheSurveyIsRunAgain()
    {
        var rig = ManorScene.Create();
        rig.ManorSurvey.Execute(new[] { Village(600) });
        rig.Manors.Save(rig.Manors.Find("v1:grange")! with { HolderClanId = ManorScene.Holder });

        rig.ManorSurvey.Execute(new[] { Village(600) });

        Assert.Equal(ManorScene.Holder, rig.Manors.Find("v1:grange")!.HolderClanId);
    }

    [Fact]
    public void Execute_SurveysOnlyTheNewVillages_WhenSomeAreAlreadySurveyed()
    {
        var rig = ManorScene.Create();
        rig.ManorSurvey.Execute(new[] { Village(300) });

        int created = rig.ManorSurvey.Execute(new[] { Village(300), Village(600, id: "v2") });

        Assert.Equal(3, created);
        Assert.Equal(2, rig.Manors.InVillage(ManorScene.Village).Count);
        Assert.Equal(3, rig.Manors.InVillage("v2").Count);
    }

    [Fact]
    public void Execute_ReturnsTheTotalOfManorsCreated_ForSeveralVillages()
    {
        var rig = ManorScene.Create();

        int created = rig.ManorSurvey.Execute(new[] { Village(100), Village(300, id: "v2"), Village(600, id: "v3") });

        Assert.Equal(6, created);
    }

    [Fact]
    public void Execute_CreatesNothing_WhenThereAreNoVillages()
    {
        var rig = ManorScene.Create();

        int created = rig.ManorSurvey.Execute(Array.Empty<VillageFacts>());

        Assert.Equal(0, created);
        Assert.Empty(rig.Manors.GetAll());
    }
}
