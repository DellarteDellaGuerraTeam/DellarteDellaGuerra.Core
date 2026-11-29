using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Ledger;
using TaleWorlds.CampaignSystem;
using TaleWorlds.ScreenSystem;

namespace Bannerlord.Affinities.UI;

/// <summary>Opens the player's ledger, and writes the line under its title: who he is and whose man.</summary>
public sealed class LedgerOpener
{
    private readonly IReadOnlyList<ILedgerPage> _ledgerPages;
    private readonly CampaignLookup _campaignLookup;
    private readonly LadderAffairs _ladderAffairs;
    private readonly PatronageAffairs _patronageAffairs;
    private readonly Names _names;

    public LedgerOpener(
        IEnumerable<ILedgerPage> ledgerPages,
        CampaignLookup campaignLookup,
        LadderAffairs ladderAffairs,
        PatronageAffairs patronageAffairs,
        Names names)
    {
        _ledgerPages = ledgerPages.ToList();
        _campaignLookup = campaignLookup;
        _ladderAffairs = ladderAffairs;
        _patronageAffairs = patronageAffairs;
        _names = names;
    }

    public IReadOnlyList<ILedgerPage> Pages => _ledgerPages;

    /// <summary>
    /// Recognises a title or renown won since the last daily round, so that the ledger never shows
    /// a peer as a commoner.
    /// </summary>
    public void BringUpToDate()
    {
        _ladderAffairs.RecogniseStanding();
    }

    public bool IsOpen => ScreenManager.TopScreen is LedgerScreen;

    /// <summary>Opens the ledger on the named page, or on its first page when the name is null or unknown.</summary>
    public void Open(string? pageName = null)
    {
        if (_campaignLookup.PlayerHeroId is null || IsOpen)
        {
            return;
        }

        BringUpToDate();

        int firstPage = Math.Max(0, _ledgerPages.ToList().FindIndex(
            page => page.Name.Equals(pageName, StringComparison.OrdinalIgnoreCase)));
        ScreenManager.PushScreen(new LedgerScreen(_ledgerPages, Headline, firstPage));
    }

    public string Headline()
    {
        string who = Hero.MainHero.Name + ", " + _names.Degree(_ladderAffairs.Rank).ToLowerInvariant();
        string? lordClanId = _patronageAffairs.LordClanId;

        return lordClanId is null
            ? who + ", no lord's man"
            : who + ", of the affinity of " + _names.Patron(lordClanId);
    }
}
