using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.JurisdictionTests;

public class ShireMapTests
{
    private readonly Rig _rig = new();

    [Fact]
    public void All_ReturnsTheShiresOfTheHost_Always()
    {
        Shire essex = ShireFixtures.Royal("essex", "york");
        ShireFixtures.Govern(_rig, essex);

        IReadOnlyList<Shire> shires = _rig.ShireMap.All();

        Assert.Same(essex, Assert.Single(shires));
    }

    [Fact]
    public void Find_ReturnsTheShire_WhenItExists()
    {
        Shire kent = ShireFixtures.Royal("kent", "york");
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york"), kent);

        Shire? found = _rig.ShireMap.Find("kent");

        Assert.Same(kent, found);
    }

    [Fact]
    public void Find_ReturnsNull_WhenTheShireIsUnknown()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york"));

        Shire? found = _rig.ShireMap.Find("nowhere");

        Assert.Null(found);
    }

    [Fact]
    public void ShireOf_ReturnsTheShireTheSettlementLiesIn_WhateverItsKind()
    {
        Shire essex = ShireFixtures.Royal(
            "essex", "york", ShireFixtures.Town("t1"), ShireFixtures.Castle("c1"), ShireFixtures.Village("v1"));
        Shire kent = ShireFixtures.Royal("kent", "york", ShireFixtures.Village("v2"));
        ShireFixtures.Govern(_rig, essex, kent);

        Assert.Same(essex, _rig.ShireMap.ShireOf("t1"));
        Assert.Same(essex, _rig.ShireMap.ShireOf("c1"));
        Assert.Same(essex, _rig.ShireMap.ShireOf("v1"));
        Assert.Same(kent, _rig.ShireMap.ShireOf("v2"));
    }

    [Fact]
    public void ShireOf_ReturnsNull_WhenTheSettlementBelongsToNoShire()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")));

        Shire? shire = _rig.ShireMap.ShireOf("elsewhere");

        Assert.Null(shire);
    }

    [Fact]
    public void ShireOf_ReindexesTheSettlements_WhenTheHostReturnsANewList()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")));
        Assert.NotNull(_rig.ShireMap.ShireOf("t1"));
        Shire kent = ShireFixtures.Royal("kent", "york", ShireFixtures.Town("t1"), ShireFixtures.Town("t2"));
        ShireFixtures.Govern(_rig, kent);

        Shire? movedSettlement = _rig.ShireMap.ShireOf("t1");
        Shire? newSettlement = _rig.ShireMap.ShireOf("t2");

        Assert.Same(kent, movedSettlement);
        Assert.Same(kent, newSettlement);
    }

    [Fact]
    public void ShireOf_KeepsTheIndex_WhileTheHostReturnsTheSameList()
    {
        var shires = new List<Shire> { ShireFixtures.Royal("essex", "york", ShireFixtures.Town("t1")) };
        _rig.World.Shires = shires;
        Assert.NotNull(_rig.ShireMap.ShireOf("t1"));
        shires.Add(ShireFixtures.Royal("kent", "york", ShireFixtures.Town("t2")));

        Shire? shire = _rig.ShireMap.ShireOf("t2");

        Assert.Null(shire);
    }

    [Fact]
    public void GovernorOf_IsTheCrown_ForARoyalShire()
    {
        Shire shire = ShireFixtures.Royal("essex", "york");

        Assert.Equal("york", _rig.ShireMap.GovernorOf(shire));
    }

    [Fact]
    public void GovernorOf_IsNull_ForARoyalShireWithNoCrown()
    {
        Shire shire = ShireFixtures.Royal("essex", null);

        Assert.Null(_rig.ShireMap.GovernorOf(shire));
    }

    [Fact]
    public void GovernorOf_IsThePalatineLord_ForACountyPalatine()
    {
        Shire shire = ShireFixtures.Palatine("durham", "york", "clan_palatine");

        Assert.Equal("clan_palatine", _rig.ShireMap.GovernorOf(shire));
    }

    [Fact]
    public void GovernorOf_IsTheCrown_ForACountyPalatineWithNoPalatineLord()
    {
        Shire shire = ShireFixtures.Palatine("durham", "york", null);

        Assert.Equal("york", _rig.ShireMap.GovernorOf(shire));
    }

    [Fact]
    public void GovernorOf_IsNull_ForACountyPalatineWithNeitherLordNorCrown()
    {
        Shire shire = ShireFixtures.Palatine("durham", null, null);

        Assert.Null(_rig.ShireMap.GovernorOf(shire));
    }

    [Fact]
    public void GovernorOf_IsTheSee_ForAnEcclesiasticalShire()
    {
        Shire shire = ShireFixtures.Ecclesiastical("ely", "york", "see_ely", "Ely");

        Assert.Equal("see_ely", _rig.ShireMap.GovernorOf(shire));
    }

    [Fact]
    public void GovernorOf_IsTheCrown_ForAnEcclesiasticalShireWithNoSee()
    {
        Shire shire = ShireFixtures.Ecclesiastical("ely", "york", null, null);

        Assert.Equal("york", _rig.ShireMap.GovernorOf(shire));
    }

    [Fact]
    public void GovernorOf_IgnoresThePalatineLordAndTheSee_ForARoyalShire()
    {
        var shire = new Shire(
            "essex", "essex", JurisdictionKind.Royal, new List<ShireSeat>(), "york", "clan_palatine", "see_ely", "Ely");

        Assert.Equal("york", _rig.ShireMap.GovernorOf(shire));
    }

    [Fact]
    public void IsSee_IsTrue_ForTheSeeOfAnEcclesiasticalShire()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york"), ShireFixtures.Ecclesiastical("ely", "york", "see_ely", "Ely"));

        Assert.True(_rig.ShireMap.IsSee("see_ely"));
    }

    [Fact]
    public void IsSee_IsFalse_ForAHouseOrAnUnknownParty()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york"), ShireFixtures.Ecclesiastical("ely", "york", "see_ely", "Ely"));

        Assert.False(_rig.ShireMap.IsSee("york"));
        Assert.False(_rig.ShireMap.IsSee("nobody"));
    }

    [Fact]
    public void SeeNameOf_ReturnsTheNameOfTheSee_WhenItGovernsAShire()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Ecclesiastical("ely", "york", "see_ely", "Bishopric of Ely"));

        string? name = _rig.ShireMap.SeeNameOf("see_ely");

        Assert.Equal("Bishopric of Ely", name);
    }

    [Fact]
    public void SeeNameOf_ReturnsNull_WhenThePartyIsNoSee()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", "york"));

        string? name = _rig.ShireMap.SeeNameOf("york");

        Assert.Null(name);
    }
}
