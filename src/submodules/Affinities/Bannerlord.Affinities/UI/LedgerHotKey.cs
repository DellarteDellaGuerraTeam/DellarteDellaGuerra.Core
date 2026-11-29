using Bannerlord.Affinities.Behaviours;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.InputSystem;
using TaleWorlds.ScreenSystem;

namespace Bannerlord.Affinities.UI;

/// <summary>
/// The O key opens the ledger from the bare campaign map: not over a settlement menu, a
/// conversation or the encyclopedia, where the key may be typed for something else. It is polled
/// every frame of the application, not on the campaign's own tick, because that one stops while
/// the game is paused.
/// </summary>
public sealed class LedgerHotKey
{
    private const InputKey LedgerKey = InputKey.O;

    private readonly Muster _muster;
    private readonly LedgerOpener _ledgerOpener;

    public LedgerHotKey(Muster muster, LedgerOpener ledgerOpener)
    {
        _muster = muster;
        _ledgerOpener = ledgerOpener;
    }

    public void Poll()
    {
        if (Campaign.Current is not null
            && _muster.IsReady
            && Input.IsKeyReleased(LedgerKey)
            && IsOnTheBareMap())
        {
            _ledgerOpener.Open();
        }
    }

    private bool IsOnTheBareMap() =>
        ScreenManager.TopScreen is MapScreen { IsInMenu: false, IsEscapeMenuOpened: false } mapScreen
        && mapScreen.EncyclopediaScreenManager?.IsEncyclopediaOpen != true
        && !Campaign.Current.ConversationManager.IsConversationInProgress;
}
