using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Offices;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class DutyChoiceWordsTests
{
    private readonly DutyRig _duty = new();
    private readonly DutyWordsParts _parts;

    public DutyChoiceWordsTests()
    {
        _parts = new DutyWordsParts(_duty);
    }

    private (Duty Duty, Office Office) Laid(OfficeKind officeKind, string seatId, DutyKind kind)
    {
        Office office = _duty.Appoint(seatId + ":" + officeKind, officeKind, seatId);
        Duty duty = _duty.Lay.Execute(office, _duty.Round.CycleOf(office, 1f), DutyRig.Player, 1f, kind)!;

        return (duty, office);
    }

    private IReadOnlyList<string> Labels(Duty duty, Office office) =>
        _duty.Options.Of(duty, office, DutyRig.Hero).Select(option => _parts.DutyChoiceWords.Label(option, duty, DutyRig.Crown)).ToList();

    [Fact]
    public void Text_SetsOutTheDuty_ItsDay_AndTheCase()
    {
        (Duty duty, Office office) = Laid(OfficeKind.Sheriff, DutyRig.Shire, DutyKind.HoldCountyCourt);

        Assert.Equal("Sheriff of warwickshire: Hold the county court", _parts.DutyChoiceWords.Title(office, duty));
        Assert.Equal(
            "Your duty as Sheriff of warwickshire is to hold the county court at warwick, before day 11. Beaumont and clinton "
            + "are at law over the mill at warwick. The right seems to lie with beaumont. What will you do?",
            _parts.DutyChoiceWords.Text(office, duty));
    }

    [Fact]
    public void Label_OfTheRolls_SaysWhatKeepingThemTrueEarns_AndWhatPickingsPay()
    {
        (Duty duty, Office office) = Laid(OfficeKind.Steward, "warwick", DutyKind.AuditAccounts);

        Assert.Equal(new[]
        {
            "Keep the rolls true: 400 denars, +4 favour with york.",
            "Take your pickings from the rolls: 800 denars, no favour with york; take them often and you will be known to be corrupt."
        }, Labels(duty, office));
    }

    [Fact]
    public void Label_OfPickings_WarnsOfTheFavourTheyWouldCost_WhenTheyWouldMakeAHabit()
    {
        (Duty duty, Office office) = Laid(OfficeKind.Steward, "warwick", DutyKind.AuditAccounts);
        _duty.Judgements.Of(office.Id).Add(true);

        Assert.Equal(
            "Take your pickings from the rolls: 800 denars, and you will be known to be corrupt in this office: -8 favour with york.",
            Labels(duty, office).Last());
    }

    [Fact]
    public void Label_OfFoodAndMen_SaysHowManyAreAsked_AndHowManyThePlayerHas_WithTheReasonWhenTooFew()
    {
        (Duty food, Office steward) = Laid(OfficeKind.Steward, "warwick", DutyKind.VictualHousehold);
        (Duty men, Office constable) = Laid(OfficeKind.Constable, "kenilworth", DutyKind.StrengthenGarrison);
        _duty.Provisions.Food[DutyRig.Hero] = 7;
        _duty.Provisions.Men[DutyRig.Hero] = 3;
        DutyOption foodOption = _duty.Options.Of(food, steward, DutyRig.Hero).Single();
        DutyOption menOption = _duty.Options.Of(men, constable, DutyRig.Hero).Single();

        Assert.Equal("Hand over 20 measures of food (you have 7): 400 denars, +4 favour with york.", Labels(food, steward).Single());
        Assert.Equal("You carry 7 measures of food; 20 are asked.", _parts.DutyChoiceWords.Hint(foodOption, food));
        Assert.Equal("Leave your 10 least seasoned men (you have 3 to spare): 400 denars, +4 favour with york.", Labels(men, constable).Single());
        Assert.Equal("You have 3 common soldiers to spare, and 10 are asked. Your companions, the wounded and prisoners are not given.",
            _parts.DutyChoiceWords.Hint(menOption, men));
    }

    [Fact]
    public void Label_OfTheWalls_SaysWhatPayingCosts_AndThatReportingEarnsNoFavour()
    {
        (Duty duty, Office office) = Laid(OfficeKind.Constable, "kenilworth", DutyKind.SeeToWalls);
        _duty.Rig.World.Gold[DutyRig.Hero] = 600;
        DutyOption pay = _duty.Options.Of(duty, office, DutyRig.Hero).First();

        Assert.Equal(new[]
        {
            "Pay the 1000 denars of the repair yourself, which go to the works of kenilworth: 400 denars from the office, +4 favour with york.",
            "Report the cost to york and leave the walls as they are: 400 denars, no favour with york."
        }, Labels(duty, office));
        Assert.Equal("The repair costs 1000 denars, and you have 600.", _parts.DutyChoiceWords.Hint(pay, duty));
    }

    [Fact]
    public void Text_SaysNothingOfTheLord_WhenHeNoLongerLeans()
    {
        _duty.Retain(DutyRig.Player, "beauchamp");
        _duty.Retain("clinton", "beauchamp");
        (Duty duty, Office office) = Laid(OfficeKind.Sheriff, DutyRig.Shire, DutyKind.HoldCountyCourt);

        Assert.Contains("beauchamp would see his man clinton win.", _parts.DutyChoiceWords.Text(office, duty));
        Assert.DoesNotContain("beauchamp", _parts.DutyChoiceWords.Text(office, duty, lordLeans: false));
    }

    [Fact]
    public void Done_TellsWhatTheDutyBrought()
    {
        (Duty _, Office office) = Laid(OfficeKind.Constable, "kenilworth", DutyKind.SeeToWalls);

        DutyResult result = _duty.Do.Execute(DutyRig.Hero, DutyRig.Player, office.Id, DutyChoice.Pay, 2f);

        Assert.Equal(
            "Your duty as Constable of kenilworth is done. You pay 1000 denars. You receive 400 denars. Your favour with york is now 4.",
            _parts.DutyChoiceWords.Done(result));
    }

    [Fact]
    public void Done_NamesWhomTheJudgementFoundFor()
    {
        (Duty _, Office office) = Laid(OfficeKind.Sheriff, DutyRig.Shire, DutyKind.HoldCountyCourt);

        DutyResult result = _duty.Do.Execute(DutyRig.Hero, DutyRig.Player, office.Id, DutyChoice.ForSecond, 2f);

        Assert.StartsWith("Your duty as Sheriff of warwickshire is done: you find for clinton. You receive 1100 denars.",
            _parts.DutyChoiceWords.Done(result));
    }

    [Fact]
    public void Refusal_SaysWhyTheDutyWasNotDone()
    {
        (Duty _, Office office) = Laid(OfficeKind.Steward, "warwick", DutyKind.VictualHousehold);

        DutyResult tooLittle = _duty.Do.Execute(DutyRig.Hero, DutyRig.Player, office.Id, DutyChoice.HandOver, 2f);
        DutyResult noDuty = _duty.Do.Execute(DutyRig.Hero, DutyRig.Player, "nothing", DutyChoice.HandOver, 2f);

        Assert.Equal("You carry 0 measures of food; 20 are asked.", _parts.DutyChoiceWords.Refusal(tooLittle));
        Assert.Equal("You have no duty of that office to do.", _parts.DutyChoiceWords.Refusal(noDuty));
    }
}
