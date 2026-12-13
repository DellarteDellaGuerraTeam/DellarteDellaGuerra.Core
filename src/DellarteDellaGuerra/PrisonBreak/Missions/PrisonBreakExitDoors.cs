using DellarteDellaGuerra.Domain.PrisonBreak.Missions;
using SandBox.Missions.MissionLogics;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Missions
{
    /// <summary>Opens or shuts the dungeon's way out, as <see cref="PrisonBreakExit"/> decides.</summary>
    public sealed class PrisonBreakExitDoors
    {
        private readonly PrisonBreakExit _prisonBreakExit;

        public PrisonBreakExitDoors(PrisonBreakExit prisonBreakExit)
        {
            _prisonBreakExit = prisonBreakExit;
        }

        public void Shut(Mission mission) => SetOpen(mission, false);

        public void Update(Mission mission, PrisonBreakSituation situation) =>
            SetOpen(mission, _prisonBreakExit.IsOpen(situation));

        private static void SetOpen(Mission mission, bool isOpen)
        {
            foreach (UsableMachine passage in mission.GetMissionBehavior<MissionAgentHandler>().TownPassageProps)
            {
                if (isOpen)
                {
                    passage.Activate();
                }
                else
                {
                    passage.Deactivate();
                }
            }
        }
    }
}
