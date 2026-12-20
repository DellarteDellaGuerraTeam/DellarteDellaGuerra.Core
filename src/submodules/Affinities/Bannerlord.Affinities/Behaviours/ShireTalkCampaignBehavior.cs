using System;
using Bannerlord.Affinities.Affairs;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The talk of the shire, face to face. The head of any house can be asked whose livery he wears
/// and what he holds, and from his answer the player goes on asking what manner of lord his lord
/// is, who rules the shire, whether there is a place going and what news there is, until he has
/// had enough. His own lord is asked what he would have of him, and his own retainer how his house
/// fares. Only the head of a house answers for it, and not from a prison. A village headman or a
/// town notable is asked whose land it is and what news. The words are the affairs' own; this
/// only places the lines.
/// </summary>
public sealed class ShireTalkCampaignBehavior : CampaignBehaviorBase
{
    private const string Hub = "hero_main_options";
    private const string BackToHub = "lord_pretalk";
    private const string HouseAnswer = "affinities_talk_house";
    private const string Questions = "affinities_talk_questions";
    private const string Answer = "affinities_talk_answer";
    private const string Said = "affinities_talk_said";
    private const string Words = "AFFINITIES_TALK";
    private const string MannerLine = "AFFINITIES_TALK_MANNER";

    private readonly Muster _muster;
    private readonly TalkPartner _talkPartner;
    private readonly HouseQuestion _houseQuestion;
    private readonly MannerQuestion _mannerQuestion;
    private readonly ShireQuestion _shireQuestion;
    private readonly PlacesQuestion _placesQuestion;
    private readonly NewsQuestion _newsQuestion;
    private readonly OwnLordQuestion _ownLordQuestion;
    private readonly OwnManQuestion _ownManQuestion;
    private readonly NotableTalkAnswers _notableTalkAnswers;
    private readonly ILogger<ShireTalkCampaignBehavior> _logger;

    public ShireTalkCampaignBehavior(
        Muster muster,
        TalkPartner talkPartner,
        HouseQuestion houseQuestion,
        MannerQuestion mannerQuestion,
        ShireQuestion shireQuestion,
        PlacesQuestion placesQuestion,
        NewsQuestion newsQuestion,
        OwnLordQuestion ownLordQuestion,
        OwnManQuestion ownManQuestion,
        NotableTalkAnswers notableTalkAnswers,
        ILogger<ShireTalkCampaignBehavior> logger)
    {
        _muster = muster;
        _talkPartner = talkPartner;
        _houseQuestion = houseQuestion;
        _mannerQuestion = mannerQuestion;
        _shireQuestion = shireQuestion;
        _placesQuestion = placesQuestion;
        _newsQuestion = newsQuestion;
        _ownLordQuestion = ownLordQuestion;
        _ownManQuestion = ownManQuestion;
        _notableTalkAnswers = notableTalkAnswers;
        _logger = logger;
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
        AddLordQuestions(starter);

        starter.AddPlayerLine("affinities_talk_own_lord", Hub, Said, "{=!}" + _ownLordQuestion.Line,
            () => SpeaksForAHouse() && _ownLordQuestion.IsYourLord(_talkPartner.ClanId) && _talkPartner.HailAsLordly(),
            () => Say(_ownLordQuestion.Answer(_talkPartner.ClanId)));
        starter.AddPlayerLine("affinities_talk_own_man", Hub, Said, "{=!}" + _ownManQuestion.Line,
            () => SpeaksForAHouse() && _ownManQuestion.IsYourMan(_talkPartner.ClanId),
            () => Say(_ownManQuestion.Answer(_talkPartner.ClanId)));

        starter.AddPlayerLine("affinities_talk_land", Hub, Said, "{=!}Whose land is this?",
            () => NotablePlace() is not null, () => Say(_notableTalkAnswers.Land(NotablePlace()!.StringId)));
        starter.AddPlayerLine("affinities_talk_notable_news", Hub, Said, "{=!}What news?",
            () => NotablePlace() is not null, () => Say(_notableTalkAnswers.News(NotablePlace()!.StringId, hear: true)));

        starter.AddDialogLine("affinities_talk_said", Said, BackToHub, "{=!}{" + Words + "}", null, null);
    }

    private void AddLordQuestions(CampaignGameStarter starter)
    {
        starter.AddPlayerLine("affinities_talk_open", Hub, HouseAnswer, "{=!}" + _houseQuestion.Line,
            SpeaksForAHouse,
            () =>
            {
                MBTextManager.SetTextVariable(MannerLine, _mannerQuestion.Line(_talkPartner.ClanId));
                Say(_houseQuestion.Answer(_talkPartner.ClanId));
            });
        starter.AddDialogLine("affinities_talk_house_said", HouseAnswer, Questions, "{=!}{" + Words + "}", null, null);

        Ask(starter, "manner", "{=!}{" + MannerLine + "}", () => _mannerQuestion.Answer(_talkPartner.ClanId));
        Ask(starter, "shire", "{=!}" + _shireQuestion.Line, () => _shireQuestion.Answer(_talkPartner.ClanId));
        Ask(starter, "places", "{=!}" + _placesQuestion.Line, () => _placesQuestion.Answer(_talkPartner.ClanId));
        Ask(starter, "news", "{=!}" + _newsQuestion.Line, () => _newsQuestion.Answer(_talkPartner.ClanId, hear: true));
        starter.AddPlayerLine("affinities_talk_enough", Questions, BackToHub, "{=!}Enough of that.", null, null);

        starter.AddDialogLine("affinities_talk_answered", Answer, Questions, "{=!}{" + Words + "}", null, null);
    }

    private void Ask(CampaignGameStarter starter, string id, string line, Func<string> answer)
    {
        starter.AddPlayerLine("affinities_talk_ask_" + id, Questions, Answer, line, null, () => Say(answer()));
    }

    /// <summary>Whatever is said is written to the log as well, so a test can read the talk.</summary>
    private void Say(string? words)
    {
        string said = words ?? "";
        MBTextManager.SetTextVariable(Words, said);
        _logger.LogInformation("Affinities talk: {Speaker}: {Words}", _talkPartner.Speaker?.Name?.ToString(), said);
    }

    /// <summary>Every answer speaks for the house, so only its head gives them, free and at peace with the player.</summary>
    private bool SpeaksForAHouse() => _talkPartner.IsHeadOfAnotherHouse() && _talkPartner.IsAtPeaceWithThePlayer();

    private Settlement? NotablePlace()
    {
        Hero? notable = _talkPartner.Speaker;

        return _muster.IsReady && notable is not null && notable.IsNotable
            ? notable.CurrentSettlement ?? notable.HomeSettlement
            : null;
    }
}
