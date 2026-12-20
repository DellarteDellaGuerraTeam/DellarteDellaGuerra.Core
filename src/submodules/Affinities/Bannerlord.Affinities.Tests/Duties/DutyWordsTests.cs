using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class DutyWordsTests
{
    private readonly DutyRig _duty = new();
    private readonly DutyWordsParts _parts;
    private readonly Office _sheriff;

    public DutyWordsTests()
    {
        _parts = new DutyWordsParts(_duty);
        _sheriff = _duty.MakeSheriff();
    }

    private static Duty DutyOf(DutyKind kind, string? placeId = "warwick", int amount = 0) =>
        new(DutyRig.Sheriff, kind, 3f, 13f, placeId, amount);

    [Theory]
    [InlineData(DutyKind.HoldCountyCourt, "warwick", 0, "hold the county court at warwick")]
    [InlineData(DutyKind.HoldSessions, "warwick", 0, "hold the sessions of the peace at warwick")]
    [InlineData(DutyKind.HoldManorCourt, "stoneleigh", 0, "hold the manor court at stoneleigh")]
    [InlineData(DutyKind.GatherRents, "stoneleigh", 0, "see the lord's rents gathered at stoneleigh")]
    [InlineData(DutyKind.AuditAccounts, "warwick", 0, "audit the accounts at warwick")]
    [InlineData(DutyKind.VictualHousehold, "warwick", 20, "victual the household at warwick with 20 measures of food")]
    [InlineData(DutyKind.StrengthenGarrison, "kenilworth", 10, "leave 10 men in the garrison of kenilworth")]
    [InlineData(DutyKind.SeeToWalls, "kenilworth", 1000, "see to the walls of kenilworth")]
    [InlineData(DutyKind.TakeOutlaw, null, 0, "take an outlaw in warwickshire by beating a band of ten or more outlaws there")]
    [InlineData(DutyKind.KeepThePeace, null, 0, "keep the peace of warwickshire by beating a band of ten or more outlaws there")]
    [InlineData(DutyKind.RideTheMarch, null, 0, "ride the march of warwickshire and beat a band of ten or more outlaws or the realm's enemies there")]
    public void Task_SaysWhatTheDutyAsks(DutyKind kind, string? placeId, int amount, string expected)
    {
        Assert.Equal(expected, _parts.DutyWords.Task(DutyOf(kind, placeId, amount), _sheriff));
    }

    [Fact]
    public void MenuOption_NamesTheDutyAndTheOffice()
    {
        Assert.Equal("Hold the county court (your duty as Sheriff of warwickshire)",
            _parts.DutyWords.MenuOption(DutyOf(DutyKind.HoldCountyCourt), _sheriff));
    }

    [Fact]
    public void RowOfTheOfficesPage_SaysTheDay_WhatItEarns_AndWhatLeavingItCosts()
    {
        Duty duty = DutyOf(DutyKind.HoldCountyCourt);

        Assert.Equal("Duty: hold the county court at warwick", _parts.DutyWords.RowTitle(duty, _sheriff));
        Assert.Equal(
            "Before day 13, as Sheriff of warwickshire. Done, it earns 4 favour with york and 600 denars; left undone, "
            + "it costs 6 favour. 2 duties left undone in a row lose the office.",
            _parts.DutyWords.RowDetail(duty, _sheriff, DutyRig.Crown, 0));
        Assert.EndsWith("You let the last one lapse: leave this one too and you lose the office.",
            _parts.DutyWords.RowDetail(duty, _sheriff, DutyRig.Crown, 1));
    }

    [Fact]
    public void Stakes_SpeaksOfThePerquisitesAlone_WhenNobodysFavourIsMoved()
    {
        Assert.Equal("Done, it pays 600 denars.", _parts.DutyWords.Stakes(_sheriff, null));
    }
}
