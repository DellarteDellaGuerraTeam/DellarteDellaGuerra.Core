using System.Collections.Generic;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Tells the player what the weekly review of the affinities ended for him: the houses that left
/// his service with the offices of his gift they give up, and his own indenture when his lord's
/// realm, degree or house no longer allows it, or when the two houses go to war.
/// </summary>
public sealed class ReviewTidings
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Notifier _notifier;
    private readonly OfficesGivenBack _officesGivenBack;
    private readonly Names _names;

    public ReviewTidings(CampaignLookup campaignLookup, Notifier notifier, OfficesGivenBack officesGivenBack, Names names)
    {
        _campaignLookup = campaignLookup;
        _notifier = notifier;
        _officesGivenBack = officesGivenBack;
        _names = names;
    }

    /// <summary>
    /// Tells what the review ended for the player. The gifts noted are the offices of his gift as
    /// they stood before the review, by the house that held them.
    /// </summary>
    public void Tell(AffinityReview review, IReadOnlyDictionary<string, IReadOnlyList<Office>> giftsNoted)
    {
        Tell(review.RealmParted, ": you are no longer of their realm.", ": you are no longer of one realm.", giftsNoted);
        Tell(review.Outgrown, ": they stand above you now.", ": you stand above your lord now.", giftsNoted);
        Tell(review.NameSunk, ": your name for good lordship has sunk too low.", ".", giftsNoted);
        Tell(review.HouseGone, ": their house is no more.", ": that house is no more.", giftsNoted);
        Tell(review.Hostile, ": your houses are at war.", ": your houses are at war.", giftsNoted);
    }

    private void Tell(
        IReadOnlyList<Indenture> ended,
        string asTheLord,
        string asTheRetainer,
        IReadOnlyDictionary<string, IReadOnlyList<Office>> giftsNoted)
    {
        string? playerClanId = _campaignLookup.PlayerClanId;

        foreach (Indenture indenture in ended)
        {
            if (indenture.LordClanId == playerClanId)
            {
                _notifier.Announce(_names.Patron(indenture.RetainerClanId) + " leaves your service" + asTheLord);
                _officesGivenBack.Tell(giftsNoted, indenture.RetainerClanId);
            }
            else if (indenture.RetainerClanId == playerClanId)
            {
                _notifier.Announce("Your indenture with " + _names.Patron(indenture.LordClanId) + " is ended"
                                   + asTheRetainer);
            }
        }
    }
}
