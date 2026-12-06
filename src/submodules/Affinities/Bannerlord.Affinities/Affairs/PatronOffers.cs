using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What a lord offers the player unasked, when a deed has just raised him in the lord's eyes: to
/// dub an esquire on the field, or to retain a gentleman. The player may always decline.
/// </summary>
public sealed class PatronOffers
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IFavourLedger _favourLedger;
    private readonly StandingLadder _standingLadder;
    private readonly DubKnightUseCase _dubKnightUseCase;
    private readonly SeekIndentureUseCase _seekIndentureUseCase;
    private readonly PatronageAffairs _patronageAffairs;
    private readonly PatronageRules _patronageRules;
    private readonly Notifier _notifier;
    private readonly Names _names;

    public PatronOffers(
        CampaignLookup campaignLookup,
        IFavourLedger favourLedger,
        StandingLadder standingLadder,
        DubKnightUseCase dubKnightUseCase,
        SeekIndentureUseCase seekIndentureUseCase,
        PatronageAffairs patronageAffairs,
        PatronageRules patronageRules,
        Notifier notifier,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _favourLedger = favourLedger;
        _standingLadder = standingLadder;
        _dubKnightUseCase = dubKnightUseCase;
        _seekIndentureUseCase = seekIndentureUseCase;
        _patronageAffairs = patronageAffairs;
        _patronageRules = patronageRules;
        _notifier = notifier;
        _names = names;
    }

    /// <summary>
    /// Makes the lord's offer after a victory at his side. Returns whether he made one. He offers
    /// knighthood only when he would give it, so not after a skirmish with bandits alone.
    /// </summary>
    public bool AfterVictoryWith(string lordClanId)
    {
        string heroId = _campaignLookup.PlayerHeroId!;
        Dignity rank = _standingLadder.RankOf(heroId);
        int favour = _favourLedger.FavourWith(heroId, lordClanId);
        string lordName = _names.Patron(lordClanId);

        if (_dubKnightUseCase.Refusal(heroId, lordClanId, _campaignLookup.Today) is null)
        {
            _notifier.Ask(
                "Knighthood on the field",
                lordName + " calls you forward before the host. He would dub you knight for this day's work.",
                "Kneel", "Decline",
                () => _notifier.Show(_patronageAffairs.AnswerFieldDubbing(lordClanId)),
                () => { });
            return true;
        }

        bool wouldRetain = rank == Dignity.Gentleman
                           && favour >= _patronageRules.FavourForIndenture
                           && _seekIndentureUseCase.Refusal(_campaignLookup.PlayerClanId!, lordClanId) is null;

        if (!wouldRetain)
        {
            return false;
        }

        _notifier.Ask(
            "An offer of livery",
            lordName + " has marked how you fight. He offers to retain you by indenture, for a yearly fee and his good lordship.",
            "Take his livery", "Decline",
            () => _notifier.Show(_patronageAffairs.SeekIndenture(lordClanId)),
            () => { });

        return true;
    }
}
