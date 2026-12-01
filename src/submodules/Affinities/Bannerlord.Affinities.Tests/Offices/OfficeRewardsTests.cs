using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

/// <summary>The Crown of York has four men and justices' places to give them; a reward is worth three.</summary>
public class OfficeRewardsTests
{
    private const string Patron = "york";

    private readonly Rig _rig = new();

    public OfficeRewardsTests()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", Patron, ShireFixtures.Village("v1")));
        _rig.World.LordBySettlement["v1"] = Patron;

        foreach (string clanId in new[] { "clan_a", "clan_b", "clan_c", "clan_d" })
        {
            _rig.Indentures.Save(new Indenture(clanId, Patron, 0, 0f));
        }
    }

    [Fact]
    public void Execute_RaisesThePatronsNameForTheFirstThreeOfficesHeGivesHisMenInAWeek_AndNoFurther()
    {
        GiveByHand("o1", "clan_a", 5f);
        GiveByHand("o2", "clan_b", 5f);
        GiveByHand("o3", "clan_c", 6f);
        GiveByHand("o4", "clan_d", 7f);

        Assert.Equal(59, _rig.GoodLordship.ScoreOf(Patron));
        Assert.Equal("clan_d", _rig.Offices.Find("o4")!.HolderClanId);
    }

    [Fact]
    public void Execute_RaisesThePatronsNameAgain_OnceAWeekHasPassedSinceTheOthers()
    {
        GiveByHand("o1", "clan_a", 5f);
        GiveByHand("o2", "clan_b", 5f);
        GiveByHand("o3", "clan_c", 5f);

        GiveByHand("o4", "clan_d", 12f);

        Assert.Equal(62, _rig.GoodLordship.ScoreOf(Patron));
    }

    [Fact]
    public void Execute_CountsTheOfficesTheWeeklyRoundGave_WhenThePatronThenGivesOneByHand()
    {
        Vacant("o1");
        Vacant("o2");
        Vacant("o3");
        _rig.FillVacancies.Execute(5f, null);

        GiveByHand("o4", "clan_d", 6f);

        Assert.Equal(59, _rig.GoodLordship.ScoreOf(Patron));
    }

    [Fact]
    public void Execute_GivesTheWeeklyRoundNoFurtherReward_WhenThePatronGaveThreeByHandThatWeek()
    {
        GiveByHand("o1", "clan_a", 5f);
        GiveByHand("o2", "clan_b", 5f);
        GiveByHand("o3", "clan_c", 5f);
        Vacant("o4");

        _rig.FillVacancies.Execute(6f, null);

        Assert.NotNull(_rig.Offices.Find("o4")!.HolderClanId);
        Assert.Equal(59, _rig.GoodLordship.ScoreOf(Patron));
    }

    [Fact]
    public void Execute_RewardsNoMore_WhenTheWeeklyRoundRunsAgainWithinTheWeek()
    {
        Vacant("o1");
        Vacant("o2");
        Vacant("o3");
        _rig.FillVacancies.Execute(5f, null);
        Vacant("o4");

        _rig.FillVacancies.Execute(6f, null);

        Assert.Equal(59, _rig.GoodLordship.ScoreOf(Patron));
    }

    [Fact]
    public void Reward_DoesNotCountAnOfficeGivenToAHouseThatIsNotThePatronsMan()
    {
        var officeRewards = new OfficeRewards(_rig.Offices, _rig.Affinity, _rig.GoodLordship, _rig.RetainingRules);
        _rig.Offices.Save(new Office("o1", OfficeKind.JusticeOfThePeace, "essex", "essex", "stranger", Patron, 5f));

        bool rewarded = officeRewards.Reward(Patron, "stranger", 5f);

        Assert.False(rewarded);
        Assert.Null(_rig.GoodLordshipLedger.Find(Patron));
    }

    private void Vacant(string officeId)
    {
        _rig.Offices.Save(new Office(officeId, OfficeKind.JusticeOfThePeace, "essex", "essex"));
    }

    private void GiveByHand(string officeId, string clanId, float day)
    {
        Vacant(officeId);

        Assert.Equal(GrantOfficeResult.Granted, _rig.GrantOffice.Execute(Patron, officeId, clanId, day));
    }
}
