using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class LandWordsTests
{
    private const string Player = "player";

    private readonly Rig _rig = new();
    private readonly TalkWordsParts _parts;
    private readonly LandWords _landWords = new();

    public LandWordsTests()
    {
        _parts = new TalkWordsParts(_rig);
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Royal("Warwickshire", "lancaster", ShireFixtures.Town("warwick_town"), ShireFixtures.Village("kenilworth")));
        _rig.World.LordBySettlement["kenilworth"] = "clarence";
        _rig.World.LordBySettlement["warwick_town"] = "clarence";
        _rig.Offices.Save(new Office("kenilworth:Bailiff", OfficeKind.Bailiff, "kenilworth", "Warwickshire"));
        _rig.Offices.Save(new Office("warwick_town:Steward", OfficeKind.Steward, "warwick_town", "Warwickshire", "grey", "clarence"));
        _rig.Offices.Save(new Office("Warwickshire:Sheriff", OfficeKind.Sheriff, "Warwickshire", "Warwickshire", "beaumont", "lancaster"));
    }

    private string Answer(string settlementId) => _landWords.Answer(_parts.LandFactsReader.Read(settlementId, Player));

    [Fact]
    public void Answer_ForAVillage_NamesItsLordTheHoldersOfItsManorsItsEmptyBailiwickAndTheSheriff()
    {
        foreach (string holder in new[] { "a", "b", "c", "d" })
        {
            _rig.Manors.Save(new Manor("m_" + holder, "Manor " + holder, "kenilworth", holder, 600, false));
        }

        Assert.Equal(
            "kenilworth is clarence's land. Its manors are held by a, b, c and 1 more. "
            + "There is no Bailiff of kenilworth now; the place is clarence's to give. The sheriff of Warwickshire is beaumont.",
            Answer("kenilworth"));
    }

    [Fact]
    public void Answer_ForATown_SpeaksOfNoManors_AndNamesItsSteward()
    {
        Assert.Equal(
            "warwick_town is clarence's land. grey is Steward of warwick_town. The sheriff of Warwickshire is beaumont.",
            Answer("warwick_town"));
    }

    [Fact]
    public void Answer_SaysFirstWhatThePlayerHoldsThereHimself()
    {
        _rig.Manors.Save(new Manor("hall", "Hall manor", "kenilworth", Player, 600, false));
        _rig.Offices.Save(new Office("kenilworth:Bailiff", OfficeKind.Bailiff, "kenilworth", "Warwickshire", Player, "clarence"));

        Assert.StartsWith(
            "You hold Hall manor here yourself. You hold the office of Bailiff of kenilworth here yourself. kenilworth is clarence's land.",
            Answer("kenilworth"));
    }

    [Fact]
    public void Answer_NeverNamesThePlayersHouseToHisFace()
    {
        _rig.World.LordBySettlement["kenilworth"] = Player;
        _rig.Manors.Save(new Manor("hall", "Hall manor", "kenilworth", Player, 600, false));
        _rig.Manors.Save(new Manor("mill", "Mill manor", "kenilworth", "grey", 600, false));
        _rig.Offices.Save(new Office("kenilworth:Bailiff", OfficeKind.Bailiff, "kenilworth", "Warwickshire", Player, "clarence"));
        _rig.Offices.Save(new Office("Warwickshire:Sheriff", OfficeKind.Sheriff, "Warwickshire", "Warwickshire", Player, "lancaster"));

        Assert.Equal(
            "You hold Hall manor here yourself. You hold the office of Bailiff of kenilworth here yourself. kenilworth is your own land. "
            + "Its other manors are held by grey. You are the sheriff of Warwickshire.",
            Answer("kenilworth"));
    }

    [Fact]
    public void Answer_SaysTheLandIsTheChurchs_OnChurchLand()
    {
        ShireFixtures.Govern(
            _rig, ShireFixtures.Ecclesiastical("Durham", "lancaster", "see_durham", "the Bishop of Durham", ShireFixtures.Village("auckland")));
        _rig.World.ChurchVillages.Add("auckland");

        Assert.StartsWith("auckland is church land, the Bishop of Durham's.", Answer("auckland"));
    }
}
