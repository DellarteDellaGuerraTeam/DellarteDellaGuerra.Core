using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace DellarteDellaGuerra.Dialogue.Api.Campaign
{
    public sealed class DadgWandererDialogueBehavior : CampaignBehaviorBase
    {
        private Dictionary<CharacterObject, CharacterObject> _previouslyMetTemplates = new();

        public override void RegisterEvents() =>
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);

        public override void SyncData(IDataStore dataStore)
        {
            dataStore.SyncData("DadgPreviouslyMetWandererTemplates", ref _previouslyMetTemplates);
            _previouslyMetTemplates ??= new Dictionary<CharacterObject, CharacterObject>();
        }

        private void OnSessionLaunched(CampaignGameStarter starter)
        {
            // NPC selection stops at the first matching line; these precede the vanilla capital lookup.
            starter.AddDialogLine("dadg_wanderer_prebackstory", "wanderer_preintroduction",
                "wanderer_introduction_a", "{=!}{WANDERER_PREBACKSTORY}", PreparePreIntroduction, null, 200);
            starter.AddDialogLine("dadg_wanderer_introduction", "wanderer_introduction_a",
                "wanderer_introduction_b", "{=!}{WANDERER_BACKSTORY_A}", PrepareIntroduction, null, 201);
            starter.AddDialogLine("dadg_wanderer_generic", "wanderer_introduction_a",
                "hero_main_options", "{=!}{WANDERER_GENERIC_BACKSTORY}", PrepareGenericIntroduction, null, 200);
        }

        private static Hero? ConversationWanderer()
        {
            var hero = Hero.OneToOneConversationHero;
            return hero?.CharacterObject.Occupation == Occupation.Wanderer && !hero.IsPrisoner ? hero : null;
        }

        private bool PreparePreIntroduction()
        {
            var hero = ConversationWanderer();
            if (hero == null) return false;

            var preamble = (hero.Template == null ? null : FindText("prebackstory", hero.Template)) ??
                           new TextObject("{=ztBKRJCK}There isn't much to tell.");
            if (CampaignMission.Current?.Location != null && CampaignMission.Current.Location.StringId != "tavern")
                preamble = FindText("spc_prebackstory_generic", null) ?? preamble;
            MBTextManager.SetTextVariable("WANDERER_PREBACKSTORY", preamble);
            return true;
        }

        private bool PrepareIntroduction()
        {
            var hero = ConversationWanderer();
            if (hero?.Template == null || IsRepeatedTemplate(hero.Template, hero.CharacterObject)) return false;

            var first = FindText("backstory_a", hero.Template);
            var second = FindText("backstory_b", hero.Template);
            var third = FindText("backstory_c", hero.Template);
            var fourth = FindText("backstory_d", hero.Template);
            var firstResponse = FindText("response_1", hero.Template);
            var secondResponse = FindText("response_2", hero.Template);
            if (first == null || second == null || third == null || fourth == null ||
                firstResponse == null || secondResponse == null) return false;

            _previouslyMetTemplates[hero.Template] = hero.CharacterObject;
            StringHelpers.SetCharacterProperties("CONVERSATION_CHARACTER", hero.CharacterObject);
            StringHelpers.SetCharacterProperties("MET_WANDERER", hero.CharacterObject);
            MBTextManager.SetTextVariable("IMPERIALCAPITAL",
                Settlement.FindFirst(settlement => settlement.StringId == "town_V6")?.Name ??
                new TextObject("{=H6XlooCj}London"));
            MBTextManager.SetTextVariable("WANDERER_BACKSTORY_A", first);
            MBTextManager.SetTextVariable("WANDERER_BACKSTORY_B", second);
            MBTextManager.SetTextVariable("WANDERER_BACKSTORY_C", third);
            MBTextManager.SetTextVariable("WANDERER_BACKSTORY_D", fourth);
            MBTextManager.SetTextVariable("BACKSTORY_RESPONSE_1", firstResponse);
            MBTextManager.SetTextVariable("BACKSTORY_RESPONSE_2", secondResponse);
            return true;
        }

        private bool PrepareGenericIntroduction()
        {
            var hero = ConversationWanderer();
            if (hero == null) return false;

            StringHelpers.SetCharacterProperties("CONVERSATION_CHARACTER", hero.CharacterObject);
            if (hero.Template != null && _previouslyMetTemplates.TryGetValue(hero.Template, out var previous))
                StringHelpers.SetCharacterProperties("MET_WANDERER", previous);
            MBTextManager.SetTextVariable("WANDERER_GENERIC_BACKSTORY",
                (hero.Template == null ? null : FindText("generic_backstory", hero.Template)) ??
                new TextObject("{=9V6H3wUc}I'm looking for work. Pay me fairly and I'll do my share."));
            return true;
        }

        private bool IsRepeatedTemplate(CharacterObject template, CharacterObject character) =>
            _previouslyMetTemplates.TryGetValue(template, out var previous) && previous != character;

        private static TextObject? FindText(string id, CharacterObject? template) =>
            GameTexts.TryGetText(id, out var text, template?.StringId) ? text : null;
    }
}
