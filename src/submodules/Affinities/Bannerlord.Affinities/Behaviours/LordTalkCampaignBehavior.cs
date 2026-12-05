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
/// refusal says why. A request the player has climbed past is not his to make: a baron is offered
/// no place in a company and no promise of a barony, only an esquire asks knighthood, and nobody
/// asks the livery of a lord who does not outrank him.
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
    private readonly PatronageRules _patronageRules;
    private readonly StandingRules _standingRules;
    private readonly Notifier _notifier;
    private readonly Pronouns _pronouns;

    public LordTalkCampaignBehavior(
        Muster muster,
        LadderAffairs ladderAffairs,
        ServiceAffairs serviceAffairs,
        PatronageAffairs patronageAffairs,
        PatronageRules patronageRules,
        StandingRules standingRules,
        Notifier notifier,
        Pronouns pronouns)
    {
        _muster = muster;
        _ladderAffairs = ladderAffairs;
        _serviceAffairs = serviceAffairs;
        _patronageAffairs = patronageAffairs;
        _patronageRules = patronageRules;
        _standingRules = standingRules;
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
            () => _serviceAffairs.Current is null && _serviceAffairs.MaySoldier, () => _serviceAffairs.Enlist(Lord));
        Ask(starter, "discharge", "{=!}I ask leave to quit your company.",
            () => _serviceAffairs.Current?.LordClanId == LordClanId, _serviceAffairs.Discharge);
        Ask(starter, "indenture", "{=!}I would wear your livery and be your man, in peace and war. (Needs "
            + _patronageRules.FavourForIndenture + " favour)",
            () => IsHeadOfHouse && _patronageAffairs.LordClanId != LordClanId && !IsNoGreaterThanThePlayer,
            () => _patronageAffairs.SeekIndenture(LordClanId));
        Ask(starter, "dubbing", "{=!}I have fought at your side. I ask knighthood at your hand. (Needs "
            + _standingRules.FavourForDubbing + " favour, spends " + _standingRules.FavourSpentOnDubbing + ")",
            () => IsHeadOfHouse && _ladderAffairs.Rank == Dignity.Esquire && _patronageAffairs.MakesKnights(LordClanId),
            () => _patronageAffairs.AskDubbing(LordClanId));
        Ask(starter, "manor", "{=!}Your man asks a manor of you, to hold of your gift. (Needs "
            + _patronageRules.FavourForManor + " favour, spends " + _patronageRules.FavourSpentOnManor + ")",
            () => IsHeadOfHouse && _patronageAffairs.LordClanId == LordClanId,
            () => _patronageAffairs.PetitionManor(LordClanId));
        Ask(starter, "promise", "{=!}Promise me a barony from your enemy's lands, and I am yours in this quarrel. (Needs "
            + _patronageRules.FavourForPromise + " favour, spends " + _patronageRules.FavourSpentOnPromise + ")",
            () => IsHeadOfHouse && _patronageRules.PromiseIsAheadOf(_ladderAffairs.Rank),
            () => _patronageAffairs.AskPromise(LordClanId));
        Ask(starter, "leave", "{=!}I ask to be released from my indenture.",
            () => _patronageAffairs.LordClanId == LordClanId, _patronageAffairs.LeaveLord);

        starter.AddPlayerLine("affinities_never_mind", Options, BackToHub, "{=!}Never mind.", null, null);
        starter.AddDialogLine("affinities_answers", Answer, BackToHub, "{=!}{AFFINITIES_ANSWER}", null, null);
    }

    private Hero Lord => Hero.OneToOneConversationHero;

    private string LordClanId => Lord.Clan.StringId;

    private bool IsHeadOfHouse => Lord.Clan.Leader == Lord;

    private bool IsNoGreaterThanThePlayer =>
        _patronageAffairs.BarToIndenture(LordClanId) == IndentureResult.LordNotGreater;

    private void Ask(CampaignGameStarter starter, string id, string line, Func<bool> isOffered, Func<Outcome> ask)
    {
        starter.AddPlayerLine(
            "affinities_ask_" + id, Options, Answer, line,
            () => isOffered(),
            () =>
            {
                Outcome outcome = ask();
                MBTextManager.SetTextVariable(
                    "AFFINITIES_ANSWER",
                    outcome.Succeeded
                        ? "So be it. You have my word on it."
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
               && !lord.MapFaction.IsAtWarWith(Hero.MainHero.MapFaction);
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
