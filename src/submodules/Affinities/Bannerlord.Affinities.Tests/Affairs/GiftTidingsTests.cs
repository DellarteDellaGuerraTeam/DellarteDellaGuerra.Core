using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class GiftTidingsTests
{
    private const string Player = "player";

    private readonly Rig _rig = new();
    private readonly GiftTidings _giftTidings;

    public GiftTidingsTests()
    {
        var campaignLookup = new CampaignLookup();
        _giftTidings = new GiftTidings(
            campaignLookup, _rig.Affinity, new Notifier(NullLogger<Notifier>.Instance),
            new Names(campaignLookup, _rig.ShireMap, new PlaceNames()));
        _rig.Indentures.Save(new Indenture("berkeley", Player, 3500, 0f));
        _rig.Indentures.Save(new Indenture("blount", Player, 2000, 0f));
    }

    [Fact]
    public void Wording_NamesTheOfficeAndItsHolder_WhenOneOfficeOfHisGiftPassesWithItsSeat()
    {
        string? tiding = _giftTidings.Wording(Player, new[] { Lost("Essex", "berkeley") });

        Assert.Equal(
            "An office of your gift has passed from you with its seat and falls vacant: "
            + "Justice of the Peace of Essex, held by your retainer berkeley.",
            tiding);
    }

    [Fact]
    public void Wording_NamesEachOfficeAndItsHolder_WhenFewPass()
    {
        string? tiding = _giftTidings.Wording(Player, new[] { Lost("Essex", "berkeley"), Lost("Kent", "percy") });

        Assert.Equal(
            "2 offices of your gift have passed from you with their seats and fall vacant: "
            + "Justice of the Peace of Essex, held by your retainer berkeley; Justice of the Peace of Kent, held by percy.",
            tiding);
    }

    [Fact]
    public void Wording_CountsTheOfficesWithTheirPlacesAndNamesTheRetainers_WhenManyPass()
    {
        string? tiding = _giftTidings.Wording(
            Player,
            new[] { Lost("Essex", "berkeley"), Lost("Kent", "blount"), Lost("Surrey", "percy"), Lost("Sussex", "berkeley") });

        Assert.Equal(
            "4 offices of your gift have passed from you with Essex, Kent, Surrey and Sussex, and fall vacant. "
            + "berkeley and blount, your retainers, lose what you gave them.",
            tiding);
    }

    [Fact]
    public void Wording_IsNull_WhenNoOfficeOfHisGiftPassedWithItsSeat()
    {
        var anotherPatrons = new Vacancy(Office("Essex", "berkeley", "percy"), VacancyReason.NewPatron);
        var termEnded = new Vacancy(Office("Kent", "berkeley", Player), VacancyReason.TermEnded);

        Assert.Null(_giftTidings.Wording(Player, new[] { anotherPatrons, termEnded }));
    }

    private static Vacancy Lost(string shireId, string holderClanId) =>
        new(Office(shireId, holderClanId, Player), VacancyReason.NewPatron);

    private static Office Office(string shireId, string holderClanId, string patronId) =>
        new("justice-" + shireId, OfficeKind.JusticeOfThePeace, shireId, shireId, holderClanId, patronId, 1f);
}
