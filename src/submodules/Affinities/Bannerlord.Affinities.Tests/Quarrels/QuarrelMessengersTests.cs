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
            _parts.Roll, _parts.Rig.Affinity, _parts.Answer, _parts.HisMans, _parts.HisHolding, _parts.Court, _parts.Settle, words,
            new QuarrelTidingWords(names, words, _parts.Rig.Affinity), names);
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
    public void Answer_AskingHisLordsMaintenance_LeavesTheQuarrelOpenForTheTalk()
    {
        _parts.Retain(QuarrelParts.Player, "warwick");
        _parts.Rig.Favour.Set(QuarrelParts.Hero, "warwick", 30);
        Manor manor = _parts.PlayersManor();
        _parts.BeaumontAndClinton(day: 10f, holdingId: manor.Id, first: QuarrelParts.Player);
        Messenger messenger = _parts.Queue.All().Single();

        MessengerAnswer answer = _desk.Answer(messenger.Id, "AskLord", QuarrelParts.Player, 11f)!.Value;

        Assert.True(answer.Answered);
        Assert.StartsWith("You will ride to warwick", answer.Outcome.Message);
        Assert.True(_parts.Roll.All().Single().AskedLord);
        Assert.Equal(20, _parts.Answer.Execute(_parts.Roll.All().Single().Id, QuarrelChoice.AskLord, QuarrelParts.Player, 12f).FavourAfter);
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
