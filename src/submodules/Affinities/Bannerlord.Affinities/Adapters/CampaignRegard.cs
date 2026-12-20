using Bannerlord.Affinities.Domain.Duties.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Moves the game's relation between a hero and the head of a house. The player's own relations
/// change as the game changes them for him, with its own notice; nobody else's relatives are touched.
/// </summary>
public sealed class CampaignRegard : IRegard
{
    private readonly CampaignLookup _campaignLookup;

    public CampaignRegard(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public void Change(string heroId, string clanId, int points) =>
        Change(_campaignLookup.Hero(heroId), _campaignLookup.Clan(clanId)?.Leader, points);

    public void ChangeWithHero(string heroId, string otherHeroId, int points) =>
        Change(_campaignLookup.Hero(heroId), _campaignLookup.Hero(otherHeroId), points);

    private static void Change(Hero? hero, Hero? head, int points)
    {
        if (hero is null || head is null || hero == head || points == 0)
        {
            return;
        }

        if (hero == Hero.MainHero)
        {
            ChangeRelationAction.ApplyPlayerRelation(head, points, affectRelatives: false, showQuickNotification: true);
            return;
        }

        ChangeRelationAction.ApplyRelationChangeBetweenHeroes(hero, head, points);
    }
}
