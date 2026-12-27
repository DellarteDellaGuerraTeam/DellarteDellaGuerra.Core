using DellarteDellaGuerra.Domain.Navigation;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Infrastructure.Navigation;

/**
 * <summary>
 * Answers that there is no way by land between two parties on different land masses (see
 * <see cref="LandMasses"/>). Everything else is the wrapped model's answer.
 * </summary>
 * <remarks>
 * The game's models take the straight line for the way by land between two parties that both
 * stand on land. A party called to an army leader on an island then sets out by land, finds no
 * way, walks to the shore and stays there. With this answer it goes by sea, or does not go when it
 * has no ships.
 * </remarks>
 */
public sealed class LandMassMapDistanceModel : MapDistanceModel
{
    private readonly MapDistanceModel _mapDistanceModel;
    private readonly LandMasses _landMasses;

    public LandMassMapDistanceModel(MapDistanceModel mapDistanceModel, LandMasses landMasses)
    {
        _mapDistanceModel = mapDistanceModel;
        _landMasses = landMasses;
    }

    public override int RegionSwitchCostFromLandToSea => _mapDistanceModel.RegionSwitchCostFromLandToSea;

    public override int RegionSwitchCostFromSeaToLand => _mapDistanceModel.RegionSwitchCostFromSeaToLand;

    public override float MaximumSpawnDistanceForCompanionsAfterDisband => _mapDistanceModel.MaximumSpawnDistanceForCompanionsAfterDisband;

    public override float GetDistance(MobileParty fromMobileParty, MobileParty toMobileParty,
        MobileParty.NavigationType customCapability, out float landRatio)
    {
        float distance = _mapDistanceModel.GetDistance(fromMobileParty, toMobileParty, customCapability, out landRatio);

        return AreApartByLand(fromMobileParty, toMobileParty, customCapability) ? float.MaxValue : distance;
    }

    public override bool GetDistance(MobileParty fromMobileParty, MobileParty toMobileParty,
        MobileParty.NavigationType customCapability, float maxDistance, out float distance, out float landRatio)
    {
        bool isWithin = _mapDistanceModel.GetDistance(fromMobileParty, toMobileParty, customCapability, maxDistance, out distance, out landRatio);

        if (!AreApartByLand(fromMobileParty, toMobileParty, customCapability))
        {
            return isWithin;
        }

        distance = float.MaxValue;
        return false;
    }

    public override float GetMaximumDistanceBetweenTwoConnectedSettlements(MobileParty.NavigationType navigationType)
    {
        return _mapDistanceModel.GetMaximumDistanceBetweenTwoConnectedSettlements(navigationType);
    }

    public override float GetLandRatioOfPathBetweenSettlements(Settlement fromSettlement, Settlement toSettlement, bool isFromPort, bool isTargetingPort)
    {
        return _mapDistanceModel.GetLandRatioOfPathBetweenSettlements(fromSettlement, toSettlement, isFromPort, isTargetingPort);
    }

    public override float GetDistance(MobileParty fromMobileParty, Settlement toSettlement, bool isTargetingPort,
        MobileParty.NavigationType customCapability, out float estimatedLandRatio)
    {
        return _mapDistanceModel.GetDistance(fromMobileParty, toSettlement, isTargetingPort, customCapability, out estimatedLandRatio);
    }

    public override float GetDistance(Settlement fromSettlement, Settlement toSettlement, bool isFromPort, bool isTargetingPort,
        MobileParty.NavigationType navigationCapability)
    {
        return _mapDistanceModel.GetDistance(fromSettlement, toSettlement, isFromPort, isTargetingPort, navigationCapability);
    }

    public override float GetDistance(Settlement fromSettlement, Settlement toSettlement, bool isFromPort, bool isTargetingPort,
        MobileParty.NavigationType navigationCapability, out float landRatio)
    {
        return _mapDistanceModel.GetDistance(fromSettlement, toSettlement, isFromPort, isTargetingPort, navigationCapability, out landRatio);
    }

    public override float GetDistance(MobileParty fromMobileParty, in CampaignVec2 toPoint,
        MobileParty.NavigationType navigationType, out float landRatio)
    {
        return _mapDistanceModel.GetDistance(fromMobileParty, in toPoint, navigationType, out landRatio);
    }

    public override float GetDistance(in CampaignVec2 fromPoint, in CampaignVec2 toPoint,
        MobileParty.NavigationType navigationType, out float landRatio)
    {
        return _mapDistanceModel.GetDistance(in fromPoint, in toPoint, navigationType, out landRatio);
    }

    public override float GetDistance(Settlement fromSettlement, in CampaignVec2 toPoint, bool isFromPort,
        MobileParty.NavigationType navigationType)
    {
        return _mapDistanceModel.GetDistance(fromSettlement, in toPoint, isFromPort, navigationType);
    }

    public override float GetPortToGateDistanceForSettlement(Settlement settlement)
    {
        return _mapDistanceModel.GetPortToGateDistanceForSettlement(settlement);
    }

    public override bool PathExistBetweenPoints(in CampaignVec2 fromPoint, in CampaignVec2 toPoint, MobileParty.NavigationType navigationType)
    {
        return _mapDistanceModel.PathExistBetweenPoints(in fromPoint, in toPoint, navigationType);
    }

    public override void RegisterDistanceCache(MobileParty.NavigationType navigationCapability, INavigationCache cacheToRegister)
    {
        _mapDistanceModel.RegisterDistanceCache(navigationCapability, cacheToRegister);
    }

    public override (Settlement, bool) GetClosestEntranceToFace(PathFaceRecord face, MobileParty.NavigationType navigationCapabilities)
    {
        return _mapDistanceModel.GetClosestEntranceToFace(face, navigationCapabilities);
    }

    public override MBReadOnlyList<Settlement> GetNeighborsOfFortification(Town town, MobileParty.NavigationType navigationCapabilities)
    {
        return _mapDistanceModel.GetNeighborsOfFortification(town, navigationCapabilities);
    }

    public override float GetTransitionCostAdjustment(Settlement settlement1, bool isFromPort, Settlement settlement2,
        bool isTargetingPort, bool fromIsCurrentlyAtSea, bool toIsCurrentlyAtSea)
    {
        return _mapDistanceModel.GetTransitionCostAdjustment(settlement1, isFromPort, settlement2, isTargetingPort,
            fromIsCurrentlyAtSea, toIsCurrentlyAtSea);
    }

    private bool AreApartByLand(MobileParty fromMobileParty, MobileParty toMobileParty, MobileParty.NavigationType navigationType)
    {
        return navigationType == MobileParty.NavigationType.Default
            && _landMasses.AreApart(fromMobileParty.CurrentNavigationFace.FaceIndex, toMobileParty.CurrentNavigationFace.FaceIndex);
    }
}
