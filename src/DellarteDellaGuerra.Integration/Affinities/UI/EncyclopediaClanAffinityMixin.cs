using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using DellarteDellaGuerra.Integration.Initialisation;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;

namespace DellarteDellaGuerra.Integration.Affinities.UI;

/// <summary>
/// Adds a house's affinity to its encyclopedia page, under the game's own clan lines (tier,
/// strength, wealth): its degree, its lord, the houses it retains, its offices and how its
/// lordship is spoken of. The page clears those lines on every refresh, so they are added again
/// after each.
/// </summary>
[ViewModelMixin(nameof(EncyclopediaClanPageVM.Refresh))]
public sealed class EncyclopediaClanAffinityMixin : BaseViewModelMixin<EncyclopediaClanPageVM>, IGameTimeMixin
{
    private readonly EncyclopediaAffinityRows _encyclopediaAffinityRows = new();

    public EncyclopediaClanAffinityMixin(EncyclopediaClanPageVM vm) : base(vm)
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
        if (ViewModel?.Obj is not Clan clan)
        {
            return;
        }

        _encyclopediaAffinityRows.Show(
            ViewModel.ClanInfo, "the house's encyclopedia page", seenLines => seenLines.OfHouse(clan.StringId));
    }
}
