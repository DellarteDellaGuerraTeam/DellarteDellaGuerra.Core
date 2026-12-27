using DellarteDellaGuerra.Domain.Navigation.Port;
using TaleWorlds.CampaignSystem;
using GameCampaign = TaleWorlds.CampaignSystem.Campaign;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Infrastructure.Navigation
{
    /// <summary>
    /// Reads the land routes from the distance cache the campaign registered with its map distance
    /// model, with or without War Sails.
    /// </summary>
    /// <remarks>
    /// The cache has no distance between two entrances on different land masses. Like War Sails' own
    /// <c>PathExistBetweenPoints</c>, a distance of ten map diagonals or more means there is no way.
    /// </remarks>
    public sealed class BannerlordLandRoutes : ILandRoutes
    {
        private const float NoWayInMapDiagonals = 10f;

        public string? FindClosestEntrance(int face)
        {
            if (face < 0 || GameCampaign.Current is null)
            {
                return null;
            }

            (Settlement? settlement, bool isPort) = GameCampaign.Current.Models.MapDistanceModel
                .GetClosestEntranceToFace(new PathFaceRecord(face, -1, -1), MobileParty.NavigationType.Default);

            return isPort ? null : settlement?.StringId;
        }

        public bool HasWayByLand(string fromSettlementId, string toSettlementId)
        {
            Settlement? fromSettlement = Settlement.Find(fromSettlementId);
            Settlement? toSettlement = Settlement.Find(toSettlementId);

            if (fromSettlement is null || toSettlement is null)
            {
                return true;
            }

            float distance = GameCampaign.Current.Models.MapDistanceModel.GetDistance(fromSettlement, toSettlement,
                false, false, MobileParty.NavigationType.Default);

            return distance < GameCampaign.MapDiagonal * NoWayInMapDiagonals;
        }
    }
}
