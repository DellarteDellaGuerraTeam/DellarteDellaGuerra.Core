using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.PrivateWars.Api;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class DadgFeudsTests
{
    private const string ClanId = "clan_lord";

    private readonly FakePrivateWarsApi _fakePrivateWarsApi = new();

    [Fact]
    public void FeudOf_ReturnsNull_WhenTheClanIsAtPeace()
    {
        Assert.Null(new DadgFeuds(_fakePrivateWarsApi).FeudOf(ClanId));
    }

    [Fact]
    public void FeudOf_NamesTheDefenderAsEnemy_WhenTheClanAttacks()
    {
        _fakePrivateWarsApi.WithWar(War("war_1", ClanId, "clan_other", PrivateWarStatus.Active));

        Feud? feud = new DadgFeuds(_fakePrivateWarsApi).FeudOf(ClanId);

        Assert.Equal("war_1", feud!.Value.WarId);
        Assert.Equal("clan_other", feud.Value.EnemyClanId);
    }

    [Fact]
    public void FeudOf_NamesTheAttackerAsEnemy_WhenTheClanDefends()
    {
        _fakePrivateWarsApi.WithWar(War("war_1", "clan_other", ClanId, PrivateWarStatus.Active));

        Feud? feud = new DadgFeuds(_fakePrivateWarsApi).FeudOf(ClanId);

        Assert.Equal("clan_other", feud!.Value.EnemyClanId);
    }

    [Fact]
    public void FeudOf_IgnoresTheWar_WhenItIsConcluded()
    {
        _fakePrivateWarsApi.WithWar(War("war_1", ClanId, "clan_other", PrivateWarStatus.Concluded));

        Assert.Null(new DadgFeuds(_fakePrivateWarsApi).FeudOf(ClanId));
    }

    [Fact]
    public void FeudOf_IgnoresTheWar_WhenTheClanIsOnlyASupporter()
    {
        _fakePrivateWarsApi.WithWar(War("war_1", "clan_a", "clan_b", PrivateWarStatus.Active));

        Assert.Null(new DadgFeuds(_fakePrivateWarsApi).FeudOf(ClanId));
    }

    [Fact]
    public void FeudOf_ReturnsTheLowestWarId_WhenSeveralWarsAreActive()
    {
        _fakePrivateWarsApi
            .WithWar(War("war_3", ClanId, "clan_c", PrivateWarStatus.Active))
            .WithWar(War("war_1", "clan_a", ClanId, PrivateWarStatus.Active))
            .WithWar(War("war_2", ClanId, "clan_b", PrivateWarStatus.Active));

        Feud? feud = new DadgFeuds(_fakePrivateWarsApi).FeudOf(ClanId);

        Assert.Equal("war_1", feud!.Value.WarId);
        Assert.Equal("clan_a", feud.Value.EnemyClanId);
    }

    private static PrivateWarInfo War(string id, string attacker, string defender, PrivateWarStatus status) =>
        new(id, attacker, defender, "claim", "title_x", "settlement_x", status);
}
