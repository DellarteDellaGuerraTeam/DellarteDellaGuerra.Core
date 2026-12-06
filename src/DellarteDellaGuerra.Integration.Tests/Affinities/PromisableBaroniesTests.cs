using DellarteDellaGuerra.Domain.Titles;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class PromisableBaroniesTests
{
    private const string PatronClanId = "clan_patron";
    private const string EnemyClanId = "clan_enemy";

    private readonly FakeTitleRepository _fakeTitleRepository = new();
    private readonly FakeClaimRepository _fakeClaimRepository = new();

    [Fact]
    public void Find_PicksABaronyOfTheEnemy_WhenHeHoldsALesserOne()
    {
        AddEnemyTitle("earldom_a", TitleRank.Earl);
        AddEnemyTitle("barony_a", TitleRank.Baron);

        Assert.Equal("barony_a", NewFinder().Find(PatronClanId, EnemyClanId));
    }

    [Fact]
    public void Find_NeverPicksThePrimaryTitle_WhenAllHeHoldsAreBaronies()
    {
        AddEnemyTitle("barony_a", TitleRank.Baron, heldSinceDay: 10f);
        AddEnemyTitle("barony_b", TitleRank.Baron, heldSinceDay: 20f);

        // The one held longest is the enemy's primary title, so the other is the promisable one.
        Assert.Equal("barony_b", NewFinder().Find(PatronClanId, EnemyClanId));
    }

    [Fact]
    public void Find_SparesTheLowestIdAsPrimary_WhenBaroniesWereTakenTheSameDay()
    {
        AddEnemyTitle("barony_a", TitleRank.Baron);
        AddEnemyTitle("barony_b", TitleRank.Baron);

        Assert.Equal("barony_b", NewFinder().Find(PatronClanId, EnemyClanId));
    }

    [Fact]
    public void Find_NeverPicksATitleAboveBaron_WhenOnlyGreaterOnesAreLeft()
    {
        AddEnemyTitle("duchy_a", TitleRank.Duke);
        AddEnemyTitle("earldom_a", TitleRank.Earl);

        Assert.Null(NewFinder().Find(PatronClanId, EnemyClanId));
    }

    [Fact]
    public void Find_NeverPicksASeatlessTitle_WhenABaronyHasNoSeat()
    {
        AddEnemyTitle("earldom_a", TitleRank.Earl);
        AddEnemyTitle("barony_a", TitleRank.Baron, seat: string.Empty);

        Assert.Null(NewFinder().Find(PatronClanId, EnemyClanId));
    }

    [Fact]
    public void Find_SkipsABaronyThePatronClaims_WhenAnotherIsAvailable()
    {
        AddEnemyTitle("earldom_a", TitleRank.Earl);
        AddEnemyTitle("barony_a", TitleRank.Baron);
        AddEnemyTitle("barony_b", TitleRank.Baron);
        _fakeClaimRepository.AddClaim(new Claim("claim_1", PatronClanId, "barony_a", ClaimStrength.Weak, ClaimOrigin.Marriage));

        Assert.Equal("barony_b", NewFinder().Find(PatronClanId, EnemyClanId));
    }

    [Fact]
    public void Find_PicksTheLowestId_WhenSeveralBaroniesQualify()
    {
        AddEnemyTitle("earldom_a", TitleRank.Earl);
        AddEnemyTitle("barony_c", TitleRank.Baron);
        AddEnemyTitle("barony_a", TitleRank.Baron);
        AddEnemyTitle("barony_b", TitleRank.Baron);

        Assert.Equal("barony_a", NewFinder().Find(PatronClanId, EnemyClanId));
    }

    [Fact]
    public void Find_ReturnsNull_WhenTheEnemyHasOnlyHisPrimaryTitle()
    {
        AddEnemyTitle("barony_a", TitleRank.Baron);

        Assert.Null(NewFinder().Find(PatronClanId, EnemyClanId));
    }

    [Fact]
    public void Find_ReturnsNull_WhenTheEnemyHoldsNoTitle()
    {
        Assert.Null(NewFinder().Find(PatronClanId, EnemyClanId));
    }

    [Fact]
    public void HoldsOnlyHouseTitle_IsTrue_WhenTheEnemyHoldsOnlyTheBaronyHisHouseIsKnownBy()
    {
        AddEnemyTitle("barony_a", TitleRank.Baron);

        Assert.True(NewFinder().HoldsOnlyHouseTitle(EnemyClanId));
    }

    [Fact]
    public void HoldsOnlyHouseTitle_IsFalse_WhenTheEnemyHoldsAnotherTitleBesidesHisHouseTitle()
    {
        AddEnemyTitle("earldom_a", TitleRank.Earl);
        AddEnemyTitle("barony_a", TitleRank.Baron);

        Assert.False(NewFinder().HoldsOnlyHouseTitle(EnemyClanId));
    }

    [Fact]
    public void HoldsOnlyHouseTitle_IsFalse_WhenTheEnemyHoldsNoTitle()
    {
        Assert.False(NewFinder().HoldsOnlyHouseTitle(EnemyClanId));
    }

    private PromisableBaronies NewFinder() =>
        new(
            _fakeTitleRepository,
            _fakeClaimRepository,
            new SuzeraintyPolicy(_fakeTitleRepository, new FakeFeudalStructure(), new FakeGenealogy()));

    private void AddEnemyTitle(string id, TitleRank rank, string? seat = null, float heldSinceDay = 0f)
    {
        _fakeTitleRepository.Add(
            new Title(id, id, rank, seat ?? "settlement_" + id, null, heldSinceDay: heldSinceDay), EnemyClanId);
    }
}
