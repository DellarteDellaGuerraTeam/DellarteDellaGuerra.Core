using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class OfficesGivenBackTests
{
    private readonly Rig _rig = new();
    private readonly OfficesGivenBack _officesGivenBack;

    public OfficesGivenBackTests()
    {
        _officesGivenBack = new OfficesGivenBack(
            _rig.Offices, new Notifier(NullLogger<Notifier>.Instance), new AffairsParts(_rig).Names);
    }

    [Fact]
    public void Tiding_NamesTheOffice_WhenTheHouseHeldOneOfHisGift()
    {
        Give("jp-dorset", OfficeKind.JusticeOfThePeace, "Dorset", "beaumont", "player");

        Assert.Equal(
            "beaumont gives up the office of Justice of the Peace of Dorset.",
            _officesGivenBack.Tiding(_officesGivenBack.Note("player"), "beaumont"));
    }

    [Fact]
    public void Tiding_CountsTheOffices_WhenTheHouseHeldSeveralOfHisGift()
    {
        Give("jp-dorset", OfficeKind.JusticeOfThePeace, "Dorset", "beaumont", "player");
        Give("jp-wiltshire", OfficeKind.JusticeOfThePeace, "Wiltshire", "beaumont", "player");

        Assert.Equal(
            "beaumont gives up the 2 offices you gave them.",
            _officesGivenBack.Tiding(_officesGivenBack.Note("player"), "beaumont"));
    }

    [Fact]
    public void Tiding_IsNull_WhenTheHouseHeldNothingOfHisGift()
    {
        Give("jp-dorset", OfficeKind.JusticeOfThePeace, "Dorset", "beaumont", "courtenay");

        Assert.Null(_officesGivenBack.Tiding(_officesGivenBack.Note("player"), "beaumont"));
    }

    [Fact]
    public void Tiding_StillNamesTheOffice_WhenTheRoundHasEmptiedItSinceItWasNoted()
    {
        Give("jp-dorset", OfficeKind.JusticeOfThePeace, "Dorset", "beaumont", "player");
        var noted = _officesGivenBack.Note("player");

        _rig.OfficeRegister.VacateGiftsOf("beaumont", "player");

        Assert.Equal("beaumont gives up the office of Justice of the Peace of Dorset.", _officesGivenBack.Tiding(noted, "beaumont"));
    }

    [Fact]
    public void WithTheLivery_NamesTheOfficeACastOffHouseGivesBack()
    {
        Give("jp-dorset", OfficeKind.JusticeOfThePeace, "Dorset", "beaumont", "player");

        Assert.Equal(
            "They give back your livery and the office of Justice of the Peace of Dorset.",
            _officesGivenBack.WithTheLivery(_rig.Offices.HeldBy("beaumont")));
    }

    [Fact]
    public void WithTheLivery_IsTheLiveryAlone_WhenTheCastOffHouseHeldNoOfficeOfHisGift()
    {
        Assert.Equal("They give back your livery.", _officesGivenBack.WithTheLivery(new List<Office>()));
    }

    private void Give(string officeId, OfficeKind kind, string seatId, string holderClanId, string patronId)
    {
        // A shire office is named for its shire, so no settlement need be looked up.
        _rig.Offices.Save(new Office(officeId, kind, seatId, seatId, holderClanId, patronId, 1f));
    }
}
