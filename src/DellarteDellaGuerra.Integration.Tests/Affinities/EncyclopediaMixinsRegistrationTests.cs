using DellarteDellaGuerra.Integration.Initialisation;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

/// <summary>
/// The encyclopedia's clan and hero pages read CampaignUIHelper. A mixin on them that is registered
/// while the module loads makes that class's static initialiser run before any game's texts exist,
/// and the game then crashes at character creation and when a save opens the map (live run 56).
/// Such mixins are marked and held back; the two mixins themselves cannot be loaded here, for they
/// derive from the game's view models.
/// </summary>
public sealed class EncyclopediaMixinsRegistrationTests
{
    private readonly GameTimeMixinFilter _gameTimeMixinFilter = new();

    [Fact]
    public void HoldsBack_AMixinMarkedAsNeedingAGame()
    {
        Assert.True(_gameTimeMixinFilter.HoldsBack(typeof(MarkedMixin)));
    }

    [Fact]
    public void HoldsBack_NeitherAnUnmarkedTypeNorTheMarkItself()
    {
        Assert.False(_gameTimeMixinFilter.HoldsBack(typeof(UnmarkedMixin)));
        Assert.False(_gameTimeMixinFilter.HoldsBack(typeof(IGameTimeMixin)));
    }

    private sealed class MarkedMixin : IGameTimeMixin
    {
    }

    private sealed class UnmarkedMixin
    {
    }
}
