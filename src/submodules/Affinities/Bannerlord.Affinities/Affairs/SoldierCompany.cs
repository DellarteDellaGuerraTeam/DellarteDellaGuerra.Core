using System.Collections.Generic;
using Bannerlord.Affinities.Registry;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Puts the player's party in a lord's company on the map. A soldier with no realm of his own is
/// taken into the lord's realm as a mercenary, so that he may fight the lord's enemies, and is let
/// go from it when he leaves. The party is set to follow the lord.
/// </summary>
public sealed class SoldierCompany : ISavedState
{
    private bool _joinedRealmToServe;

    public string Key => "AffinitiesSoldierCompany";

    public bool CanFightBeside(Hero lord) =>
        Clan.PlayerClan.Kingdom is null || Clan.PlayerClan.Kingdom == lord.Clan?.Kingdom;

    public void Join(Hero lord)
    {
        if (Clan.PlayerClan.Kingdom is null && lord.Clan?.Kingdom is not null)
        {
            // The lord pays the wage himself, so the realm's own mercenary award is nil.
            ChangeKingdomAction.ApplyByJoinFactionAsMercenary(Clan.PlayerClan, lord.Clan.Kingdom, default, 0, false);
            _joinedRealmToServe = true;
        }

        Follow(lord);
    }

    public void Follow(Hero lord)
    {
        if (lord.PartyBelongedTo is not null && MobileParty.MainParty.CurrentSettlement is null)
        {
            MobileParty.MainParty.SetMoveEscortParty(lord.PartyBelongedTo, MobileParty.NavigationType.Default, false);
        }
    }

    public void Leave()
    {
        if (_joinedRealmToServe && Clan.PlayerClan.IsUnderMercenaryService)
        {
            ChangeKingdomAction.ApplyByLeaveKingdomAsMercenary(Clan.PlayerClan, false);
        }

        _joinedRealmToServe = false;
    }

    public List<string> Write() => new() { _joinedRealmToServe ? "1" : "0" };

    public void Read(List<string> lines)
    {
        _joinedRealmToServe = lines.Count > 0 && lines[0] == "1";
    }
}
