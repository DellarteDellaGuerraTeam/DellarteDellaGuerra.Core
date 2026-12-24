using SandBox.GauntletUI.Tutorial;

namespace DellarteDellaGuerra.Integration.Tutorials;

/// <summary>
/// Runs the game's tutorial boxes in DADG campaigns. Only the StoryMode module starts the game's tutorial system, and
/// its submodules do not run in a DADG campaign (seen on v1.5.7), so without this no tutorial box ever shows.
/// Both calls are safe to repeat: the game ignores a start while the system runs and a stop while it does not.
/// </summary>
public sealed class CampaignTutorialSystem
{
    public void Start()
    {
        GauntletTutorialSystem.OnInitialize();
    }

    public void Stop()
    {
        GauntletTutorialSystem.OnUnload();
    }
}
