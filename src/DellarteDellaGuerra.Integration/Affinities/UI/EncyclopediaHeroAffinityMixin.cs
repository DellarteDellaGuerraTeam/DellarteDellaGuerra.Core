using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using DellarteDellaGuerra.Integration.Initialisation;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;

namespace DellarteDellaGuerra.Integration.Affinities.UI;

/// <summary>
/// Adds a hero's house's affinity to the hero's encyclopedia page, under the game's own lines
/// (culture, age, occupation, relation): the head of the house carries its degree, anyone else
/// of it reads as of that house. The page clears those lines on every refresh, so they are added
/// again after each.
/// </summary>
[ViewModelMixin(nameof(EncyclopediaHeroPageVM.Refresh))]
public sealed class EncyclopediaHeroAffinityMixin : BaseViewModelMixin<EncyclopediaHeroPageVM>, IGameTimeMixin
{
    private readonly EncyclopediaAffinityRows _encyclopediaAffinityRows = new();

    public EncyclopediaHeroAffinityMixin(EncyclopediaHeroPageVM vm) : base(vm)
    {
        // The page refreshed itself in its constructor, before this mixin existed.
        AddLines();
    }

    public override void OnRefresh()
    {
        AddLines();
    }

    private void AddLines()
    {
        if (ViewModel is null || ViewModel.IsInformationHidden || ViewModel.Obj is not Hero hero)
        {
            return;
        }

        _encyclopediaAffinityRows.Show(
            ViewModel.Stats, "the hero's encyclopedia page", seenLines => seenLines.OfPerson(hero.StringId));
    }
}
