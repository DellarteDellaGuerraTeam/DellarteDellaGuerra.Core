namespace DellarteDellaGuerra.Integration.Initialisation;

/// <summary>
/// Marks a view model mixin that must not be registered while the module loads. UIExtender patches
/// the view model's methods when a mixin is registered, which compiles them; a method that reads
/// <c>CampaignUIHelper</c> then runs that class's static initialiser, and at the main menu no
/// game's texts exist yet, so it fails once and stays failed for the whole process: character
/// creation and the campaign map then crash. Such mixins are registered by
/// <see cref="DadgUIExtenderRegistrar.RegisterGameTimeMixins"/> once a game has finished
/// initialising.
/// </summary>
public interface IGameTimeMixin
{
}
