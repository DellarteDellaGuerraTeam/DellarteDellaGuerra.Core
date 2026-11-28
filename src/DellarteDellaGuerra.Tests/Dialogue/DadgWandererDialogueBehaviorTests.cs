using System.Reflection;
using DellarteDellaGuerra.Dialogue.Api.Campaign;
using TaleWorlds.CampaignSystem;

namespace DellarteDellaGuerra.Tests.Dialogue;

public class DadgWandererDialogueBehaviorTests
{
    [Fact]
    public void AnotherWandererWithTheSameTemplateGetsTheShortStoryAfterSaveAndLoad()
    {
        var template = new CharacterObject();
        var original = new CharacterObject();
        var replacement = new CharacterObject();
        var save = new TemplateStore(new Dictionary<CharacterObject, CharacterObject> { [template] = original });
        var behavior = new DadgWandererDialogueBehavior();
        behavior.SyncData(save);

        Assert.False(IsRepeated(behavior, template, original));
        Assert.True(IsRepeated(behavior, template, replacement));
        Assert.False(IsRepeated(behavior, new CharacterObject(), replacement));

        var written = new TemplateStore(null, saving: true);
        behavior.SyncData(written);
        var restored = new DadgWandererDialogueBehavior();
        restored.SyncData(new TemplateStore(written.Templates));

        Assert.False(IsRepeated(restored, template, original));
        Assert.True(IsRepeated(restored, template, replacement));
    }

    [Fact]
    public void ASaveWithoutDialogueStateStartsWithAnEmptyHistory()
    {
        var behavior = new DadgWandererDialogueBehavior();
        behavior.SyncData(new TemplateStore(null));

        Assert.False(IsRepeated(behavior, new CharacterObject(), new CharacterObject()));
    }

    private static bool IsRepeated(DadgWandererDialogueBehavior behavior, CharacterObject template, CharacterObject character) =>
        (bool)typeof(DadgWandererDialogueBehavior)
            .GetMethod("IsRepeatedTemplate", BindingFlags.NonPublic | BindingFlags.Instance)!
            .Invoke(behavior, new object[] { template, character })!;

    private sealed class TemplateStore(Dictionary<CharacterObject, CharacterObject>? templates, bool saving = false) : IDataStore
    {
        public Dictionary<CharacterObject, CharacterObject>? Templates { get; private set; } = templates;
        public bool IsSaving => saving;
        public bool IsLoading => !saving;

        public bool SyncData<T>(string key, ref T data)
        {
            Assert.Equal("DadgPreviouslyMetWandererTemplates", key);
            if (saving) Templates = (Dictionary<CharacterObject, CharacterObject>)(object)data!;
            else data = (T)(object)Templates!;
            return Templates != null;
        }
    }
}
