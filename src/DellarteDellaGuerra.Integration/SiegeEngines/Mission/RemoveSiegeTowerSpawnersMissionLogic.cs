using System.Linq;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.SiegeEngines.Mission;

public class RemoveSiegeTowerSpawnersMissionLogic : MissionLogic
{
    // SiegeTowerSpawner entities in siege scenes always spawn a SiegeTower at scene load,
    // even though DadgSiegeEventModel returns an empty list for tower siege engines so they
    // are never deployed. These invisible towers cause two problems:
    //   1. BehaviorShootFromSiegeTower caches _siegeTower from ActiveMissionObjects in its
    //      constructor. If _siegeTower != null && !IsDestroyed, it forces a stop movement
    //      order every tick, freezing the attacker AI indefinitely.
    //   2. MissionGauntletSiegeEngineMarker.OnDeploymentFinished() scans ActiveMissionObjects
    //      to build its HUD marker list — producing a persistent green icon.
    // SetDisabledSynched() in AfterStart() fires before formation behaviors are constructed,
    // removes the tower from ActiveMissionObjects (so the behavior cache misses), sets
    // IsDisabled = true (so BehaviorAssaultWalls skips the tower), and hides the entity.
    //
    // Disabling the towers has a side effect on the deployment points that held only a tower.
    // Mission runs every behaviour's AfterStart before any mission object's AfterMissionStart, so
    // such a point finds no deployable weapon and types itself Breach, as vanilla does for a tower
    // whose wall was really breached. SiegeWeaponAutoDeployer then sees two "breaches" and lets an
    // AI attacker deploy only ranged weapons, so it never gets its ram. A Breach point whose wall
    // still stands is therefore disabled, which takes it out of ActiveMissionObjects before the
    // auto-deployer counts them. The scene keeps its towers and points for anyone reusing it.
    public override void AfterStart()
    {
        base.AfterStart();

        Mission.ActiveMissionObjects
            .OfType<SiegeTower>()
            .ToList()
            .ForEach(t => t.SetDisabledSynched());

        foreach (var deploymentPoint in Mission.ActiveMissionObjects.OfType<DeploymentPoint>())
        {
            deploymentPoint.OnDeploymentPointTypeDetermined += DisableBreachPointOfStandingWall;
        }
    }

    private static void DisableBreachPointOfStandingWall(DeploymentPoint deploymentPoint)
    {
        deploymentPoint.OnDeploymentPointTypeDetermined -= DisableBreachPointOfStandingWall;

        if (deploymentPoint.GetDeploymentPointType() != DeploymentPoint.DeploymentPointType.Breach)
        {
            return;
        }

        if (deploymentPoint.AssociatedWallSegment?.IsBreachedWall == true)
        {
            return;
        }

        deploymentPoint.SetDisabledSynched();
    }
}
