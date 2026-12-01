using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// The part of the Affinity page about the esquires of the player's livery: a row for each house
/// whose head he could dub a knight today. A ledger row carries one button and a retainer's row
/// already has "Dismiss", so the offer is a row of its own.
/// </summary>
public sealed class DubbingSection
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Affinity _affinity;
    private readonly DubbingAffairs _dubbingAffairs;
    private readonly Names _names;

    public DubbingSection(CampaignLookup campaignLookup, Affinity affinity, DubbingAffairs dubbingAffairs, Names names)
    {
        _campaignLookup = campaignLookup;
        _affinity = affinity;
        _dubbingAffairs = dubbingAffairs;
        _names = names;
    }

    /// <summary>One row for each retainer whose head the player could dub today; nothing when there is none.</summary>
    public IReadOnlyList<LedgerRow> Offers() =>
        _affinity.RetainersOf(_campaignLookup.PlayerClanId!)
            .Where(_dubbingAffairs.CouldDub)
            .Select(clanId => new LedgerRow(
                _names.Patron(clanId),
                "An esquire's house of your livery that won a battle at your side. Dubbing "
                + _dubbingAffairs.HeadOf(clanId) + " a knight rewards your man and raises your name for good lordship.",
                "",
                "Dub knight",
                () => _dubbingAffairs.Dub(clanId)))
            .ToList();

    /// <summary>
    /// What a retainer's own row adds about knighthood: an esquire's house that cannot be dubbed
    /// yet has no offer row, so its own row says why. Empty for every other house.
    /// </summary>
    public string RetainerNote(string clanId)
    {
        string? whyNotYet = _dubbingAffairs.WhyNotYet(clanId);

        return whyNotYet is null ? "" : " " + whyNotYet;
    }
}
