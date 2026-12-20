using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Finds the game's clans, heroes and settlements by id, and tells the campaign day. The game
/// finds a clan or hero by walking every one it holds, the dead included, so clans and heroes are
/// found through an index instead. It is drawn up again whenever the campaign, its time or the
/// length of the lists changes, so it never outlives a tick or misses a house founded or a hero
/// born in this one.
/// </summary>
public sealed class CampaignLookup
{
    private readonly IdIndex<Clan> _clanIndex;
    private readonly IdIndex<Hero> _heroIndex;

    public CampaignLookup()
    {
        _clanIndex = new IdIndex<Clan>(Clans, clan => clan.StringId);
        _heroIndex = new IdIndex<Hero>(Heroes, hero => hero.StringId);
    }

    public float Today => (float)CampaignTime.Now.ToDays;

    public Clan? Clan(string? clanId)
    {
        CampaignObjectManager? manager = clanId is null ? null : Campaign.Current?.CampaignObjectManager;

        if (manager is null)
        {
            return null;
        }

        var stamp = new IdIndexStamp(manager, CampaignTime.Now.ToMilliseconds, manager.Clans.Count, 0);

        return _clanIndex.Find(clanId!, stamp);
    }

    public Hero? Hero(string? heroId)
    {
        CampaignObjectManager? manager = heroId is null ? null : Campaign.Current?.CampaignObjectManager;

        if (manager is null)
        {
            return null;
        }

        var stamp = new IdIndexStamp(
            manager, CampaignTime.Now.ToMilliseconds, manager.DeadOrDisabledHeroes.Count, manager.AliveHeroes.Count);

        return _heroIndex.Find(heroId!, stamp);
    }

    /// <summary>The settlement, or null; null too while no campaign is loaded, when the game's own lookup would throw.</summary>
    public Settlement? Settlement(string? settlementId) =>
        settlementId is null || Campaign.Current is null ? null : TaleWorlds.CampaignSystem.Settlements.Settlement.Find(settlementId);

    /// <summary>The player's clan id, or null while no campaign is loaded.</summary>
    public string? PlayerClanId =>
        Campaign.Current is null ? null : TaleWorlds.CampaignSystem.Clan.PlayerClan?.StringId;

    public string? PlayerHeroId => TaleWorlds.CampaignSystem.Hero.MainHero?.StringId;

    private static IEnumerable<Clan> Clans() =>
        Campaign.Current?.CampaignObjectManager?.Clans ?? Enumerable.Empty<Clan>();

    // The game looks among the dead and disabled before the living, so the index does too.
    private static IEnumerable<Hero> Heroes()
    {
        CampaignObjectManager? manager = Campaign.Current?.CampaignObjectManager;

        return manager is null
            ? Enumerable.Empty<Hero>()
            : manager.DeadOrDisabledHeroes.Concat(manager.AliveHeroes);
    }
}
