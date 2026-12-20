using DellarteDellaGuerra.Domain.Titles;
using DellarteDellaGuerra.Domain.Titles.Model;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class DadgBaroniesTests
{
    private readonly FakeTitleRepository _fakeTitleRepository = new();
    private readonly FakeClaimRepository _fakeClaimRepository = new();

    [Fact]
    public void NameOf_ReturnsTheTitleName_WhenTheTitleIsKnown()
    {
        _fakeTitleRepository.Add(new Title("barony_dover", "Barony of Dover", TitleRank.Baron, "settlement_dover", null));

        Assert.Equal("Barony of Dover", NewBaronies().NameOf("barony_dover"));
    }

    [Fact]
    public void NameOf_ReturnsNull_WhenTheTitleIsUnknown()
    {
        Assert.Null(NewBaronies().NameOf("barony_nowhere"));
    }

    [Fact]
    public void FindPromisable_ReturnsTheFindersChoice_WhenAskedForABarony()
    {
        _fakeTitleRepository.Add(new Title("earldom_a", "A", TitleRank.Earl, "settlement_a", null), "clan_enemy");
        _fakeTitleRepository.Add(new Title("barony_a", "B", TitleRank.Baron, "settlement_b", null), "clan_enemy");

        Assert.Equal("barony_a", NewBaronies().FindPromisable("clan_patron", "clan_enemy"));
    }

    [Fact]
    public void GrantPromiseClaim_AddsOneStrongPromiseClaim_WhenAPromiseIsBroken()
    {
        NewBaronies().GrantPromiseClaim("barony_dover", "clan_follower", "hero_follower");

        Claim claim = Assert.Single(_fakeClaimRepository.AllClaims);
        Assert.Equal("barony_dover:hero_follower:promise", claim.Id);
        Assert.Equal("clan_follower", claim.ClaimantClanId);
        Assert.Equal("barony_dover", claim.TitleId);
        Assert.Equal(ClaimStrength.Strong, claim.Strength);
        Assert.Equal(ClaimOrigin.Promise, claim.Origin);
        Assert.Equal("hero_follower", claim.ClaimantHeroId);
    }

    private DadgBaronies NewBaronies()
    {
        var promisableBaronies = new PromisableBaronies(
            _fakeTitleRepository,
            _fakeClaimRepository,
            new SuzeraintyPolicy(_fakeTitleRepository, new FakeFeudalStructure(), new FakeGenealogy()));

        return new DadgBaronies(promisableBaronies, _fakeTitleRepository, _fakeClaimRepository, new BaronFealty());
    }
}
