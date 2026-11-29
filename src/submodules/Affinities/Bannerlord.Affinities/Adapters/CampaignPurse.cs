using Bannerlord.Affinities.Domain.Common.Port;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Adapters;

/// <summary>Moves gold in and out of a hero's own purse.</summary>
public sealed class CampaignPurse : IPurse
{
    private readonly CampaignLookup _campaignLookup;

    public CampaignPurse(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public int GoldOf(string heroId) => _campaignLookup.Hero(heroId)?.Gold ?? 0;

    public void Take(string heroId, int amount) => Change(heroId, -amount);

    public void Give(string heroId, int amount) => Change(heroId, amount);

    private void Change(string heroId, int amount)
    {
        Hero? hero = _campaignLookup.Hero(heroId);

        if (hero is null)
        {
            return;
        }

        hero.ChangeHeroGold(amount);
    }
}
