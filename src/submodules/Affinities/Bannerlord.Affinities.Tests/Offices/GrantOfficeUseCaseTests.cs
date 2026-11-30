using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class GrantOfficeUseCaseTests
{
    private const string Patron = "york";

    private readonly Rig _rig = new();

    public GrantOfficeUseCaseTests()
    {
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Royal("essex", Patron, ShireFixtures.Village("v1"), ShireFixtures.Village("v2")));
        _rig.World.LordBySettlement["v1"] = Patron;
        _rig.Offices.Save(new Office("o", OfficeKind.JusticeOfThePeace, "essex", "essex"));
    }

    private void Retain(string retainerClanId, string lordClanId = Patron)
    {
        _rig.Indentures.Save(new Indenture(retainerClanId, lordClanId, 0, 0f));
    }

    private void SeatLord(string lordClanId)
    {
        _rig.World.LordBySettlement["v2"] = lordClanId;
        ShireFixtures.AddHouseOfRank(_rig, lordClanId, Dignity.Knight);
    }

    [Fact]
    public void Execute_AppointsTheHouseUnderThePatronFromTheDay_WhenItIsACandidate()
    {
        Retain("clan_a");

        GrantOfficeResult result = _rig.GrantOffice.Execute(Patron, "o", "clan_a", 5f);

        Office saved = _rig.Offices.Find("o")!;
        Assert.Equal(GrantOfficeResult.Granted, result);
        Assert.Equal(("clan_a", Patron, 5f), (saved.HolderClanId, saved.GrantedByPatronId, saved.HeldSinceDay));
    }

    [Fact]
    public void Execute_StartsTheTerm_WhenTheOfficeHasOne()
    {
        _rig.Offices.Save(new Office("sheriff", OfficeKind.Sheriff, "essex", "essex"));
        Retain("clan_a");

        _rig.GrantOffice.Execute(Patron, "sheriff", "clan_a", 5f);

        Assert.Equal(89f, _rig.Offices.Find("sheriff")!.TermEndsDay);
    }

    [Fact]
    public void Execute_LetsThePatronChooseACandidateWhoIsNotTheBest()
    {
        Retain("clan_a");
        Retain("clan_b");

        GrantOfficeResult result = _rig.GrantOffice.Execute(Patron, "o", "clan_b", 5f);

        Assert.Equal(GrantOfficeResult.Granted, result);
        Assert.Equal("clan_b", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_RaisesThePatronsGoodLordshipByThree_WhenTheHouseIsHisOwnRetainer()
    {
        Retain("clan_a");

        _rig.GrantOffice.Execute(Patron, "o", "clan_a", 5f);

        Assert.Equal(53, _rig.GoodLordship.ScoreOf(Patron));
    }

    [Fact]
    public void Execute_ChangesNoGoodLordship_WhenTheHouseIsGentryOfTheShireAndNotHisRetainer()
    {
        SeatLord("clan_seat");

        GrantOfficeResult result = _rig.GrantOffice.Execute(Patron, "o", "clan_seat", 5f);

        Assert.Equal(GrantOfficeResult.Granted, result);
        Assert.Null(_rig.GoodLordshipLedger.Find(Patron));
    }

    [Fact]
    public void Execute_Refuses_WhenThereIsNoSuchOffice()
    {
        Retain("clan_a");

        GrantOfficeResult result = _rig.GrantOffice.Execute(Patron, "nowhere", "clan_a", 5f);

        Assert.Equal(GrantOfficeResult.NoSuchOffice, result);
    }

    [Fact]
    public void Execute_Refuses_WhenTheOfficeIsHeld()
    {
        Retain("clan_a");
        Retain("clan_b");
        _rig.OfficeRegister.Appoint(_rig.Offices.Find("o")!, "clan_b", Patron, 1f);

        GrantOfficeResult result = _rig.GrantOffice.Execute(Patron, "o", "clan_a", 5f);

        Assert.Equal(GrantOfficeResult.NotVacant, result);
        Assert.Equal("clan_b", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_Refuses_WhenTheOfficeIsInAnothersGift()
    {
        Retain("clan_a", "lancaster");

        GrantOfficeResult result = _rig.GrantOffice.Execute("lancaster", "o", "clan_a", 5f);

        Assert.Equal(GrantOfficeResult.NotYourGift, result);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_Refuses_WhenTheHouseIsNeitherHisRetainerNorGentryOfTheShire()
    {
        GrantOfficeResult result = _rig.GrantOffice.Execute(Patron, "o", "clan_stranger", 5f);

        Assert.Equal(GrantOfficeResult.NotACandidate, result);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_Refuses_WhenTheRetainerIsBelowTheOfficesDegree()
    {
        ShireFixtures.AddHouseOfRank(_rig, "clan_a", Dignity.Gentleman);
        Retain("clan_a");

        GrantOfficeResult result = _rig.GrantOffice.Execute(Patron, "o", "clan_a", 5f);

        Assert.Equal(GrantOfficeResult.NotACandidate, result);
    }

    [Fact]
    public void Execute_Refuses_WhenThePatronNamesHimself()
    {
        GrantOfficeResult result = _rig.GrantOffice.Execute(Patron, "o", Patron, 5f);

        Assert.Equal(GrantOfficeResult.NotACandidate, result);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_ChangesNoGoodLordship_WhenItRefuses()
    {
        ShireFixtures.AddHouseOfRank(_rig, "clan_a", Dignity.Gentleman);
        Retain("clan_a");

        _rig.GrantOffice.Execute(Patron, "o", "clan_a", 5f);

        Assert.Null(_rig.GoodLordshipLedger.Find(Patron));
    }
}
