using System;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Service;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// What the player can ask of a lord face to face: a place in his company, his livery, knighthood,
/// a manor, or the promise of a barony. Each request says what favour it needs and spends, and a
/// refusal says why. Which requests are offered, and so whether the talk opens at all, is decided
/// by <see cref="LordRequests"/>; what the lord says when he grants one, by <see cref="LordAnswers"/>.
/// </summary>
public sealed class LordTalkCampaignBehavior : CampaignBehaviorBase
{
    private const string Hub = "hero_main_options";
    private const string LordHears = "affinities_lord_hears";
    private const string Options = "affinities_options";
    private const string Answer = "affinities_answer";
    private const string BackToHub = "lord_pretalk";

    private readonly Muster _muster;
    private readonly LadderAffairs _ladderAffairs;
    private readonly ServiceAffairs _serviceAffairs;
    private readonly PatronageAffairs _patronageAffairs;
    private readonly PromiseRequestAffairs _promiseRequestAffairs;
    private readonly PatronageRules _patronageRules;
    private readonly StandingRules _standingRules;
    private readonly LordRequests _lordRequests;
    private readonly LordAnswers _lordAnswers;
    private readonly Notifier _notifier;
    private readonly Pronouns _pronouns;

    public LordTalkCampaignBehavior(
        Muster muster,
        LadderAffairs ladderAffairs,
        ServiceAffairs serviceAffairs,
        PatronageAffairs patronageAffairs,
        PromiseRequestAffairs promiseRequestAffairs,
        PatronageRules patronageRules,
        StandingRules standingRules,
        LordRequests lordRequests,
        LordAnswers lordAnswers,
        Notifier notifier,
        Pronouns pronouns)
    {
        _muster = muster;
        _ladderAffairs = ladderAffairs;
        _serviceAffairs = serviceAffairs;
        _patronageAffairs = patronageAffairs;
        _promiseRequestAffairs = promiseRequestAffairs;
        _patronageRules = patronageRules;
        _standingRules = standingRules;
        _lordRequests = lordRequests;
        _lordAnswers = lordAnswers;
        _notifier = notifier;
        _pronouns = pronouns;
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
            "affinities_open", Hub, LordHears, "{=!}I would speak of service and lordship.", CanSpeakOfService, null);
        starter.AddDialogLine("affinities_hears", LordHears, Options, "{=!}{AFFINITIES_GREETING}", Greet, null);

        Ask(starter, "enlist", "{=!}Take me into your company. I will fight for your wages.",
            _lordRequests.Enlist, () => _serviceAffairs.Enlist(Lord), _lordAnswers.Enlisted());
        Ask(starter, "discharge", "{=!}I ask leave to quit your company.",
            _lordRequests.Discharge, _serviceAffairs.Discharge, _lordAnswers.Discharged());
        Ask(starter, "indenture", "{=!}I would wear your livery and be your man, in peace and war. (Needs "
            + _patronageRules.FavourForIndenture + " favour)",
            _lordRequests.Indenture, () => _patronageAffairs.SeekIndenture(LordClanId), _lordAnswers.Retained());
        Ask(starter, "dubbing", "{=!}I have fought at your side. I ask knighthood at your hand. (Needs "
            + _standingRules.FavourForDubbing + " favour, spends " + _standingRules.FavourSpentOnDubbing + ")",
            _lordRequests.Dubbing, () => _patronageAffairs.AskDubbing(LordClanId), _lordAnswers.Dubbed());
        Ask(starter, "manor", "{=!}Your man asks a manor of you, to hold of your gift. (Needs "
            + _patronageRules.FavourForManor + " favour, spends " + _patronageRules.FavourSpentOnManor + ")",
            _lordRequests.Manor, () => _patronageAffairs.PetitionManor(LordClanId), _lordAnswers.ManorGranted());
        Ask(starter, "promise", "{=!}Promise me a barony from your enemy's lands, and I am yours in this quarrel. (Needs "
            + _patronageRules.FavourForPromise + " favour, spends " + _patronageRules.FavourSpentOnPromise + ")",
            _lordRequests.Promise, () => _promiseRequestAffairs.AskPromise(LordClanId), _lordAnswers.Promised());
        Ask(starter, "leave", "{=!}" + _lordRequests.LeaveWords(),
            _lordRequests.Leave, _patronageAffairs.AskRelease, _lordAnswers.Released());

        starter.AddPlayerLine("affinities_never_mind", Options, BackToHub, "{=!}Never mind.", null, null);
        starter.AddDialogLine("affinities_answers", Answer, BackToHub, "{=!}{AFFINITIES_ANSWER}", null, null);
    }

    private Hero Lord => Hero.OneToOneConversationHero;

    private string LordClanId => Lord.Clan.StringId;

    /// <summary>How the player stands with the lord he is speaking to, read afresh each time a line is weighed.</summary>
    private TalkFacts Facts() => new(
        IsHeadOfHouse: Lord.Clan.Leader == Lord,
        IsEnlisted: _serviceAffairs.Current is not null,
        MaySoldier: _serviceAffairs.MaySoldier,
        SoldiersForHim: _serviceAffairs.Current?.LordClanId == LordClanId,
        RetainedByHim: _patronageAffairs.LordClanId == LordClanId,
        LordIsGreater: _patronageAffairs.BarToIndenture(LordClanId) != IndentureResult.LordNotGreater,
        MakesKnights: _patronageAffairs.MakesKnights(LordClanId),
        Rank: _ladderAffairs.Rank);

    private void Ask(
        CampaignGameStarter starter,
        string id,
        string line,
        Func<TalkFacts, bool> isOffered,
        Func<Outcome> ask,
        string granted)
    {
        starter.AddPlayerLine(
            "affinities_ask_" + id, Options, Answer, line,
            () => isOffered(Facts()),
            () =>
            {
                Outcome outcome = ask();
                MBTextManager.SetTextVariable(
                    "AFFINITIES_ANSWER",
                    outcome.Succeeded
                        ? granted
                        : _pronouns.For(Lord.IsFemale, "No. Not as things stand. (" + outcome.Message
                            + " Your favour with him: " + _serviceAffairs.FavourWith(LordClanId) + ".)"));

                // A refusal is already said to his face; only what was granted goes to the log as well.
                if (outcome.Succeeded)
                {
                    _notifier.Show(outcome);
                }
            });
    }

    private bool CanSpeakOfService()
    {
        Hero? lord = Hero.OneToOneConversationHero;

        return _muster.IsReady
               && lord is not null
               && lord.IsLord
               && lord.Clan is not null
               && lord.Clan != Clan.PlayerClan
               && !lord.IsPrisoner
               && !lord.MapFaction.IsAtWarWith(Hero.MainHero.MapFaction)
               && _lordRequests.Any(Facts());
    }

    private bool Greet()
    {
        int favour = _serviceAffairs.FavourWith(LordClanId);
        MBTextManager.SetTextVariable(
            "AFFINITIES_GREETING",
            favour >= 40 ? "You have served me well, and I do not forget it. Ask."
            : favour > 0 ? "I have heard your name spoken. What would you have of me?"
            : "I do not know you. But speak.");

        return true;
    }
}
