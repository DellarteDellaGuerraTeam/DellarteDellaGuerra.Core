using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Quarrels;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class QuarrelMessengersTests
{
    private readonly QuarrelParts _parts = new();
    private readonly MessengerDesk _desk;

    public QuarrelMessengersTests()
    {
        var names = new Names(new CampaignLookup(), _parts.Rig.ShireMap, new PlaceNames());
        QuarrelWords words = _parts.Words();
        var quarrelMessengers = new QuarrelMessengers(
            _parts.Roll, _parts.Rig.Affinity, _parts.Answer, _parts.HisMans, _parts.HisHolding, _parts.Court, _parts.Settle,
            _parts.Withheld, _parts.Rules, words,
            new QuarrelTidingWords(names, words, _parts.Rig.Affinity, new QuarrelRules()), names);
        _desk = new MessengerDesk(_parts.Queue, _parts.Post, new IMessengerMatter[] { quarrelMessengers });
    }

    [Fact]
    public void Next_ShowsTheMessengerOfHisMansQuarrel_WithAChoiceForEachWay()
    {
        _parts.Retain("beaumont", QuarrelParts.Player);
        _parts.BeaumontAndClinton(day: 10f);

        (Messenger messenger, MessengerShown shown) = _desk.Next(QuarrelParts.Player, 10f)!.Value;

        Assert.Equal(MessengerKind.HisManAtLaw, messenger.Kind);
        Assert.Equal("A messenger from beaumont", shown.Title);
        Assert.Equal(new[] { "Maintain", "LoveDay", "LeaveToTheLaw" }, shown.Choices.Select(choice => choice.Id));
        Assert.Equal("Not yet", shown.Leave);
    }

    [Fact]
    public void Answer_MaintainingHisMan_SettlesTheQuarrel_TellsIt_AndTheMessengerGoes()
    {
        _parts.Retain("beaumont", QuarrelParts.Player);
        _parts.BeaumontAndClinton(day: 10f);
        Messenger messenger = _parts.Queue.All().Single();

        MessengerAnswer answer = _desk.Answer(messenger.Id, "Maintain", QuarrelParts.Player, 11f)!.Value;

        Assert.True(answer.Answered);
        Assert.StartsWith("You maintain beaumont at law", answer.Outcome.Message);
        Assert.Empty(_parts.Queue.All());
        Assert.Empty(_parts.Roll.All());
    }

    [Fact]
    public void Answer_AChoiceRefused_KeepsTheMessenger_AndHeComesAgainTomorrow()
    {
        _parts.Retain("beaumont", QuarrelParts.Player);
        _parts.BeaumontAndClinton(day: 10f);
        _parts.Rig.World.Gold[QuarrelParts.Hero] = 0;
        Messenger messenger = _parts.Queue.All().Single();

        MessengerAnswer answer = _desk.Answer(messenger.Id, "Maintain", QuarrelParts.Player, 11f)!.Value;

        Assert.False(answer.Answered);
        Assert.Equal("You have not the gold.", answer.Outcome.Message);
        Assert.Null(_desk.Next(QuarrelParts.Player, 11.5f));
        Assert.NotNull(_desk.Next(QuarrelParts.Player, 12f));
    }

    [Fact]
    public void Answer_AskingHisLordsMaintenance_LeavesTheQuarrelOpenForTheTalk_AndTheMessengerWaits()
    {
        Messenger messenger = HisHoldingDisputed();

        MessengerAnswer answer = _desk.Answer(messenger.Id, "AskLord", QuarrelParts.Player, 11f)!.Value;

        Assert.False(answer.Answered);
        Assert.StartsWith("You will ride to warwick", answer.Outcome.Message);
        Assert.True(_parts.Roll.All().Single().AskedLord);
        Assert.Equal(14f, _parts.Queue.All().Single().ShowAfterDay);
        Assert.Null(_desk.Next(QuarrelParts.Player, 13f));
        Assert.Equal(20, _parts.Answer.Execute(_parts.Roll.All().Single().Id, QuarrelChoice.AskLord, QuarrelParts.Player, 12f).FavourAfter);
    }

    [Fact]
    public void Next_TheMessengerComesAgain_WhileHeWaitsOnHisLord_OfferingToSueOrLetItLie()
    {
        Messenger messenger = HisHoldingDisputed();
        _desk.Answer(messenger.Id, "AskLord", QuarrelParts.Player, 11f);

        MessengerShown shown = _desk.Next(QuarrelParts.Player, 14f)!.Value.Shown;

        Assert.Equal(new[] { "Sue", "LetItLie" }, shown.Choices.Select(choice => choice.Id));
        Assert.Equal("I still wait on warwick", shown.Leave);
        Assert.Equal(3f, shown.LeaveHoldDays);
        Assert.StartsWith("The messenger comes again: do you still wait", shown.Text);
        Assert.True(_parts.Roll.All().Single().AskedLord);
    }

    [Fact]
    public void Recall_CallsTheMessengerBackAtOnce_AndSuingThenClearsTheAsking()
    {
        Messenger messenger = HisHoldingDisputed();
        _desk.Answer(messenger.Id, "AskLord", QuarrelParts.Player, 11f);

        Assert.True(_desk.Recall(messenger.Id, 12f));
        Assert.NotNull(_desk.Next(QuarrelParts.Player, 12f));

        MessengerAnswer answer = _desk.Answer(messenger.Id, "Sue", QuarrelParts.Player, 12f)!.Value;

        Assert.True(answer.Answered);
        Assert.Empty(_parts.Roll.All());
    }

    [Fact]
    public void Next_TheMessengerComesBackByHimself_WhenHisLordCanNoLongerHelp_AndTheAskingIsGivenUp()
    {
        Messenger messenger = HisHoldingDisputed();
        _desk.Answer(messenger.Id, "AskLord", QuarrelParts.Player, 11f);
        _parts.Rig.World.HeldHeroes.Add("richard_neville");

        MessengerShown shown = _desk.Next(QuarrelParts.Player, 14f)!.Value.Shown;

        Assert.False(_parts.Roll.All().Single().AskedLord);
        Assert.StartsWith("The messenger comes again, for your lord cannot help you now: warwick is held a prisoner", shown.Text);
        Assert.False(shown.Choices.Single(choice => choice.Id == "AskLord").IsOpen);
        Assert.True(shown.Choices.Single(choice => choice.Id == "Sue").IsOpen);
    }

    [Fact]
    public void Show_HisHoldingDisputed_SaysWhatIsWithheld_AndWhatBecomesOfIt()
    {
        Messenger messenger = HisHoldingDisputed();

        MessengerShown shown = _desk.Show(messenger, QuarrelParts.Player, 15f)!;

        Assert.Contains("Its rents are withheld while the quarrel lasts: 50 denars so far. Win, and what was withheld is paid to you; "
                        + "lose, let it lie or leave it unanswered, and it is forfeit, and clinton keeps the rents a further 28 days.", shown.Text);
    }

    [Fact]
    public void Show_AQuarrelBeforeHisCourt_SaysWhetherItServesAsTheCourtDue()
    {
        _parts.Duty.MakeSheriff();
        Quarrel quarrel = _parts.BeaumontAndClinton(day: 10f);
        Messenger messenger = _parts.Queue.All().Single();

        Assert.Contains("It earns you nothing but their regard.", _desk.Show(messenger, QuarrelParts.Player, 10f)!.Text);

        _parts.Duty.Duties.Save(new Bannerlord.Affinities.Domain.Duties.Duty(
            Bannerlord.Affinities.Tests.DutiesTests.DutyRig.Sheriff, Bannerlord.Affinities.Domain.Duties.DutyKind.HoldCountyCourt, 8f, 18f, "warwick"));

        Assert.Contains("This will serve as your county court.", _desk.Show(messenger, QuarrelParts.Player, 10f)!.Text);
        Assert.Equal(quarrel.Id, _parts.Roll.All().Single().Id);
    }

    private Messenger HisHoldingDisputed()
    {
        _parts.Retain(QuarrelParts.Player, "warwick");
        _parts.Rig.Favour.Set(QuarrelParts.Hero, "warwick", 30);
        Manor manor = _parts.PlayersManor();
        _parts.BeaumontAndClinton(day: 10f, holdingId: manor.Id, first: QuarrelParts.Player);

        return _parts.Queue.All().Single();
    }

    [Fact]
    public void Next_SendsAwayUnheard_AMessengerWhoseQuarrelIsOver()
    {
        _parts.Retain("beaumont", QuarrelParts.Player);
        Quarrel quarrel = _parts.BeaumontAndClinton(day: 10f);
        _parts.Roll.Remove(quarrel.Id);

        Assert.Null(_desk.Next(QuarrelParts.Player, 10f));
        Assert.Empty(_parts.Queue.All());
    }
}
