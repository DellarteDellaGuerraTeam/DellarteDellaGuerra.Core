using System.Collections.Generic;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Tells the player what the weekly review of the affinities ended for him: the houses that left
/// his service, and his own indenture when his lord's realm, degree or house no longer allows it.
/// </summary>
public sealed class ReviewTidings
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Notifier _notifier;
    private readonly Names _names;

    public ReviewTidings(CampaignLookup campaignLookup, Notifier notifier, Names names)
    {
        _campaignLookup = campaignLookup;
        _notifier = notifier;
        _names = names;
    }

    public void Tell(AffinityReview review)
    {
        Tell(review.RealmParted, ": you are no longer of their realm.", ": you are no longer of one realm.");
        Tell(review.Outgrown, ": they stand above you now.", ": you stand above your lord now.");
        Tell(review.NameSunk, ": your name for good lordship has sunk too low.", ".");
        Tell(review.HouseGone, ": their house is no more.", ": that house is no more.");
    }

    private void Tell(IReadOnlyList<Indenture> ended, string asTheLord, string asTheRetainer)
    {
        string? playerClanId = _campaignLookup.PlayerClanId;

        foreach (Indenture indenture in ended)
        {
            if (indenture.LordClanId == playerClanId)
            {
                _notifier.Announce(_names.Patron(indenture.RetainerClanId) + " leaves your service" + asTheLord);
            }
            else if (indenture.RetainerClanId == playerClanId)
            {
                _notifier.Announce("Your indenture with " + _names.Patron(indenture.LordClanId) + " is ended"
                                   + asTheRetainer);
            }
        }
    }
}
