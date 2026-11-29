using Bannerlord.Affinities.Domain.Jurisdiction;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace Bannerlord.Affinities.Adapters;

/// <summary>Tells which shire a place on the map lies in: that of the nearest town, castle or village.</summary>
public sealed class Whereabouts
{
    private readonly ShireMap _shireMap;

    public Whereabouts(ShireMap shireMap)
    {
        _shireMap = shireMap;
    }

    public Shire? ShireOfPlayer()
    {
        Settlement? current = Settlement.CurrentSettlement;

        if (current is not null && _shireMap.ShireOf(current.StringId) is Shire shire)
        {
            return shire;
        }

        return MobileParty.MainParty is null ? null : ShireAt(MobileParty.MainParty.Position.ToVec2());
    }

    public Shire? ShireAt(Vec2 position)
    {
        Settlement? nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (Settlement settlement in Settlement.All)
        {
            if (!settlement.IsVillage && !settlement.IsFortification)
            {
                continue;
            }

            float distance = settlement.GetPosition2D.DistanceSquared(position);

            if (distance < nearestDistance)
            {
                nearest = settlement;
                nearestDistance = distance;
            }
        }

        return nearest is null ? null : _shireMap.ShireOf(nearest.StringId);
    }
}
