using System;
using Bannerlord.Affinities.Affairs;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// The talk of the shire, face to face. Any lord of a house can be asked whose livery he wears and
/// what he holds, and from his answer the player goes on asking what manner of lord his lord is,
/// who rules the shire, whether there is a place going and what news there is, until he has had
/// enough. His own lord is asked what he would have of him, and his own retainer how his house
/// fares. A village headman or a town notable is asked whose land it is and what news. The words
/// are the affairs' own; this only places the lines.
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
    private const string MannerQuestion = "AFFINITIES_TALK_MANNER";

    private readonly Muster _muster;
    private readonly LordTalkAnswers _lordTalkAnswers;
    private readonly BondTalkAnswers _bondTalkAnswers;
    private readonly NotableTalkAnswers _notableTalkAnswers;
    private readonly ILogger<ShireTalkCampaignBehavior> _logger;

    public ShireTalkCampaignBehavior(
        Muster muster,
        LordTalkAnswers lordTalkAnswers,
        BondTalkAnswers bondTalkAnswers,
        NotableTalkAnswers notableTalkAnswers,
        ILogger<ShireTalkCampaignBehavior> logger)
    {
        _muster = muster;
        _lordTalkAnswers = lordTalkAnswers;
        _bondTalkAnswers = bondTalkAnswers;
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

        starter.AddPlayerLine("affinities_talk_own_lord", Hub, Said, "{=!}What would you have of me, my lord?",
            () => IsLordOfAHouse() && _bondTalkAnswers.IsYourLord(ClanId),
            () => Say(_bondTalkAnswers.FromYourLord(ClanId)));
        starter.AddPlayerLine("affinities_talk_own_man", Hub, Said, "{=!}How does your house fare?",
            () => IsLordOfAHouse() && _bondTalkAnswers.IsYourMan(ClanId),
            () => Say(_bondTalkAnswers.FromYourMan(ClanId)));

        starter.AddPlayerLine("affinities_talk_land", Hub, Said, "{=!}Whose land is this?",
            () => NotablePlace() is not null, () => Say(_notableTalkAnswers.Land(NotablePlace()!.StringId)));
        starter.AddPlayerLine("affinities_talk_notable_news", Hub, Said, "{=!}What news?",
            () => NotablePlace() is not null, () => Say(_notableTalkAnswers.News(NotablePlace()!.StringId, hear: true)));

        starter.AddDialogLine("affinities_talk_said", Said, BackToHub, "{=!}{" + Words + "}", null, null);
    }

    private void AddLordQuestions(CampaignGameStarter starter)
    {
        starter.AddPlayerLine("affinities_talk_open", Hub, HouseAnswer, "{=!}Whose livery do you wear, and what do you hold?",
            IsLordOfAHouse,
            () =>
            {
                MBTextManager.SetTextVariable(MannerQuestion, _lordTalkAnswers.MannerQuestion(ClanId));
                Say(_lordTalkAnswers.House(ClanId));
            });
        starter.AddDialogLine("affinities_talk_house_said", HouseAnswer, Questions, "{=!}{" + Words + "}", null, null);

        Ask(starter, "manner", "{=!}{" + MannerQuestion + "}", () => _lordTalkAnswers.Manner(ClanId));
        Ask(starter, "shire", "{=!}Who rules this shire?", () => _lordTalkAnswers.Shire(ClanId));
        Ask(starter, "places", "{=!}Is there a place going for a man like me?", () => _lordTalkAnswers.Places(ClanId));
        Ask(starter, "news", "{=!}What news of the affinities?", () => _lordTalkAnswers.News(ClanId, hear: true));
        starter.AddPlayerLine("affinities_talk_enough", Questions, BackToHub, "{=!}Enough of that.", null, null);

        starter.AddDialogLine("affinities_talk_answered", Answer, Questions, "{=!}{" + Words + "}", null, null);
    }

    private void Ask(CampaignGameStarter starter, string id, string line, Func<string> answer)
    {
        starter.AddPlayerLine("affinities_talk_ask_" + id, Questions, Answer, line, null, () => Say(answer()));
    }

    private Hero? Speaker => Hero.OneToOneConversationHero;

    private string ClanId => Speaker!.Clan.StringId;

    /// <summary>Whatever is said is written to the log as well, so a test can read the talk.</summary>
    private void Say(string? words)
    {
        string said = words ?? "";
        MBTextManager.SetTextVariable(Words, said);
        _logger.LogInformation("Affinities talk: {Speaker}: {Words}", Speaker?.Name?.ToString(), said);
    }

    private bool IsLordOfAHouse()
    {
        Hero? lord = Speaker;

        return _muster.IsReady
               && lord is not null
               && lord.IsLord
               && lord.Clan?.Leader is not null
               && lord.Clan != Clan.PlayerClan
               && !lord.MapFaction.IsAtWarWith(Hero.MainHero.MapFaction);
    }

    private Settlement? NotablePlace()
    {
        Hero? notable = Speaker;

        return _muster.IsReady && notable is not null && notable.IsNotable
            ? notable.CurrentSettlement ?? notable.HomeSettlement
            : null;
    }
}
