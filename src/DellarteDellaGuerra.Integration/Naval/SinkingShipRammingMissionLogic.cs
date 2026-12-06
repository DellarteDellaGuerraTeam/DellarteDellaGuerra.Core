using System.Reflection;
using NavalDLC.Missions.AI.Behaviors;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipControl;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.Naval;

/// <summary>
/// War Sails drops a ship's AI controller when the ship starts sinking. If its formation was ramming,
/// cancelling that behaviour later asks the dropped controller to forget the rammed ship and crashes.
/// The ship to forget lived on the dropped controller, so clearing it here loses nothing.
/// </summary>
public sealed class SinkingShipRammingMissionLogic : MissionLogic
{
    // War Sails offers no public way to clear the rammed ship, so this private field is written directly.
    private static readonly FieldInfo? IgnoredShipField =
        typeof(BehaviorNavalRamming).GetField("_ignoredShip", BindingFlags.Instance | BindingFlags.NonPublic);

    private NavalShipsLogic? _navalShipsLogic;

    public override void OnBehaviorInitialize()
    {
        _navalShipsLogic = Mission.GetMissionBehavior<NavalShipsLogic>();
        if (_navalShipsLogic != null)
        {
            _navalShipsLogic.ShipControllerChanged += OnShipControllerChanged;
        }
    }

    public override void OnRemoveBehavior()
    {
        if (_navalShipsLogic != null)
        {
            _navalShipsLogic.ShipControllerChanged -= OnShipControllerChanged;
        }

        base.OnRemoveBehavior();
    }

    private static void OnShipControllerChanged(MissionShip ship)
    {
        if (ship.Controller is AIShipController)
        {
            return;
        }

        var ramming = ship.Formation?.AI?.GetBehavior<BehaviorNavalRamming>();
        if (ramming != null)
        {
            IgnoredShipField?.SetValue(ramming, null);
        }
    }
}
