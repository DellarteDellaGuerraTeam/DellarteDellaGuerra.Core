using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Domain.Retaining;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The quarrel in talk, on the same hub as the other affinity lines: while a neighbour disputes
/// the player's manor or office, he may ask the lord whose livery he wears for maintenance. It
/// spends favour with the lord and puts the lord's weight with his; the end is told on the map.
/// </summary>
public sealed class QuarrelTalkCampaignBehavior : CampaignBehaviorBase
{
    private const string Hub = "hero_main_options";
    private const string Answer = "affinities_quarrel_answer";
    private const string BackToHub = "lord_pretalk";
    private const string LineVariable = "AFFINITIES_QUARREL_LINE";
    private const string AnswerVariable = "AFFINITIES_QUARREL_ANSWER";

    private readonly TalkPartner _talkPartner;
    private readonly CampaignLookup _campaignLookup;
    private readonly Affinity _affinity;
    private readonly IQuarrelRoll _quarrelRoll;
    private readonly AnswerQuarrelUseCase _answerQuarrelUseCase;
    private readonly QuarrelTalkWords _quarrelTalkWords;
    private readonly QuarrelTidingWords _quarrelTidingWords;
    private readonly Notifier _notifier;

    public QuarrelTalkCampaignBehavior(
        TalkPartner talkPartner,
        CampaignLookup campaignLookup,
        Affinity affinity,
        IQuarrelRoll quarrelRoll,
        AnswerQuarrelUseCase answerQuarrelUseCase,
        QuarrelTalkWords quarrelTalkWords,
        QuarrelTidingWords quarrelTidingWords,
        Notifier notifier)
    {
        _talkPartner = talkPartner;
        _campaignLookup = campaignLookup;
        _affinity = affinity;
        _quarrelRoll = quarrelRoll;
        _answerQuarrelUseCase = answerQuarrelUseCase;
        _quarrelTalkWords = quarrelTalkWords;
        _quarrelTidingWords = quarrelTidingWords;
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
            "affinities_quarrel_ask_lord", Hub, Answer, "{=!}{" + LineVariable + "}", CanAskMaintenance, AskMaintenance);
        starter.AddDialogLine("affinities_quarrel_answers", Answer, BackToHub, "{=!}{" + AnswerVariable + "}", null, null);
    }

    private Quarrel? QuarrelOverMyHolding() =>
        _quarrelRoll.All().FirstOrDefault(quarrel => quarrel.Part == QuarrelPart.HisHolding);

    private bool CanAskMaintenance()
    {
        Quarrel? quarrel = _talkPartner.IsHeadOfAnotherHouse() ? QuarrelOverMyHolding() : null;

        if (quarrel is null || _affinity.LordOf(Clan.PlayerClan.StringId) != _talkPartner.ClanId)
        {
            return false;
        }

        MBTextManager.SetTextVariable(LineVariable, _quarrelTalkWords.AskLine(quarrel, _talkPartner.Speaker!.IsFemale));

        return true;
    }

    private void AskMaintenance()
    {
        Quarrel? quarrel = QuarrelOverMyHolding();

        if (quarrel is null)
        {
            return;
        }

        string playerClanId = Clan.PlayerClan.StringId;
        QuarrelOutcome outcome = _answerQuarrelUseCase.Execute(quarrel.Id, QuarrelChoice.AskLord, playerClanId, _campaignLookup.Today);
        string answer = _quarrelTalkWords.LordAnswers(outcome);
        MBTextManager.SetTextVariable(AnswerVariable, answer);

        // Said to his face; written to the log too, so a test can read what was answered.
        _notifier.Log(_talkPartner.Speaker!.Name + ": " + answer);
        string? tiding = _quarrelTidingWords.Of(outcome, playerClanId);

        if (tiding is not null)
        {
            _notifier.Log(tiding);
        }
    }
}
