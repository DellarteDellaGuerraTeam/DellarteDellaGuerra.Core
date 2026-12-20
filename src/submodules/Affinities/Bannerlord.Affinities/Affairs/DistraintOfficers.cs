using Bannerlord.Affinities.Adapters;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The king's officers pressing knighthood on a man whose manors bring in enough. They are asked
/// at the daily round, and at once when a purchase or a lord's grant raises his rents, so that
/// they come the moment he crosses the line, and then not again before their interval has run.
/// </summary>
public sealed class DistraintOfficers
{
    private readonly CampaignLookup _campaignLookup;
    private readonly LadderAffairs _ladderAffairs;
    private readonly DistraintSummons _distraintSummons;
    private readonly Notifier _notifier;
    private readonly DistraintPrompt _distraintPrompt;

    public DistraintOfficers(
        CampaignLookup campaignLookup,
        LadderAffairs ladderAffairs,
        DistraintSummons distraintSummons,
        Notifier notifier,
        DistraintPrompt distraintPrompt)
    {
        _campaignLookup = campaignLookup;
        _ladderAffairs = ladderAffairs;
        _distraintSummons = distraintSummons;
        _notifier = notifier;
        _distraintPrompt = distraintPrompt;
    }

    /// <summary>Summons the player when distraint is due and the officers may call today.</summary>
    public void Call()
    {
        if (_campaignLookup.PlayerHeroId is null
            || !_ladderAffairs.IsDistraintDue
            || !_distraintSummons.MayCall(_campaignLookup.Today))
        {
            return;
        }

        _distraintSummons.Called(_campaignLookup.Today);
        _notifier.Ask(
            _distraintPrompt.Title,
            _distraintPrompt.Question(_ladderAffairs.KnightingFee, _ladderAffairs.DistraintFine),
            _distraintPrompt.TakeKnighthoodLabel, _distraintPrompt.NotNowLabel,
            () => _notifier.Show(_ladderAffairs.TakeKnighthood()),
            // The game runs this on Esc too, so it does nothing: the fine is paid on the Standing page.
            () => { });
    }
}
