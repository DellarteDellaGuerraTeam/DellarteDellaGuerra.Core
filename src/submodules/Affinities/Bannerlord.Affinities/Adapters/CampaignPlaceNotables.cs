using System.Linq;
using Bannerlord.Affinities.Domain.Duties.Port;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// The notables of a settlement as the game keeps them (<c>Settlement.Notables</c>): the living one
/// first by id, so the same notable is named every time the window is looked at.
/// </summary>
public sealed class CampaignPlaceNotables : IPlaceNotables
{
    private readonly CampaignLookup _campaignLookup;

    public CampaignPlaceNotables(CampaignLookup campaignLookup)
    {
        _campaignLookup = campaignLookup;
    }

    public string? NotableOf(string settlementId) =>
        _campaignLookup.Settlement(settlementId)?.Notables
            .Where(hero => hero.IsAlive)
            .Select(hero => hero.StringId)
            .OrderBy(id => id, System.StringComparer.Ordinal)
            .FirstOrDefault();
}
