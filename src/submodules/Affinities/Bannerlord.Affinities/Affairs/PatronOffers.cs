using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What a lord offers the player unasked, when a deed has just raised him in the lord's eyes: to
/// dub an esquire on the field, or to retain a gentleman. The offer comes by a messenger, who waits
/// for the player's answer on the map; the player may always decline, or think on it, and the
/// lord's talk and the ledger keep the request open as before.
/// </summary>
public sealed class PatronOffers
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IFavourLedger _favourLedger;
    private readonly StandingLadder _standingLadder;
    private readonly DubKnightUseCase _dubKnightUseCase;
    private readonly SeekIndentureUseCase _seekIndentureUseCase;
    private readonly MessengerPost _messengerPost;
    private readonly PatronageRules _patronageRules;
    private readonly QuarrelRules _quarrelRules;

    public PatronOffers(
        CampaignLookup campaignLookup,
        IFavourLedger favourLedger,
        StandingLadder standingLadder,
        DubKnightUseCase dubKnightUseCase,
        SeekIndentureUseCase seekIndentureUseCase,
        MessengerPost messengerPost,
        PatronageRules patronageRules,
        QuarrelRules quarrelRules)
    {
        _campaignLookup = campaignLookup;
        _favourLedger = favourLedger;
        _standingLadder = standingLadder;
        _dubKnightUseCase = dubKnightUseCase;
        _seekIndentureUseCase = seekIndentureUseCase;
        _messengerPost = messengerPost;
        _patronageRules = patronageRules;
        _quarrelRules = quarrelRules;
    }

    /// <summary>
    /// Sends the lord's offer after a victory at his side. Returns whether he made one. He offers
    /// knighthood only when he would give it, so not after a skirmish with bandits alone.
    /// </summary>
    public bool AfterVictoryWith(string lordClanId)
    {
        float today = _campaignLookup.Today;
        MessengerKind? kind = WouldDub(lordClanId) ? MessengerKind.KnighthoodOffered :
            WouldRetain(lordClanId) ? MessengerKind.LiveryOffered :
            null;

        if (kind is null)
        {
            return false;
        }

        _messengerPost.Send(kind.Value, lordClanId, today, today + _quarrelRules.OfferLapsesDays);

        return true;
    }

    /// <summary>Whether the lord would dub the player knight now.</summary>
    public bool WouldDub(string lordClanId) =>
        _dubKnightUseCase.Refusal(_campaignLookup.PlayerHeroId!, lordClanId, _campaignLookup.Today) is null;

    /// <summary>Whether the lord would offer a gentleman his livery now.</summary>
    public bool WouldRetain(string lordClanId)
    {
        string heroId = _campaignLookup.PlayerHeroId!;

        return _standingLadder.RankOf(heroId) == Dignity.Gentleman
               && _favourLedger.FavourWith(heroId, lordClanId) >= _patronageRules.FavourForIndenture
               && _seekIndentureUseCase.Refusal(_campaignLookup.PlayerClanId!, lordClanId) is null;
    }
}
