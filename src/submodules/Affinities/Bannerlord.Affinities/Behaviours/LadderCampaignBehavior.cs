using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Inheritance;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The player's daily round on the ladder and in his company: a day of soldiering, arms earned by
/// renown, a barony recognised or lapsed, a ward come of age, and the king's officers pressing knighthood
/// on a man whose manors are rich enough.
/// </summary>
public sealed class LadderCampaignBehavior : CampaignBehaviorBase
{
    private const float DaysBetweenDistraintSummons = 7f;

    private readonly CampaignLookup _campaignLookup;
    private readonly Muster _muster;
    private readonly LadderAffairs _ladderAffairs;
    private readonly ServiceAffairs _serviceAffairs;
    private readonly ComeOfAgeUseCase _comeOfAgeUseCase;
    private readonly PeerageHerald _peerageHerald;
    private readonly Notifier _notifier;

    private float _lastDistraintSummonsDay = float.MinValue;

    public LadderCampaignBehavior(
        CampaignLookup campaignLookup,
        Muster muster,
        LadderAffairs ladderAffairs,
        ServiceAffairs serviceAffairs,
        ComeOfAgeUseCase comeOfAgeUseCase,
        PeerageHerald peerageHerald,
        Notifier notifier)
    {
        _campaignLookup = campaignLookup;
        _muster = muster;
        _ladderAffairs = ladderAffairs;
        _serviceAffairs = serviceAffairs;
        _comeOfAgeUseCase = comeOfAgeUseCase;
        _peerageHerald = peerageHerald;
        _notifier = notifier;
    }

    public override void RegisterEvents()
    {
        // The degree the herald saw is the campaign's that was left, not this one's.
        _peerageHerald.Forget();
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnDailyTick()
    {
        if (!_muster.IsReady || _campaignLookup.PlayerHeroId is null)
        {
            return;
        }

        string? serviceNews = _serviceAffairs.ServeDay();

        if (serviceNews is not null)
        {
            _notifier.Announce(serviceNews);
        }

        _ladderAffairs.RecogniseStanding();

        if (_ladderAffairs.LapseBaronies())
        {
            _notifier.Announce("Your house holds no title any more. You are a knight again.");
        }

        if (_comeOfAgeUseCase.Execute(_campaignLookup.PlayerClanId!, Hero.MainHero.Age) > 0)
        {
            _notifier.Announce("You are of age. Your wardship is over, and you may sue out livery of your manors.");
        }

        SummonToKnighthood();
    }

    private void SummonToKnighthood()
    {
        if (!_ladderAffairs.IsDistraintDue
            || _campaignLookup.Today - _lastDistraintSummonsDay < DaysBetweenDistraintSummons)
        {
            return;
        }

        _lastDistraintSummonsDay = _campaignLookup.Today;
        _notifier.Ask(
            "Distraint of knighthood",
            "Your manors bring in enough that the king's officers require you to take up knighthood. "
            + "The fees come to " + _ladderAffairs.KnightingFee + " denars. Or pay a fine of "
            + _ladderAffairs.DistraintFine + " denars and be left in peace for a year.",
            "Take knighthood", "Pay the fine",
            () => _notifier.Show(_ladderAffairs.TakeKnighthood()),
            () => _notifier.Show(_ladderAffairs.PayDistraintFine()));
    }
}
