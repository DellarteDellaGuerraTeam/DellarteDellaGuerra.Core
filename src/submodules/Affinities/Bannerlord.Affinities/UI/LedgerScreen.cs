using System;
using System.Collections.Generic;
using Bannerlord.Affinities.Ledger;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.ScreenSystem;

namespace Bannerlord.Affinities.UI;

/// <summary>
/// The ledger as a screen of its own, pushed over the map or a settlement menu and popped on Exit.
/// The campaign clock stands still while it is open, and goes on as it was when it closes.
/// </summary>
public sealed class LedgerScreen : ScreenBase
{
    private readonly IReadOnlyList<ILedgerPage> _ledgerPages;
    private readonly Func<string> _headline;
    private readonly int _firstPage;

    private GauntletLayer? _gauntletLayer;
    private LedgerVM? _ledgerVM;
    private CampaignTimeControlMode _timeControlModeBefore;
    private bool _wasTimeControlLocked;

    public LedgerScreen(IReadOnlyList<ILedgerPage> ledgerPages, Func<string> headline, int firstPage)
    {
        _ledgerPages = ledgerPages;
        _headline = headline;
        _firstPage = firstPage;
    }

    protected override void OnInitialize()
    {
        base.OnInitialize();
        StopTheClock();

        _ledgerVM = new LedgerVM(_ledgerPages, _headline, _firstPage, Close);
        _gauntletLayer = new GauntletLayer("AffinitiesLedger", 100);
        _gauntletLayer.LoadMovie("AffinitiesLedger", _ledgerVM);
        _gauntletLayer.InputRestrictions.SetInputRestrictions();
        _gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
        _gauntletLayer.IsFocusLayer = true;

        AddLayer(_gauntletLayer);
        ScreenManager.TrySetFocus(_gauntletLayer);
    }

    protected override void OnFrameTick(float dt)
    {
        base.OnFrameTick(dt);

        // Escape is read directly as well: the Exit hotkey alone missed a key press sent to the window.
        if (_gauntletLayer is not null
            && (_gauntletLayer.Input.IsHotKeyReleased("Exit") || _gauntletLayer.Input.IsKeyReleased(InputKey.Escape)))
        {
            Close();
        }
    }

    protected override void OnFinalize()
    {
        if (_gauntletLayer is not null)
        {
            RemoveLayer(_gauntletLayer);
        }

        _ledgerVM?.OnFinalize();
        _gauntletLayer = null;
        _ledgerVM = null;
        RestoreTheClock();

        base.OnFinalize();
    }

    private void Close()
    {
        ScreenManager.PopScreen();
    }

    private void StopTheClock()
    {
        Campaign campaign = Campaign.Current;
        _timeControlModeBefore = campaign.TimeControlMode;
        _wasTimeControlLocked = campaign.TimeControlModeLock;

        campaign.SetTimeControlModeLock(false);
        campaign.TimeControlMode = CampaignTimeControlMode.Stop;
        campaign.SetTimeControlModeLock(true);
    }

    private void RestoreTheClock()
    {
        Campaign? campaign = Campaign.Current;

        if (campaign is null)
        {
            return;
        }

        campaign.SetTimeControlModeLock(false);
        campaign.TimeControlMode = _timeControlModeBefore;
        campaign.SetTimeControlModeLock(_wasTimeControlLocked);
    }
}
