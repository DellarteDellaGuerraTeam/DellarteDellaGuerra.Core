using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.PrivateWars.Api;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class DadgFeudsTests
{
    private const string ClanId = "clan_lord";

    private readonly FakePrivateWarsApi _fakePrivateWarsApi = new();

    [Fact]
    public void FeudsOf_IsEmpty_WhenTheClanIsAtPeace()
    {
        Assert.Empty(new DadgFeuds(_fakePrivateWarsApi).FeudsOf(ClanId));
    }

    [Fact]
    public void FeudsOf_NamesTheDefenderAsEnemy_WhenTheClanAttacks()
    {
        _fakePrivateWarsApi.WithWar(War("war_1", ClanId, "clan_other", PrivateWarStatus.Active));

        Feud feud = Assert.Single(new DadgFeuds(_fakePrivateWarsApi).FeudsOf(ClanId));

        Assert.Equal("war_1", feud.WarId);
        Assert.Equal("clan_other", feud.EnemyClanId);
    }

    [Fact]
    public void FeudsOf_NamesTheAttackerAsEnemy_WhenTheClanDefends()
    {
        _fakePrivateWarsApi.WithWar(War("war_1", "clan_other", ClanId, PrivateWarStatus.Active));

        Feud feud = Assert.Single(new DadgFeuds(_fakePrivateWarsApi).FeudsOf(ClanId));

        Assert.Equal("clan_other", feud.EnemyClanId);
    }

    [Fact]
    public void FeudsOf_IgnoresTheWar_WhenItIsConcluded()
    {
        _fakePrivateWarsApi.WithWar(War("war_1", ClanId, "clan_other", PrivateWarStatus.Concluded));

        Assert.Empty(new DadgFeuds(_fakePrivateWarsApi).FeudsOf(ClanId));
    }

    [Fact]
    public void FeudsOf_IgnoresTheWar_WhenTheClanIsOnlyASupporter()
    {
        _fakePrivateWarsApi.WithWar(War("war_1", "clan_a", "clan_b", PrivateWarStatus.Active));

        Assert.Empty(new DadgFeuds(_fakePrivateWarsApi).FeudsOf(ClanId));
    }

    [Fact]
    public void FeudsOf_ListsEveryActiveWar_LowestWarIdFirst()
    {
        _fakePrivateWarsApi
            .WithWar(War("war_3", ClanId, "clan_c", PrivateWarStatus.Active))
            .WithWar(War("war_1", "clan_a", ClanId, PrivateWarStatus.Active))
            .WithWar(War("war_2", ClanId, "clan_b", PrivateWarStatus.Active));

        IReadOnlyList<Feud> feuds = new DadgFeuds(_fakePrivateWarsApi).FeudsOf(ClanId);

        Assert.Equal(new[] { "war_1", "war_2", "war_3" }, feuds.Select(feud => feud.WarId));
        Assert.Equal(new[] { "clan_a", "clan_b", "clan_c" }, feuds.Select(feud => feud.EnemyClanId));
    }

    private static PrivateWarInfo War(string id, string attacker, string defender, PrivateWarStatus status) =>
        new(id, attacker, defender, "claim", "title_x", "settlement_x", status);
}
