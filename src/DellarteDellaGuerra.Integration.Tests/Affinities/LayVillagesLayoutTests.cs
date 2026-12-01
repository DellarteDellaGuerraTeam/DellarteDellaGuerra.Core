using Bannerlord.Affinities.Domain.Jurisdiction;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class LayVillagesLayoutTests
{
    private readonly FakeFeudalStructure _fakeFeudalStructure = new();
    private readonly FakeTitleRepository _fakeTitleRepository = new();
    private readonly List<Jurisdiction> _jurisdictions = new();
    private readonly List<VillageLiberty> _villageLiberties = new();

    public LayVillagesLayoutTests()
    {
        AddGroup("shire_fife");
        AddSeated("county_fife", "shire_fife");
        AddSeated("barony_lochleven", "shire_fife");
    }

    [Fact]
    public void Execute_GivesTheLayVillagesToTheShireAround_WhenACarvedLibertyNamesThem()
    {
        _jurisdictions.Add(StAndrews("village_cupar", "village_dirleton"));

        ShireSketch around = NewLayout().Execute().Single(shire => shire.Id == "shire_fife");

        Assert.Equal(new[] { "village_cupar", "village_dirleton" }, around.VillageIds);
    }

    [Fact]
    public void Execute_LeavesTheLayVillagesOutOfTheLiberty_WhenItNamesThem()
    {
        _jurisdictions.Add(StAndrews("village_cupar", "village_dirleton"));

        ShireSketch liberty = NewLayout().Execute().Single(shire => shire.Id == "county_fife");

        Assert.Empty(liberty.VillageIds);
        Assert.Equal("county_fife", Assert.Single(liberty.SeatedTitles).Id);
        Assert.Equal(JurisdictionKind.Ecclesiastical, liberty.Kind);
        Assert.Equal("see_st_andrews", liberty.SeeId);
    }

    [Fact]
    public void Execute_KeepsTheShireAroundAsItIsGoverned_WhenItTakesLayVillagesBack()
    {
        _jurisdictions.Add(StAndrews("village_cupar"));

        ShireSketch around = NewLayout().Execute().Single(shire => shire.Id == "shire_fife");

        Assert.Equal(JurisdictionKind.Royal, around.Kind);
        Assert.Null(around.SeeId);
        Assert.Equal("barony_lochleven", Assert.Single(around.SeatedTitles).Id);
    }

    [Fact]
    public void Execute_LeavesOtherCarvedLibertiesAsTheyWere_WhenOneGivesVillagesBack()
    {
        AddGroup("shire_suffolk");
        AddSeated("county_suffolk", "shire_suffolk");
        AddSeated("barony_clare", "shire_suffolk");
        _jurisdictions.Add(StAndrews("village_cupar"));
        _jurisdictions.Add(new Jurisdiction("county_suffolk", JurisdictionKind.Ecclesiastical, "see_bury", null, false));

        var shires = NewLayout().Execute();

        ShireSketch carved = shires.Single(shire => shire.Id == "county_suffolk");
        ShireSketch rest = shires.Single(shire => shire.Id == "shire_suffolk");
        Assert.Equal("county_suffolk", Assert.Single(carved.SeatedTitles).Id);
        Assert.Equal("see_bury", carved.SeeId);
        Assert.Empty(carved.VillageIds);
        Assert.Equal("barony_clare", Assert.Single(rest.SeatedTitles).Id);
        Assert.Empty(rest.VillageIds);
    }

    [Fact]
    public void Execute_NamesNoVillage_WhenTheCarvedLibertyHasNoLayVillages()
    {
        _jurisdictions.Add(StAndrews());

        var shires = NewLayout().Execute();

        Assert.Equal(new[] { "county_fife", "shire_fife" }, shires.Select(shire => shire.Id));
        Assert.All(shires, shire => Assert.Empty(shire.VillageIds));
    }

    [Fact]
    public void Execute_DrawsTheShireAround_WhenTheLayVillagesAreAllItHasLeft()
    {
        AddGroup("shire_alone");
        AddSeated("county_alone", "shire_alone");
        _jurisdictions.Add(new Jurisdiction("county_alone", JurisdictionKind.Ecclesiastical, "see_alone", null, false)
        {
            LayVillageIds = new[] { "village_lay" }
        });

        ShireSketch around = NewLayout().Execute().Single(shire => shire.Id == "shire_alone");

        Assert.Empty(around.SeatedTitles);
        Assert.Equal(new[] { "village_lay" }, around.VillageIds);
        Assert.Equal(JurisdictionKind.Royal, around.Kind);
    }

    [Fact]
    public void Execute_GivesNoVillageBack_WhenTheEntryNamesAGroupOfTitles()
    {
        _jurisdictions.Add(new Jurisdiction("shire_fife", JurisdictionKind.Palatine, null, null, false)
        {
            LayVillageIds = new[] { "village_cupar" }
        });

        Assert.All(NewLayout().Execute(), shire => Assert.Empty(shire.VillageIds));
    }

    [Fact]
    public void Execute_GivesNoVillageBack_WhenTheSeatedTitleHasNoShireAroundIt()
    {
        _fakeTitleRepository.Add(new Title("county_lonely", "county_lonely", TitleRank.Baron, "settlement_lonely", null));
        _jurisdictions.Add(new Jurisdiction("county_lonely", JurisdictionKind.Ecclesiastical, "see_lonely", null, false)
        {
            LayVillageIds = new[] { "village_lay" }
        });

        Assert.All(NewLayout().Execute(), shire => Assert.Empty(shire.VillageIds));
    }

    [Fact]
    public void Execute_DrawsNothing_WhenNoTitleIsDrawnYetAndAnEntryNamesLayVillages()
    {
        var layout = new ShireLayout(
            new FakeFeudalStructure(),
            new FakeTitleRepository(),
            new JurisdictionConfig(new[] { StAndrews("village_cupar") }, _villageLiberties));

        Assert.Empty(layout.Execute());
    }

    [Theory]
    [InlineData("shire_fife")]
    [InlineData("county_nowhere")]
    public void UnableToGiveBackTitleIds_NamesTheEntry_WhenItIsNotASeatedTitleInAShire(string titleId)
    {
        _jurisdictions.Add(new Jurisdiction(titleId, JurisdictionKind.Royal, null, null, false)
        {
            LayVillageIds = new[] { "village_cupar" }
        });

        Assert.Equal(new[] { titleId }, NewLayout().UnableToGiveBackTitleIds());
    }

    [Fact]
    public void UnableToGiveBackTitleIds_IsEmpty_WhenTheEntryIsACarvedLiberty()
    {
        _jurisdictions.Add(StAndrews("village_cupar"));
        _jurisdictions.Add(new Jurisdiction("shire_fife", JurisdictionKind.Royal, null, null, true));

        Assert.Empty(NewLayout().UnableToGiveBackTitleIds());
    }

    [Fact]
    public void SeatGivingBack_IsTheSeatOfTheCarvedTitle_ForAVillageItGivesBack()
    {
        _jurisdictions.Add(StAndrews("village_cupar", "village_dirleton"));

        Assert.Equal("settlement_county_fife", NewLayout().SeatGivingBack("village_dirleton"));
    }

    [Fact]
    public void SeatGivingBack_IsNull_ForAVillageNoCarvedLibertyGivesBack()
    {
        _jurisdictions.Add(StAndrews("village_cupar"));
        _villageLiberties.Add(new VillageLiberty("liberty_ely", "Isle of Ely", "see_ely", null, new[] { "village_ely" }));

        ShireLayout layout = NewLayout();

        Assert.Null(layout.SeatGivingBack("village_ely"));
        Assert.Null(layout.SeatGivingBack("village_unknown"));
    }

    private ShireLayout NewLayout() =>
        new(_fakeFeudalStructure, _fakeTitleRepository, new JurisdictionConfig(_jurisdictions, _villageLiberties));

    private Jurisdiction StAndrews(params string[] layVillageIds) =>
        new("county_fife", JurisdictionKind.Ecclesiastical, "see_st_andrews", "the Bishop of St Andrews", false)
        {
            LayVillageIds = layVillageIds
        };

    private void AddGroup(string id)
    {
        _fakeTitleRepository.Add(new Title(id, id, TitleRank.Duke, string.Empty, null));
    }

    private void AddSeated(string id, string parentId)
    {
        _fakeTitleRepository.Add(new Title(id, id, TitleRank.Baron, "settlement_" + id, null));
        _fakeFeudalStructure.WithParent(id, parentId);
    }
}
