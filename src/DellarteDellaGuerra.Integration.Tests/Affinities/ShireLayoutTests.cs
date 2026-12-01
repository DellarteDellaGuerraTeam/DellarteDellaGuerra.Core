using Bannerlord.Affinities.Domain.Jurisdiction;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class ShireLayoutTests
{
    private readonly FakeFeudalStructure _fakeFeudalStructure = new();
    private readonly FakeTitleRepository _fakeTitleRepository = new();
    private readonly List<Jurisdiction> _jurisdictions = new();

    [Fact]
    public void Execute_PutsSeatedTitleInNearestSeatlessGroup_WhenGroupsStackAbove()
    {
        AddGroup("region_north");
        AddGroup("shire_york", "region_north");
        AddSeated("county_york", "shire_york");

        var shires = NewLayout().Execute();

        ShireSketch shire = Assert.Single(shires);
        Assert.Equal("shire_york", shire.Id);
        Assert.Equal("county_york", Assert.Single(shire.SeatedTitles).Id);
    }

    [Fact]
    public void Execute_TakesTheRegionAsShire_WhenSeatedTitleSitsDirectlyUnderIt()
    {
        AddGroup("region_durham");
        AddSeated("county_durham", "region_durham");

        var shires = NewLayout().Execute();

        Assert.Equal("region_durham", Assert.Single(shires).Id);
    }

    [Fact]
    public void Execute_SkipsSeatedParent_WhenBaronyLiesUnderASeatedCounty()
    {
        AddGroup("shire_kent");
        AddSeated("county_kent", "shire_kent");
        AddSeated("barony_dover", "county_kent");

        var shires = NewLayout().Execute();

        ShireSketch shire = Assert.Single(shires);
        Assert.Equal("shire_kent", shire.Id);
        Assert.Equal(new[] { "barony_dover", "county_kent" }, shire.SeatedTitles.Select(title => title.Id));
    }

    [Fact]
    public void Execute_MakesSeatedRootItsOwnShire_WhenNothingLiesAboveIt()
    {
        AddSeated("county_lonely", null);

        var shires = NewLayout().Execute();

        ShireSketch shire = Assert.Single(shires);
        Assert.Equal("county_lonely", shire.Id);
        Assert.Equal("county_lonely", Assert.Single(shire.SeatedTitles).Id);
    }

    [Fact]
    public void Execute_TreatsGroupAsSeatless_WhenItIsAbsentFromTheTitleRepository()
    {
        _fakeFeudalStructure.WithParent("county_a", "shire_ghost");
        _fakeTitleRepository.Add(Seated("county_a"));

        var shires = NewLayout().Execute();

        Assert.Equal("shire_ghost", Assert.Single(shires).Id);
    }

    [Fact]
    public void Execute_OrdersShiresAndTitlesByOrdinalId_WhenInsertedOutOfOrder()
    {
        AddGroup("shire_b");
        AddGroup("shire_a");
        AddSeated("county_z", "shire_a");
        AddSeated("county_m", "shire_a");
        AddSeated("county_c", "shire_b");

        var shires = NewLayout().Execute();

        Assert.Equal(new[] { "shire_a", "shire_b" }, shires.Select(shire => shire.Id));
        Assert.Equal(new[] { "county_m", "county_z" }, shires[0].SeatedTitles.Select(title => title.Id));
    }

    [Fact]
    public void Execute_NamesShireFromFeudalStructure_WhenItKnowsTheName()
    {
        AddGroup("shire_kent");
        _fakeFeudalStructure.WithName("shire_kent", "Kent");
        AddSeated("county_kent", "shire_kent");

        Assert.Equal("Kent", Assert.Single(NewLayout().Execute()).Name);
    }

    [Fact]
    public void Execute_NamesShireByItsId_WhenFeudalStructureHasNoName()
    {
        AddGroup("shire_kent");
        AddSeated("county_kent", "shire_kent");

        Assert.Equal("shire_kent", Assert.Single(NewLayout().Execute()).Name);
    }

    [Fact]
    public void Execute_IsRoyalAndNoMarch_WhenNothingIsConfigured()
    {
        AddGroup("shire_kent");
        AddSeated("county_kent", "shire_kent");

        ShireSketch shire = Assert.Single(NewLayout().Execute());

        Assert.Equal(JurisdictionKind.Royal, shire.Kind);
        Assert.False(shire.IsMarch);
        Assert.Null(shire.SeeId);
    }

    [Fact]
    public void Execute_UsesJurisdictionOfTheShire_WhenConfiguredOnTheShireItself()
    {
        AddGroup("shire_chester");
        AddSeated("county_chester", "shire_chester");
        _jurisdictions.Add(new Jurisdiction("shire_chester", JurisdictionKind.Palatine, null, null, false));

        Assert.Equal(JurisdictionKind.Palatine, Assert.Single(NewLayout().Execute()).Kind);
    }

    [Fact]
    public void Execute_InheritsJurisdiction_WhenConfiguredOnARegionTwoLevelsUp()
    {
        AddGroup("region_lancaster");
        AddGroup("area_west", "region_lancaster");
        AddGroup("shire_lancaster", "area_west");
        AddSeated("county_lancaster", "shire_lancaster");
        _jurisdictions.Add(new Jurisdiction("region_lancaster", JurisdictionKind.Palatine, null, null, false));

        Assert.Equal(JurisdictionKind.Palatine, Assert.Single(NewLayout().Execute()).Kind);
    }

    [Fact]
    public void Execute_PrefersTheNearestNonRoyalJurisdiction_WhenSeveralAreConfigured()
    {
        AddGroup("region_north");
        AddGroup("shire_durham", "region_north");
        AddSeated("county_durham", "shire_durham");
        _jurisdictions.Add(new Jurisdiction("region_north", JurisdictionKind.Palatine, null, null, false));
        _jurisdictions.Add(new Jurisdiction("shire_durham", JurisdictionKind.Ecclesiastical, "see_durham", "the Bishop of Durham", false));

        ShireSketch shire = Assert.Single(NewLayout().Execute());

        Assert.Equal(JurisdictionKind.Ecclesiastical, shire.Kind);
        Assert.Equal("see_durham", shire.SeeId);
    }

    [Fact]
    public void Execute_InheritsMarchFromAnyAncestor_WhenTheKindComesFromElsewhere()
    {
        AddGroup("region_march");
        AddGroup("shire_chester", "region_march");
        AddSeated("county_chester", "shire_chester");
        _jurisdictions.Add(new Jurisdiction("region_march", JurisdictionKind.Royal, null, null, true));
        _jurisdictions.Add(new Jurisdiction("shire_chester", JurisdictionKind.Palatine, null, null, false));

        ShireSketch shire = Assert.Single(NewLayout().Execute());

        Assert.Equal(JurisdictionKind.Palatine, shire.Kind);
        Assert.True(shire.IsMarch);
    }

    [Fact]
    public void Execute_CarriesSeeIdAndName_WhenShireIsEcclesiastical()
    {
        AddGroup("region_durham");
        AddSeated("county_durham", "region_durham");
        _jurisdictions.Add(new Jurisdiction("region_durham", JurisdictionKind.Ecclesiastical, "see_durham", "the Bishop of Durham", false));

        ShireSketch shire = Assert.Single(NewLayout().Execute());

        Assert.Equal("see_durham", shire.SeeId);
        Assert.Equal("the Bishop of Durham", shire.SeeName);
    }

    [Fact]
    public void Execute_CarvesASeatedTitleOutOfItsShire_WhenItHasAJurisdictionOfItsOwn()
    {
        AddGroup("shire_suffolk");
        AddSeated("county_suffolk", "shire_suffolk");
        AddSeated("barony_clare", "shire_suffolk");
        _fakeFeudalStructure.WithName("county_suffolk", "Liberty of St Edmund");
        _jurisdictions.Add(new Jurisdiction(
            "county_suffolk", JurisdictionKind.Ecclesiastical, "see_bury", "the Abbot of Bury St Edmunds", false));

        var shires = NewLayout().Execute();

        ShireSketch liberty = shires.Single(shire => shire.Id == "county_suffolk");
        Assert.Equal("Liberty of St Edmund", liberty.Name);
        Assert.Equal("county_suffolk", Assert.Single(liberty.SeatedTitles).Id);
        Assert.Equal(JurisdictionKind.Ecclesiastical, liberty.Kind);
        Assert.Equal("see_bury", liberty.SeeId);
    }

    [Fact]
    public void Execute_LeavesTheRestOfTheShireAsItWas_WhenALibertyIsCarvedOutOfIt()
    {
        AddGroup("shire_suffolk");
        AddSeated("county_suffolk", "shire_suffolk");
        AddSeated("barony_clare", "shire_suffolk");
        _jurisdictions.Add(new Jurisdiction(
            "county_suffolk", JurisdictionKind.Ecclesiastical, "see_bury", "the Abbot of Bury St Edmunds", false));

        var shires = NewLayout().Execute();

        ShireSketch rest = shires.Single(shire => shire.Id == "shire_suffolk");
        Assert.Equal("barony_clare", Assert.Single(rest.SeatedTitles).Id);
        Assert.Equal(JurisdictionKind.Royal, rest.Kind);
        Assert.Null(rest.SeeId);
    }

    [Fact]
    public void Execute_KeepsALibertyInTheMarchAboveIt_WhenItsRegionIsAMarch()
    {
        AddGroup("region_march");
        AddSeated("county_hexham", "region_march");
        _jurisdictions.Add(new Jurisdiction("region_march", JurisdictionKind.Royal, null, null, true));
        _jurisdictions.Add(new Jurisdiction(
            "county_hexham", JurisdictionKind.Ecclesiastical, "see_york", "the Archbishop of York", false));

        ShireSketch liberty = Assert.Single(NewLayout().Execute());

        Assert.Equal("county_hexham", liberty.Id);
        Assert.Equal(JurisdictionKind.Ecclesiastical, liberty.Kind);
        Assert.True(liberty.IsMarch);
    }

    [Fact]
    public void Execute_LeavesASeatedTitleUnderALibertyInTheShireAround_WhenOnlyTheTitleAboveItIsCarvedOut()
    {
        AddGroup("shire_suffolk");
        AddSeated("county_suffolk", "shire_suffolk");
        AddSeated("barony_under", "county_suffolk");
        _jurisdictions.Add(new Jurisdiction(
            "county_suffolk", JurisdictionKind.Ecclesiastical, "see_bury", "the Abbot of Bury St Edmunds", false));

        var shires = NewLayout().Execute();

        ShireSketch liberty = shires.Single(shire => shire.Id == "county_suffolk");
        ShireSketch around = shires.Single(shire => shire.Id == "shire_suffolk");
        Assert.Equal("county_suffolk", Assert.Single(liberty.SeatedTitles).Id);
        Assert.Equal("barony_under", Assert.Single(around.SeatedTitles).Id);
        Assert.Equal(JurisdictionKind.Royal, around.Kind);
    }

    [Fact]
    public void Execute_MarksTheShireAPalatinate_WhenItsEcclesiasticalJurisdictionIsOne()
    {
        AddGroup("region_durham");
        AddSeated("county_durham", "region_durham");
        _jurisdictions.Add(new Jurisdiction(
            "region_durham", JurisdictionKind.Ecclesiastical, "see_durham", "the Bishop of Durham", false, true));

        ShireSketch shire = Assert.Single(NewLayout().Execute());

        Assert.True(shire.IsPalatinate);
    }

    [Fact]
    public void Execute_LeavesALibertyNoPalatinate_WhenItIsCarvedOutOfOne()
    {
        AddGroup("region_durham");
        AddSeated("county_durham", "region_durham");
        AddSeated("county_hexham", "region_durham");
        _jurisdictions.Add(new Jurisdiction(
            "region_durham", JurisdictionKind.Ecclesiastical, "see_durham", "the Bishop of Durham", false, true));
        _jurisdictions.Add(new Jurisdiction(
            "county_hexham", JurisdictionKind.Ecclesiastical, "see_york", "the Archbishop of York", false));

        var shires = NewLayout().Execute();

        Assert.True(shires.Single(shire => shire.Id == "region_durham").IsPalatinate);
        Assert.False(shires.Single(shire => shire.Id == "county_hexham").IsPalatinate);
    }

    [Fact]
    public void Execute_Terminates_WhenTheParentChainIsCyclic()
    {
        AddGroup("shire_a", "shire_b");
        AddGroup("shire_b", "shire_a");
        AddSeated("county_a", "shire_a");

        var shires = NewLayout().Execute();

        Assert.Equal("shire_a", Assert.Single(shires).Id);
    }

    private ShireLayout NewLayout() =>
        new(_fakeFeudalStructure, _fakeTitleRepository, new JurisdictionConfig(_jurisdictions, Array.Empty<VillageLiberty>()));

    private static Title Seated(string id) => new(id, id, TitleRank.Baron, "settlement_" + id, null);

    private void AddGroup(string id, string? parentId = null)
    {
        _fakeTitleRepository.Add(new Title(id, id, TitleRank.Duke, string.Empty, null));

        if (parentId is not null)
        {
            _fakeFeudalStructure.WithParent(id, parentId);
        }
    }

    private void AddSeated(string id, string? parentId)
    {
        _fakeTitleRepository.Add(Seated(id));

        if (parentId is not null)
        {
            _fakeFeudalStructure.WithParent(id, parentId);
        }
    }
}
