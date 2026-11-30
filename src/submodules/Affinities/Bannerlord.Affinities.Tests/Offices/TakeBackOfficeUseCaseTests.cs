using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class TakeBackOfficeUseCaseTests
{
    private const string Patron = "york";

    private readonly Rig _rig = new();

    public TakeBackOfficeUseCaseTests()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", Patron, ShireFixtures.Village("v1")));
        _rig.World.LordBySettlement["v1"] = Patron;
        _rig.Offices.Save(new Office("o", OfficeKind.JusticeOfThePeace, "essex", "essex"));
        _rig.Indentures.Save(new Indenture("clan_a", Patron, 0, 0f));
    }

    private void GivenTo(string holderClanId, string patronId = Patron)
    {
        _rig.OfficeRegister.Appoint(_rig.Offices.Find("o")!, holderClanId, patronId, 1f);
    }

    [Fact]
    public void Execute_VacatesTheOffice_WhenThePatronGaveIt()
    {
        GivenTo("clan_a");

        TakeBackOfficeResult result = _rig.TakeBackOffice.Execute(Patron, "o");

        Office saved = _rig.Offices.Find("o")!;
        Assert.Equal(TakeBackOfficeResult.TakenBack, result);
        Assert.Null(saved.HolderClanId);
        Assert.Null(saved.GrantedByPatronId);
    }

    [Fact]
    public void Execute_LowersThePatronsGoodLordshipByFour_WhenHeTakesAnOfficeBack()
    {
        GivenTo("clan_a");

        _rig.TakeBackOffice.Execute(Patron, "o");

        Assert.Equal(46, _rig.GoodLordship.ScoreOf(Patron));
    }

    [Fact]
    public void Execute_CostsTheSame_WhenTheHolderIsNotHisRetainer()
    {
        GivenTo("clan_gentry");

        _rig.TakeBackOffice.Execute(Patron, "o");

        Assert.Equal(46, _rig.GoodLordship.ScoreOf(Patron));
    }

    [Fact]
    public void Execute_KeepsTheHolderInHisLivery_WhenTheOfficeIsTakenBack()
    {
        GivenTo("clan_a");

        _rig.TakeBackOffice.Execute(Patron, "o");

        Assert.Equal(Patron, _rig.Affinity.LordOf("clan_a"));
    }

    [Fact]
    public void Execute_Refuses_WhenThereIsNoSuchOffice()
    {
        TakeBackOfficeResult result = _rig.TakeBackOffice.Execute(Patron, "nowhere");

        Assert.Equal(TakeBackOfficeResult.NoSuchOffice, result);
        Assert.Null(_rig.GoodLordshipLedger.Find(Patron));
    }

    [Fact]
    public void Execute_Refuses_WhenNobodyHoldsTheOffice()
    {
        TakeBackOfficeResult result = _rig.TakeBackOffice.Execute(Patron, "o");

        Assert.Equal(TakeBackOfficeResult.NotHeld, result);
        Assert.Null(_rig.GoodLordshipLedger.Find(Patron));
    }

    [Fact]
    public void Execute_Refuses_WhenAnotherPatronGaveTheOffice()
    {
        GivenTo("clan_a", "lancaster");

        TakeBackOfficeResult result = _rig.TakeBackOffice.Execute(Patron, "o");

        Assert.Equal(TakeBackOfficeResult.NotYourGrant, result);
        Assert.Equal("clan_a", _rig.Offices.Find("o")!.HolderClanId);
        Assert.Null(_rig.GoodLordshipLedger.Find(Patron));
    }

    [Fact]
    public void Execute_Refuses_WhenThePatronHoldsTheOfficeHimself()
    {
        GivenTo(Patron);

        TakeBackOfficeResult result = _rig.TakeBackOffice.Execute(Patron, "o");

        Assert.Equal(TakeBackOfficeResult.OwnOffice, result);
        Assert.Equal(Patron, _rig.Offices.Find("o")!.HolderClanId);
        Assert.Null(_rig.GoodLordshipLedger.Find(Patron));
    }

    [Fact]
    public void Execute_CostsAtLeastWhatRewardingARetainerEarned_WhenTheOfficeIsGivenAndTakenBack()
    {
        int nameBefore = _rig.GoodLordship.ScoreOf(Patron);
        _rig.GrantOffice.Execute(Patron, "o", "clan_a", 1f);
        int nameAfterTheGift = _rig.GoodLordship.ScoreOf(Patron);

        _rig.TakeBackOffice.Execute(Patron, "o");

        Assert.True(nameAfterTheGift > nameBefore);
        Assert.True(_rig.GoodLordship.ScoreOf(Patron) <= nameBefore);
    }

    [Theory]
    [InlineData(50)]
    [InlineData(99)]
    [InlineData(100)]
    public void Execute_NeverLeavesThePatronsNameHigher_WhenHeGivesAndTakesBackAgainAndAgain(int start)
    {
        _rig.GoodLordshipLedger.Set(Patron, start);
        int nameBeforeTheRound = start;

        for (int round = 0; round < 5; round++)
        {
            _rig.GrantOffice.Execute(Patron, "o", "clan_a", round);
            _rig.TakeBackOffice.Execute(Patron, "o");
            int nameAfterTheRound = _rig.GoodLordship.ScoreOf(Patron);

            Assert.True(nameAfterTheRound < nameBeforeTheRound);
            nameBeforeTheRound = nameAfterTheRound;
        }
    }

    [Fact]
    public void Execute_LeavesTheOfficeForThePatronToFill_WhenHeIsTheExemptHouseOfTheWeeklyRound()
    {
        GivenTo("clan_a");
        _rig.TakeBackOffice.Execute(Patron, "o");

        IReadOnlyList<Office> filled = _rig.FillVacancies.Execute(8f, Patron);

        Assert.Empty(filled);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }
}
