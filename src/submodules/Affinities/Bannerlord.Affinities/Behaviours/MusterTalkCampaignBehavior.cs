using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Retaining;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The muster in talk, on the same hub as the other affinity lines. The player as a lord calls the
/// head of a house of his livery to ride with him, or gives him leave to go home. The player as a
/// retainer hears from his own lord of the muster he was summoned to, or of the one he shirked.
/// </summary>
public sealed class MusterTalkCampaignBehavior : CampaignBehaviorBase
{
    private const string Hub = "hero_main_options";
    private const string Answer = "affinities_muster_answer";
    private const string BackToHub = "lord_pretalk";

    private readonly TalkPartner _talkPartner;
    private readonly CampaignLookup _campaignLookup;
    private readonly Affinity _affinity;
    private readonly MusterAffairs _musterAffairs;
    private readonly MusterWords _musterWords;
    private readonly MusterField _musterField;
    private readonly Notifier _notifier;

    public MusterTalkCampaignBehavior(
        TalkPartner talkPartner,
        CampaignLookup campaignLookup,
        Affinity affinity,
        MusterAffairs musterAffairs,
        MusterWords musterWords,
        MusterField musterField,
        Notifier notifier)
    {
        _talkPartner = talkPartner;
        _campaignLookup = campaignLookup;
        _affinity = affinity;
        _musterAffairs = musterAffairs;
        _musterWords = musterWords;
        _musterField = musterField;
        _notifier = notifier;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnSessionLaunched(CampaignGameStarter starter)
    {
        starter.AddPlayerLine(
            "affinities_muster_call_one", Hub, Answer, "{=!}" + _musterWords.CallOneLine,
            () => IsMyRetainer() && !_musterAffairs.IsCalled(PlayerClanId, LordClanId), CallOne);
        starter.AddPlayerLine(
            "affinities_muster_send_home", Hub, Answer, "{=!}" + _musterWords.SendHomeLine,
            () => IsMyRetainer() && _musterAffairs.IsCalled(PlayerClanId, LordClanId), SendHome);
        starter.AddPlayerLine(
            "affinities_muster_ask_lord", Hub, Answer, "{=!}" + _musterWords.AskLordLine, LordHasWordsForMe, null);
        starter.AddDialogLine("affinities_muster_answers", Answer, BackToHub, "{=!}{AFFINITIES_MUSTER_ANSWER}", null, null);
    }

    private Hero? Lord => _talkPartner.Speaker;

    private string LordClanId => Lord!.Clan.StringId;

    private string PlayerClanId => Clan.PlayerClan.StringId;

    private bool IsMyRetainer() => _talkPartner.IsHeadOfAnotherHouse() && _affinity.LordOf(LordClanId) == PlayerClanId;

    private bool LordHasWordsForMe()
    {
        string? words = _talkPartner.IsHeadOfAnotherHouse()
            ? _musterAffairs.LordSays(PlayerClanId, LordClanId, _campaignLookup.Today)
            : null;

        if (words is not null)
        {
            _talkPartner.HailAsLordly();
            MBTextManager.SetTextVariable("AFFINITIES_MUSTER_ANSWER", words);
        }

        return words is not null;
    }

    private void CallOne()
    {
        string answer = _musterAffairs.CallOne(PlayerClanId, LordClanId, _campaignLookup.Today, Hero.MainHero.IsFemale);
        MBTextManager.SetTextVariable("AFFINITIES_MUSTER_ANSWER", answer);
        _musterField.Rouse(new[] { LordClanId });

        // Said to his face; written to the log too, so a test can read what was answered.
        _notifier.Log(Lord!.Name + ": " + answer);
    }

    private void SendHome()
    {
        string? tiding = _musterAffairs.SendHome(PlayerClanId, LordClanId, _campaignLookup.Today);
        MBTextManager.SetTextVariable("AFFINITIES_MUSTER_ANSWER", _musterWords.RetainerGoesHome(Hero.MainHero.IsFemale));
        _musterField.Rouse(new[] { LordClanId });

        if (tiding is not null)
        {
            _notifier.Log(tiding);
        }
    }
}
