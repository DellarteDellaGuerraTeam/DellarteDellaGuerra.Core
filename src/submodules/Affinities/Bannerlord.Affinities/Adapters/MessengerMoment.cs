using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// Whether a messenger may be shown to the player now: only on the campaign map, on the open map or
/// in the menu of a settlement he is in, never in a battle, a siege, a conversation, an encounter's
/// menu, while he is a prisoner, or while another question is on the screen. An encounter that is
/// not his own stay in a settlement's menu (one with a party, or one just begun at a gate) bars it
/// too. A messenger raised at another moment would be lost under a battle or stacked over a
/// question already asked.
/// </summary>
public sealed class MessengerMoment
{
    public bool IsNow()
    {
        if (Campaign.Current is null || Game.Current?.GameStateManager?.ActiveState is not MapState mapState)
        {
            return false;
        }

        if (Mission.Current is not null || mapState.MapConversationActive || Campaign.Current.ConversationManager?.IsConversationInProgress == true)
        {
            return false;
        }

        if (InformationManager.IsAnyInquiryActive() || Hero.MainHero is null || Hero.MainHero.IsPrisoner)
        {
            return false;
        }

        MobileParty? party = MobileParty.MainParty;

        if (party is null || party.MapEvent is not null || party.SiegeEvent is not null)
        {
            return false;
        }

        if (PlayerEncounter.Current is not null && !(mapState.AtMenu && PlayerEncounter.InsideSettlement))
        {
            return false;
        }

        Settlement? settlement = Settlement.CurrentSettlement;

        return mapState.AtMenu ? settlement is not null && settlement.SiegeEvent is null : settlement is null;
    }
}
