using System;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Proclaims a change of degree: across the screen when it is the player's, after the tiding of
/// what raised him, and to whoever listens through the module's API.
/// </summary>
public sealed class StandingHerald : IStandingHerald
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Notifier _notifier;

    public StandingHerald(CampaignLookup campaignLookup, Notifier notifier)
    {
        _campaignLookup = campaignLookup;
        _notifier = notifier;
    }

    public event Action<string, Dignity, Dignity>? RankChanged;

    public void Proclaim(string heroId, Dignity previous, Dignity current)
    {
        if (heroId == _campaignLookup.PlayerHeroId)
        {
            _notifier.AnnounceConsequence("You have risen from " + previous.ToString().ToLowerInvariant()
                               + " to " + current.ToString().ToLowerInvariant() + ".");
        }

        RankChanged?.Invoke(heroId, previous, current);
    }
}
