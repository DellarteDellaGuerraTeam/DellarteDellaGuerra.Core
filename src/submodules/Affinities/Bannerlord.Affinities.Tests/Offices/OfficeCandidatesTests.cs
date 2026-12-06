using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class OfficeCandidatesTests
{
    private const string Crown = "york";

    private readonly Rig _rig = new();
    private readonly Office _office = new("o", OfficeKind.JusticeOfThePeace, "essex", "essex");

    public OfficeCandidatesTests()
    {
        ShireFixtures.Govern(
            _rig,
            ShireFixtures.Royal("essex", Crown, ShireFixtures.Village("v1"), ShireFixtures.Village("v2")));
        _rig.World.LordBySettlement["v1"] = Crown;
        _rig.Offices.Save(_office);
    }

    private void Retain(string retainerClanId, string lordClanId = Crown)
    {
        _rig.Indentures.Save(new Indenture(retainerClanId, lordClanId, 0, 0f));
    }

    private void SeatLord(string lordClanId, Dignity rank = Dignity.Knight)
    {
        _rig.World.LordBySettlement["v2"] = lordClanId;
        ShireFixtures.AddHouseOfRank(_rig, lordClanId, rank);
    }

    private void Hold(string id, string holderClanId)
    {
        _rig.Offices.Save(new Office(id, OfficeKind.Constable, "c9", "essex", holderClanId, Crown));
    }

    [Fact]
    public void BarTo_SaysAHouseHoldingTwoOfficesHasNoRoom()
    {
        Retain("clan_a");
        Hold("held-1", "clan_a");
        Hold("held-2", "clan_a");

        Assert.Equal(CandidateBar.NoRoom, _rig.OfficeCandidates.BarTo(_office, Crown, "clan_a"));
        Assert.DoesNotContain("clan_a", _rig.OfficeCandidates.For(_office, Crown));
    }

    [Fact]
    public void BarTo_SaysAGentlemansHouseIsOfTheWrongDegreeForAJusticesOffice()
    {
        ShireFixtures.AddHouseOfRank(_rig, "clan_g", Dignity.Gentleman);
        Retain("clan_g");

        Assert.Equal(CandidateBar.WrongDegree, _rig.OfficeCandidates.BarTo(_office, Crown, "clan_g"));
    }

    [Fact]
    public void BarTo_IsNull_ForAHouseThePatronCouldAppoint()
    {
        Retain("clan_a");

        Assert.Null(_rig.OfficeCandidates.BarTo(_office, Crown, "clan_a"));
    }

    [Fact]
    public void For_ListsARetainerOfThePatron()
    {
        Retain("clan_a");

        IReadOnlyList<string> candidates = _rig.OfficeCandidates.For(_office, Crown);

        Assert.Equal(new[] { "clan_a" }, candidates);
    }

    [Fact]
    public void For_ListsTheRetainersBeforeTheGentryOfTheShire_EvenWhenTheyHoldMoreOffices()
    {
        SeatLord("clan_seat");
        Retain("clan_b");
        Hold("held", "clan_b");

        IReadOnlyList<string> candidates = _rig.OfficeCandidates.For(_office, Crown);

        Assert.Equal(new[] { "clan_b", "clan_seat" }, candidates);
    }

    [Fact]
    public void For_PutsTheHouseWithTheFewestOfficesFirst_ThenTheLowestId()
    {
        Retain("clan_c");
        Retain("clan_b");
        Retain("clan_a");
        Hold("held", "clan_a");

        IReadOnlyList<string> candidates = _rig.OfficeCandidates.For(_office, Crown);

        Assert.Equal(new[] { "clan_b", "clan_c", "clan_a" }, candidates);
    }

    [Fact]
    public void For_LeavesOutAHouseBelowTheOfficesDegree()
    {
        ShireFixtures.AddHouseOfRank(_rig, "clan_a", Dignity.Gentleman);
        Retain("clan_a");

        IReadOnlyList<string> candidates = _rig.OfficeCandidates.For(_office, Crown);

        Assert.Empty(candidates);
    }

    [Fact]
    public void For_LeavesOutAHouseThatHoldsTwoOfficesAlready()
    {
        Retain("clan_a");
        Hold("held1", "clan_a");
        Hold("held2", "clan_a");

        IReadOnlyList<string> candidates = _rig.OfficeCandidates.For(_office, Crown);

        Assert.Empty(candidates);
    }

    [Fact]
    public void For_LeavesOutAHouseOfGreaterDegreeThanThePatron()
    {
        _rig.World.PeerageByClan["clan_great"] = Dignity.King;
        Retain("clan_great");

        IReadOnlyList<string> candidates = _rig.OfficeCandidates.For(_office, Crown);

        Assert.Empty(candidates);
    }

    [Fact]
    public void For_LeavesOutAHouseAtWarWithThePatron()
    {
        SeatLord("clan_enemy");
        _rig.World.SetAtWar("clan_enemy", Crown);

        IReadOnlyList<string> candidates = _rig.OfficeCandidates.For(_office, Crown);

        Assert.Empty(candidates);
    }

    [Fact]
    public void For_NeverListsThePatronHimself_ThoughHeLordsOverASeatOfTheShire()
    {
        IReadOnlyList<string> candidates = _rig.OfficeCandidates.For(_office, Crown);

        Assert.Empty(candidates);
    }

    [Fact]
    public void For_ListsAHouseOnce_WhenItIsBothRetainerAndLordOfASeat()
    {
        SeatLord("clan_a");
        Retain("clan_a");

        IReadOnlyList<string> candidates = _rig.OfficeCandidates.For(_office, Crown);

        Assert.Equal(new[] { "clan_a" }, candidates);
    }

    [Fact]
    public void For_IgnoresTheRetainersOfOtherLordsAndTheGentryOfOtherShires()
    {
        Retain("clan_a", "lancaster");
        _rig.World.LordBySettlement["far"] = "clan_far";
        ShireFixtures.AddHouseOfRank(_rig, "clan_far", Dignity.Knight);

        IReadOnlyList<string> candidates = _rig.OfficeCandidates.For(_office, Crown);

        Assert.Empty(candidates);
    }

    [Fact]
    public void For_ListsTheGentryInNobodysLiveryBeforeAnotherLordsMen_EvenWhenTheyHoldMoreOffices()
    {
        _rig.World.LordBySettlement["v1"] = "clan_free";
        ShireFixtures.AddHouseOfRank(_rig, "clan_free", Dignity.Knight);
        SeatLord("clan_another");
        Retain("clan_another", "lancaster");
        Hold("held", "clan_free");

        IReadOnlyList<string> candidates = _rig.OfficeCandidates.For(_office, Crown);

        Assert.Equal(new[] { "clan_free", "clan_another" }, candidates);
    }

    [Fact]
    public void For_ListsHisOwnRetainersThenTheFreeGentryThenAnotherLordsMen()
    {
        _rig.World.LordBySettlement["v1"] = "clan_b_free";
        ShireFixtures.AddHouseOfRank(_rig, "clan_b_free", Dignity.Knight);
        SeatLord("clan_a_another");
        Retain("clan_a_another", "lancaster");
        Retain("clan_c_own");

        IReadOnlyList<string> candidates = _rig.OfficeCandidates.For(_office, Crown);

        Assert.Equal(new[] { "clan_c_own", "clan_b_free", "clan_a_another" }, candidates);
    }

    [Fact]
    public void For_PutsFirstTheHouseTheWeeklyRoundAppoints()
    {
        SeatLord("clan_seat");
        Retain("clan_b");
        Retain("clan_a");
        Hold("held", "clan_a");
        string best = _rig.OfficeCandidates.For(_office, Crown)[0];

        _rig.FillVacancies.Execute(5f, null);

        Assert.Equal(best, _rig.Offices.Find("o")!.HolderClanId);
    }
}
