using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Tests.AffairsTests;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.MusteringTests;

public class MusterAffairsTests
{
    private readonly MusterParts _parts = new(new Rig());
    private readonly MusterWords _musterWords;
    private readonly MusterAffairs _musterAffairs;

    public MusterAffairsTests()
    {
        _musterWords = new MusterWords(new AffairsParts(_parts.Rig).Names, new FakeCalendar(), new AddressWords());
        _musterAffairs = new MusterAffairs(
            _parts.CallMuster, _parts.EndMuster, _parts.Roll, _parts.Roll, _parts.Rig.Affinity, _musterWords, _parts.Rules);
    }

    [Fact]
    public void CallAll_SendsRidersToEveryRetainer_AndSaysUntilWhen()
    {
        _parts.Lord("player", "beaumont", "clinton");

        Outcome outcome = _musterAffairs.CallAll("player", 10f);

        Assert.True(outcome.Succeeded);
        Assert.Equal("Riders go out to your 2 retainers, beaumont and clinton. They will ride with you until day 24.", outcome.Message);
    }

    [Fact]
    public void WhyNotCallAll_SaysWhenTheNextCallCanGoOut_WithinTwentyEightDays()
    {
        _parts.Lord("player", "beaumont");
        _musterAffairs.CallAll("player", 10f);
        _parts.EndMuster.End("player", 24f);

        Assert.Equal(
            "You called out your affinity not long ago, and men will not answer again so soon. Another call can go out in 8 days.",
            _musterAffairs.WhyNotCallAll("player", 30f));
        Assert.False(_musterAffairs.CallAll("player", 30f).Succeeded);
    }

    [Fact]
    public void WhyNotCallAll_SaysTheAffinityIsOutAlready_WhileEveryHouseIsCalled()
    {
        _parts.Lord("player", "beaumont");
        _musterAffairs.CallAll("player", 10f);

        Assert.Equal("Your affinity is called out already. It stands until day 24.", _musterAffairs.WhyNotCallAll("player", 11f));
    }

    [Fact]
    public void CallOne_IsAnsweredByTheHeadOfTheHouse()
    {
        _parts.Lord("player", "beaumont");

        Assert.Equal("I will ride with you, my lord.", _musterAffairs.CallOne("player", "beaumont", 10f));
        Assert.True(_musterAffairs.IsCalled("player", "beaumont"));
        Assert.Equal("I am called out already, my lady.", _musterAffairs.CallOne("player", "beaumont", 10f, playerIsFemale: true));
    }

    [Fact]
    public void SendHome_SaysTheHouseThinksTheLessOfHim_WhenItSawNoBattle()
    {
        _parts.Lord("player", "beaumont");
        _parts.Rig.GoodLordshipLedger.Set("player", 50);
        _musterAffairs.CallOne("player", "beaumont", 10f);
        _parts.Rode("player", "beaumont");

        Assert.Equal(
            "beaumont goes home, having seen no fighting at your side, and thinks the less of you for it. Your name for good lordship is now 49.",
            _musterAffairs.SendHome("player", "beaumont", 12f));
        Assert.False(_musterAffairs.IsCalled("player", "beaumont"));
    }

    [Fact]
    public void SendHome_SaysOnlyThatTheHouseGoesHome_WhenItFoughtAtHisSide()
    {
        _parts.Lord("player", "beaumont");
        _musterAffairs.CallOne("player", "beaumont", 10f);
        _parts.NoteBattle.Execute(new[] { "player", "beaumont" });

        Assert.Equal("beaumont goes home.", _musterAffairs.SendHome("player", "beaumont", 12f));
    }

    [Fact]
    public void LordSays_TellsTheSummonedPlayerToComeByTheDay_ThenThanksHim()
    {
        SummonThePlayer();

        Assert.Equal(
            "I have called out my affinity. Ride in my company, and do not be later than day 15.",
            _musterAffairs.LordSays("player", "warwick", 11f));

        _parts.Rig.World.Attending.Add(("player-head", "warwick-head"));
        _parts.AnswerSummons.Execute("player-head", "player", 12f);

        Assert.Equal("You came when I called. I do not forget it.", _musterAffairs.LordSays("player", "warwick", 12f));
    }

    [Fact]
    public void LordSays_ReproachesAPlayerWhoShirkedHisMuster_ForTwentyEightDays()
    {
        SummonThePlayer();
        _parts.AnswerSummons.Execute("player-head", "player", 15f);
        _parts.EndMuster.End("warwick", 24f);

        Assert.Equal("I called out my affinity, and you did not come. I will remember it.", _musterAffairs.LordSays("player", "warwick", 43f));
        Assert.Null(_musterAffairs.LordSays("player", "warwick", 44f));
    }

    [Fact]
    public void LordSays_Nothing_ToAPlayerWhoIsNotHisMan()
    {
        SummonThePlayer();
        _parts.Rig.Indentures.Remove("player");

        Assert.Null(_musterAffairs.LordSays("player", "warwick", 11f));
    }

    private void SummonThePlayer()
    {
        _parts.Lord("warwick", "player");
        _parts.Rig.World.AddFeud("warwick", new Feud("war-1", "willoughby"));
        _parts.CallMuster.CallForFeud("warwick", "player", 10f);
    }
}
