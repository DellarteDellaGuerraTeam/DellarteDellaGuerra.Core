using Bannerlord.Affinities.Affairs;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;

namespace Bannerlord.Affinities.Adapters;

/// <summary>Reads and changes the realm of the player's clan in the campaign.</summary>
public sealed class CampaignPlayerRealm : IPlayerRealm
{
    public string? CurrentRealmId() => Clan.PlayerClan.Kingdom?.StringId;

    public bool ServesForWages() => Clan.PlayerClan.IsUnderMercenaryService;

    public void HireAsMercenaryOf(string realmId)
    {
        Kingdom? realm = Campaign.Current?.CampaignObjectManager.Find<Kingdom>(realmId);

        if (realm is null)
        {
            return;
        }

        // The lord pays the wage himself, so the realm's own mercenary award is nil.
        ChangeKingdomAction.ApplyByJoinFactionAsMercenary(Clan.PlayerClan, realm, default, 0, false);
    }

    public void SwearTo(string realmId)
    {
        Kingdom? realm = Campaign.Current?.CampaignObjectManager.Find<Kingdom>(realmId);

        if (realm is null)
        {
            return;
        }

        // No scene notification: for a clan without a banner scene it is a blank screen the player must click away.
        ChangeKingdomAction.ApplyByJoinToKingdom(Clan.PlayerClan, realm, showNotification: false);
    }

    public void LeaveHire()
    {
        ChangeKingdomAction.ApplyByLeaveKingdomAsMercenary(Clan.PlayerClan, false);
    }
}
