using Bannerlord.Affinities.Domain.Duties;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class CaseWordsTests
{
    private readonly DutyRig _duty = new();
    private readonly DutyWordsParts _parts;

    public CaseWordsTests()
    {
        _parts = new DutyWordsParts(_duty);
        _duty.MakeSheriff();
    }

    private CourtCase Case(string? second = "clinton") =>
        _duty.Cases.Make("beaumont", second, "mill", "stoneleigh", true, DutyRig.Player);

    [Fact]
    public void Describe_SaysWhoIsAtLawOverWhat_AndWithWhomTheRightSeemsToLie()
    {
        Assert.Equal("Beaumont and clinton are at law over the mill at stoneleigh. The right seems to lie with beaumont.",
            _parts.CaseWords.Describe(Case()));
        Assert.Equal(
            "Beaumont and the commons of stoneleigh are at law over the mill at stoneleigh. The right seems to lie with beaumont.",
            _parts.CaseWords.Describe(Case(second: null)));
    }

    [Fact]
    public void Describe_SaysWhatThePlayersLordWouldHaveOfIt()
    {
        _duty.Retain(DutyRig.Player, "beauchamp");
        _duty.Retain("clinton", "beauchamp");

        Assert.EndsWith("beauchamp would see his man clinton win.", _parts.CaseWords.Describe(Case()));
    }

    [Fact]
    public void Judgement_AsTheRightLies_SaysTheFavourItEarns_AndWhoThinksTheLessOfThePlayer()
    {
        CourtCase courtCase = Case();

        Assert.Equal(
            "Find for beaumont, with whom the right lies: +4 favour with york, 600 denars from the office; clinton thinks the less of you.",
            _parts.CaseWords.Judgement(courtCase, _duty.Judge.Stakes(courtCase, true), DutyRig.Crown, 600));
    }

    [Fact]
    public void Judgement_AgainstTheRight_SaysTheDouceur_AndThatTheShireWillTalk()
    {
        CourtCase courtCase = Case();

        Assert.Equal(
            "Find for clinton, against the right: clinton pays you 500 denars and thinks the better of you, 600 denars from the office; "
            + "beaumont thinks the less of you; the shire will talk of it.",
            _parts.CaseWords.Judgement(courtCase, _duty.Judge.Stakes(courtCase, false), DutyRig.Crown, 600));
    }

    [Fact]
    public void Judgement_AgainstTheRight_WarnsOfTheHabit_AndWhatTheLordWouldHave()
    {
        _duty.Judgements.Of(DutyRig.Sheriff).Add(true);
        _duty.Retain(DutyRig.Player, "beauchamp");
        _duty.Retain("clinton", "beauchamp");
        CourtCase courtCase = Case();

        string said = _parts.CaseWords.Judgement(
            courtCase, _duty.Judge.Stakes(courtCase, false, DutyRig.Player, DutyRig.Sheriff), DutyRig.Crown, 600);

        Assert.Contains("you are known to be corrupt in this office: -8 favour with york", said);
        Assert.EndsWith("beauchamp sees his man win: +5 favour with him.", said);
    }

    [Fact]
    public void Judgement_SoldToAHouseWithNoGold_SaysItOffersNothing()
    {
        _duty.Rig.World.Gold["will_clinton"] = 0;
        CourtCase courtCase = Case();

        Assert.StartsWith(
            "Find for clinton, against the right: clinton offers you nothing for it, but thinks the better of you, 600 denars",
            _parts.CaseWords.Judgement(courtCase, _duty.Judge.Stakes(courtCase, false), DutyRig.Crown, 600));
    }

    [Fact]
    public void Describe_WhenTheLordsOwnHouseIsAParty_SaysHeWouldSeeHisOwnCauseWin()
    {
        _duty.Retain(DutyRig.Player, "clinton");

        Assert.EndsWith("clinton would see his own cause win.", _parts.CaseWords.Describe(Case()));
    }

    [Fact]
    public void Describe_WhenTheLordNoLongerLeans_SaysNothingOfHim()
    {
        _duty.Retain(DutyRig.Player, "beauchamp");
        _duty.Retain("clinton", "beauchamp");

        Assert.EndsWith("The right seems to lie with beaumont.", _parts.CaseWords.Describe(Case(), lordLeans: false));
    }
}
