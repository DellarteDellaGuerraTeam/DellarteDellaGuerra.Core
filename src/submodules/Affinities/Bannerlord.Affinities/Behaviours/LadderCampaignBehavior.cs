using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Inheritance;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The player's daily round on the ladder and in his company: a day of soldiering, arms earned by
/// renown, a barony recognised or lapsed, a ward come of age, and the king's officers pressing knighthood
/// on a man whose manors are rich enough. The herald of the peerage takes his first look as the
/// session starts.
/// </summary>
public sealed class LadderCampaignBehavior : CampaignBehaviorBase
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Muster _muster;
    private readonly LadderAffairs _ladderAffairs;
    private readonly ServiceAffairs _serviceAffairs;
    private readonly ComeOfAgeUseCase _comeOfAgeUseCase;
    private readonly PeerageHerald _peerageHerald;
    private readonly DistraintOfficers _distraintOfficers;
    private readonly Notifier _notifier;

    public LadderCampaignBehavior(
        CampaignLookup campaignLookup,
        Muster muster,
        LadderAffairs ladderAffairs,
        ServiceAffairs serviceAffairs,
        ComeOfAgeUseCase comeOfAgeUseCase,
        PeerageHerald peerageHerald,
        DistraintOfficers distraintOfficers,
        Notifier notifier)
    {
        _campaignLookup = campaignLookup;
        _muster = muster;
        _ladderAffairs = ladderAffairs;
        _serviceAffairs = serviceAffairs;
        _comeOfAgeUseCase = comeOfAgeUseCase;
        _peerageHerald = peerageHerald;
        _distraintOfficers = distraintOfficers;
        _notifier = notifier;
    }

    public override void RegisterEvents()
    {
        // The degree the herald saw is the campaign's that was left, not this one's.
        _peerageHerald.Forget();
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    /// <summary>
    /// A herald who learned the house's degree from the save keeps it. One from a save that never
    /// held it takes his first look here, once the world is mustered: the host's shires may not be
    /// drawn yet as the session starts, and then his first look waits for the first round.
    /// </summary>
    private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
    {
        if (_muster.IsReady && _campaignLookup.PlayerClanId is { } playerClanId)
        {
            _peerageHerald.TakeFirstLook(playerClanId);
        }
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

        _distraintOfficers.Call();
    }
}
