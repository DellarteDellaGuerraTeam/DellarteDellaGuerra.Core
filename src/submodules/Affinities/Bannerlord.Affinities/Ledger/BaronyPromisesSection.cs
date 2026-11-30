using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// The part of the Affinity page about the baronies the player promises at private war: a row for
/// each retainer he could give his word to, and the word he has given. A ledger row carries one
/// button and a retainer's row already has "Dismiss", so the offer is a row of its own.
/// </summary>
public sealed class BaronyPromisesSection
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Affinity _affinity;
    private readonly PromiseAffairs _promiseAffairs;
    private readonly Names _names;

    public BaronyPromisesSection(
        CampaignLookup campaignLookup, Affinity affinity, PromiseAffairs promiseAffairs, Names names)
    {
        _campaignLookup = campaignLookup;
        _affinity = affinity;
        _promiseAffairs = promiseAffairs;
        _names = names;
    }

    /// <summary>
    /// One row for each retainer the player could promise a barony today. When he has a house to
    /// promise but no barony, one row says why; otherwise nothing.
    /// </summary>
    public IReadOnlyList<LedgerRow> Offers()
    {
        string? barony = _promiseAffairs.BaronyOnOffer();

        if (barony is null)
        {
            string? whyNone = _promiseAffairs.WhyNoBarony();

            return whyNone is null
                ? new List<LedgerRow>()
                : new List<LedgerRow> { new("No barony to promise", whyNone) };
        }

        return _affinity.RetainersOf(_campaignLookup.PlayerClanId!)
            .Where(_promiseAffairs.CouldPromise)
            .Select(clanId => new LedgerRow(
                _names.Patron(clanId),
                "A knight's house of your livery. Promise them " + barony
                + " out of your enemy's lands, and they hold to you until your private war is settled.",
                "",
                "Promise " + barony,
                () => _promiseAffairs.Promise(clanId)))
            .ToList();
    }

    /// <summary>
    /// What a retainer's own row adds about the player's word: a house whose word he took back has
    /// no offer row, so its own row says why. Empty for every other house.
    /// </summary>
    public string RetainerNote(string clanId)
    {
        string? whyRefused = _promiseAffairs.WhyWordRefusedAgain(clanId);

        return whyRefused is null ? "" : " " + whyRefused;
    }

    /// <summary>The heading and one row for each promise the player has given and not yet settled; nothing when there is none.</summary>
    public IReadOnlyList<LedgerRow> Given()
    {
        IReadOnlyList<Promise> promises = _promiseAffairs.WordGiven();
        var rows = new List<LedgerRow>();

        if (promises.Count == 0)
        {
            return rows;
        }

        rows.Add(LedgerRow.Heading("Your word given"));
        rows.AddRange(promises.Select(promise => new LedgerRow(
            "Your word",
            _names.Patron(promise.ClanId) + " is promised " + _promiseAffairs.Barony(promise.TitleId)
            + " when your private war is won.",
            "Promised",
            "Take it back",
            () => _promiseAffairs.TakeBackWord(promise.ClanId))));

        return rows;
    }
}
