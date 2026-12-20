using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Quarrels;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

public class SuitorMessengersTests
{
    private readonly QuarrelParts _parts = new();
    private readonly MessengerDesk _desk;

    public SuitorMessengersTests()
    {
        var campaignLookup = new CampaignLookup();
        var names = new Names(campaignLookup, _parts.Rig.ShireMap, new PlaceNames());
        var lordshipAffairs = new LordshipAffairs(
            campaignLookup, _parts.Rig.Offices, _parts.Rig.Affinity, _parts.Rig.Suitors, _parts.Rig.GoodLordship,
            _parts.Rig.SealIndenture, _parts.Rig.RetainSuitor, _parts.Rig.BreakIndenture, _parts.Rig.PromiseBond,
            new OfficesGivenBack(_parts.Rig.Offices, new Notifier(NullLogger<Notifier>.Instance), names), names, _parts.Rig.TalkOfTheShire);
        _desk = new MessengerDesk(
            _parts.Queue, _parts.Post, new IMessengerMatter[] { new SuitorMessengers(_parts.SuitorMessenger, lordshipAffairs, names) });

        _parts.Rig.World.PeerageByClan[QuarrelParts.Player] = Dignity.Baron;
        _parts.Rig.World.Houses.Clear();
        _parts.Rig.World.AddHouse("beauchamp", "richard");
        _parts.Rig.StandingLadder.Place("richard", Dignity.Knight, 0f);
    }

    [Fact]
    public void Show_AHouseSeekingTheFee_SaysTheFee_AndOffersToTakeRefuseOrLetItWait()
    {
        _parts.SuitorMessenger.Send(QuarrelParts.Player, 7f);

        MessengerShown shown = _desk.Next(QuarrelParts.Player, 7f)!.Value.Shown;

        Assert.Equal("A house seeks your fee", shown.Title);
        Assert.StartsWith("beauchamp sends to say they would wear your livery, for a fee of ", shown.Text);
        Assert.StartsWith("Take beauchamp into your livery: for ", shown.Choices[0].Label);
        Assert.Equal(new[] { "Refuse beauchamp", "Let beauchamp wait: they stay among the houses that would take your fee" },
            shown.Choices.Skip(1).Select(choice => choice.Label));
    }

    [Fact]
    public void Answer_Refuse_KeepsTheHouseAwayForFourWeeks_AndTheMessengerGoes()
    {
        Messenger messenger = _parts.SuitorMessenger.Send(QuarrelParts.Player, 7f)!;

        MessengerAnswer answer = _desk.Answer(messenger.Id, SuitorMessengers.Refuse, QuarrelParts.Player, 7f)!.Value;

        Assert.True(answer.Answered);
        Assert.Equal("You refuse beauchamp.", answer.Outcome.Message);
        Assert.Equal(7f, _parts.Queue.Refused("beauchamp"));
        Assert.Empty(_parts.Queue.All());
    }

    [Fact]
    public void Show_GreysTake_WithTheReason_WhenThePlayerCannotShowASeasonsFee()
    {
        _parts.Rig.World.Gold[QuarrelParts.Hero] = 0;
        _parts.SuitorMessenger.Send(QuarrelParts.Player, 7f);

        MessengerChoice take = _desk.Next(QuarrelParts.Player, 7f)!.Value.Shown.Choices.First();

        Assert.False(take.IsOpen);
        Assert.StartsWith("You cannot show them a season's fee: ", take.Hint);
        Assert.Equal("you cannot show them a season's fee", take.ShortReason);
    }

    [Fact]
    public void Answer_Wait_KeepsTheHouseFromSendingAgainForFourWeeks()
    {
        Messenger messenger = _parts.SuitorMessenger.Send(QuarrelParts.Player, 7f)!;

        MessengerAnswer answer = _desk.Answer(messenger.Id, SuitorMessengers.Wait, QuarrelParts.Player, 7f)!.Value;

        Assert.True(answer.Answered);
        Assert.Equal(7f, _parts.Queue.ToldToWait("beauchamp"));
        Assert.Null(_parts.SuitorMessenger.Send(QuarrelParts.Player, 34f, evenIfTooSoon: true));
        Assert.NotNull(_parts.SuitorMessenger.Send(QuarrelParts.Player, 35f));
    }

    [Fact]
    public void Next_SendsAwayUnheard_AHouseThatNoLongerSeeksTheFee()
    {
        _parts.SuitorMessenger.Send(QuarrelParts.Player, 7f);
        _parts.Rig.World.RealmByClan["beauchamp"] = "scotland";

        Assert.Null(_desk.Next(QuarrelParts.Player, 7f));
        Assert.Empty(_parts.Queue.All());
    }
}
