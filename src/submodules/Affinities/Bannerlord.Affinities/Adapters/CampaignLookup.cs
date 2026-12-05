using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.Affinities.Adapters;

/// <summary>Finds the game's clans, heroes and settlements by id, and tells the campaign day.</summary>
public sealed class CampaignLookup
{
    public float Today => (float)CampaignTime.Now.ToDays;

    public Clan? Clan(string? clanId) =>
        clanId is null ? null : Campaign.Current?.CampaignObjectManager.Find<Clan>(clanId);

    public Hero? Hero(string? heroId) =>
        heroId is null ? null : Campaign.Current?.CampaignObjectManager.Find<Hero>(heroId);

    public Settlement? Settlement(string? settlementId) =>
        settlementId is null ? null : TaleWorlds.CampaignSystem.Settlements.Settlement.Find(settlementId);

    /// <summary>The player's clan id, or null while no campaign is loaded.</summary>
    public string? PlayerClanId =>
        Campaign.Current is null ? null : TaleWorlds.CampaignSystem.Clan.PlayerClan?.StringId;

    public string? PlayerHeroId => TaleWorlds.CampaignSystem.Hero.MainHero?.StringId;
}
