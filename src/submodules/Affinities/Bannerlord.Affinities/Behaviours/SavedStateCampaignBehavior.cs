using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Ledger;
using Bannerlord.Affinities.Registry;
using TaleWorlds.CampaignSystem;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// Saves and restores every piece of the module's state, and musters the world when a campaign
/// starts. The state objects outlive a campaign, so a new game empties them and a loaded game
/// replaces what they hold. The shire the Offices page was turned to is forgotten with them: it
/// belongs to the campaign that was left. So is the drawing of the shires, which a save of earlier
/// the same day would otherwise be mustered with.
/// </summary>
public sealed class SavedStateCampaignBehavior : CampaignBehaviorBase
{
    private readonly IReadOnlyList<ISavedState> _savedStates;
    private readonly Muster _muster;
    private readonly ShireShown _shireShown;
    private readonly IShireDrawing _shireDrawing;
    private readonly Dictionary<string, List<string>> _loadedLinesByKey = new();

    public SavedStateCampaignBehavior(
        IEnumerable<ISavedState> savedStates, Muster muster, ShireShown shireShown, IShireDrawing shireDrawing)
    {
        _savedStates = savedStates.ToList();
        _muster = muster;
        _shireShown = shireShown;
        _shireDrawing = shireDrawing;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, OnNewGameCreated);
        CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, OnGameLoaded);
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
    }

    public override void SyncData(IDataStore dataStore)
    {
        foreach (ISavedState savedState in _savedStates)
        {
            List<string> lines = dataStore.IsSaving ? savedState.Write() : new List<string>();
            dataStore.SyncData(savedState.Key, ref lines);

            if (dataStore.IsLoading)
            {
                _loadedLinesByKey[savedState.Key] = lines ?? new List<string>();
            }
        }
    }

    private void OnNewGameCreated(CampaignGameStarter campaignGameStarter)
    {
        _loadedLinesByKey.Clear();
        Restore();
    }

    private void OnGameLoaded(CampaignGameStarter campaignGameStarter)
    {
        Restore();
        _loadedLinesByKey.Clear();
    }

    private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
    {
        _muster.Run();
    }

    private void Restore()
    {
        foreach (ISavedState savedState in _savedStates)
        {
            savedState.Read(_loadedLinesByKey.TryGetValue(savedState.Key, out List<string>? lines)
                ? lines
                : new List<string>());
        }

        _shireShown.GoBack();
        _shireDrawing.Forget();
    }
}
