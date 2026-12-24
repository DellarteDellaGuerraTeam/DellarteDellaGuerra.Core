using DellarteDellaGuerra.Domain.SiegeOutfit;

namespace DellarteDellaGuerra.Domain.Tests.SiegeOutfit;

public class SiegeOutfitTutorialTests
{
    private readonly SiegeOutfitTutorial _siegeOutfitTutorial = new();

    [Fact]
    public void ANewCampaignOwesTheTutorial()
    {
        Assert.True(_siegeOutfitTutorial.IsOwed(tutorialHintsEnabled: true));
    }

    [Fact]
    public void NothingIsOwedWhileTutorialHintsAreOff()
    {
        Assert.False(_siegeOutfitTutorial.IsOwed(tutorialHintsEnabled: false));
    }

    [Fact]
    public void TheTutorialIsOwedOnlyUntilItIsCompleted()
    {
        _siegeOutfitTutorial.Complete(SiegeOutfitTutorial.Id);

        Assert.True(_siegeOutfitTutorial.IsSeen);
        Assert.False(_siegeOutfitTutorial.IsOwed(tutorialHintsEnabled: true));
    }

    [Fact]
    public void CompletingAnotherTutorialLeavesItOwed()
    {
        _siegeOutfitTutorial.Complete("EquipmentSets");

        Assert.False(_siegeOutfitTutorial.IsSeen);
        Assert.True(_siegeOutfitTutorial.IsOwed(tutorialHintsEnabled: true));
    }

    [Fact]
    public void ASaveThatRecordedTheTutorialOwesNothing()
    {
        _siegeOutfitTutorial.Restore(isSeen: true);

        Assert.False(_siegeOutfitTutorial.IsOwed(tutorialHintsEnabled: true));
    }
}
