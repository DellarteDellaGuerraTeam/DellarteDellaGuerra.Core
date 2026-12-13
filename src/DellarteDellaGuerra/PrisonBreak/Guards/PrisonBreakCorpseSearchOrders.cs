using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.PrisonBreak.Guards;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Guards
{
    /// <summary>
    /// Sends a prison break guard to search around a body it has seen (<see cref="PrisonBreakCorpseSearchBehavior"/>),
    /// at the spots <see cref="PrisonBreakCorpseSearch"/> picks. A guard already searching keeps its first body.
    /// </summary>
    public sealed class PrisonBreakCorpseSearchOrders
    {
        private readonly PrisonBreakCorpseSearch _prisonBreakCorpseSearch;

        public PrisonBreakCorpseSearchOrders(PrisonBreakCorpseSearch prisonBreakCorpseSearch)
        {
            _prisonBreakCorpseSearch = prisonBreakCorpseSearch;
        }

        public void SendToBody(Agent guard, Agent body)
        {
            AlarmedBehaviorGroup? alarmedBehaviorGroup =
                guard.GetComponent<CampaignAgentComponent>()?.AgentNavigator?.GetBehaviorGroup<AlarmedBehaviorGroup>();
            PrisonBreakCorpseSearchBehavior? prisonBreakCorpseSearchBehavior =
                alarmedBehaviorGroup?.AddBehavior<PrisonBreakCorpseSearchBehavior>();

            if (prisonBreakCorpseSearchBehavior == null || prisonBreakCorpseSearchBehavior.IsSearching)
            {
                return;
            }

            WorldPosition bodyPosition = body.GetWorldPosition();
            IReadOnlyList<WorldPosition> spots = _prisonBreakCorpseSearch
                .SpotsAround(new SearchSpot(body.Position.X, body.Position.Y), new SearchSpot(guard.Position.X, guard.Position.Y))
                .Select(spot => At(bodyPosition, spot))
                .ToList();
            prisonBreakCorpseSearchBehavior.Search(bodyPosition, spots);
        }

        private static WorldPosition At(WorldPosition bodyPosition, SearchSpot spot)
        {
            WorldPosition position = bodyPosition;
            position.SetVec2(new Vec2(spot.X, spot.Y));

            return position;
        }
    }
}
