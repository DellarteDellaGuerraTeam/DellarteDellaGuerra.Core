using DellarteDellaGuerra.Domain.SiegeOutfit;
using SandBox.GauntletUI.Tutorial;
using SandBox.ViewModelCollection.Tutorial;
using TaleWorlds.Core;

namespace DellarteDellaGuerra.Integration.SiegeOutfit;

/// <summary>
/// The tutorial box that explains the siege outfit. It shows beside the outfit tabs while the inventory is open and
/// asks nothing of the player: closing the inventory, or the box, completes it. The game's tutorial system finds this
/// class by its attribute and creates it itself, which is why it takes no collaborators. Its texts are the
/// str_campaign_tutorial_title and str_campaign_tutorial_description game texts of the same id.
/// </summary>
[Tutorial(SiegeOutfitTutorial.Id)]
public sealed class SiegeOutfitTutorialItem : TutorialItemBase
{
    public SiegeOutfitTutorialItem()
    {
        Placement = TutorialItemVM.ItemPlacements.Right;
        HighlightedVisualElementID = "EquipmentSetFilters";

        // The box only shows its close button for tutorials that use the mouse.
        MouseRequired = true;
    }

    public override TutorialContexts GetTutorialsRelevantContext() => TutorialContexts.InventoryScreen;

    // The tutorial system only asks while the inventory is open.
    public override bool IsConditionsMetForActivation() => true;

    public override bool IsConditionsMetForCompletion() =>
        GauntletTutorialSystem.Current?.CurrentContext != TutorialContexts.InventoryScreen;
}
