using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Ledger;

/// <summary>The company the player soldiers in, and the favour he has earned with each patron.</summary>
public sealed class ServicePage : ILedgerPage
{
    private readonly CampaignLookup _campaignLookup;
    private readonly ServiceAffairs _serviceAffairs;
    private readonly PatronageAffairs _patronageAffairs;
    private readonly LadderAffairs _ladderAffairs;
    private readonly IFavourLedger _favourLedger;
    private readonly PatronageRules _patronageRules;
    private readonly StandingRules _standingRules;
    private readonly Names _names;

    public ServicePage(
        CampaignLookup campaignLookup,
        ServiceAffairs serviceAffairs,
        PatronageAffairs patronageAffairs,
        LadderAffairs ladderAffairs,
        IFavourLedger favourLedger,
        PatronageRules patronageRules,
        StandingRules standingRules,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _serviceAffairs = serviceAffairs;
        _patronageAffairs = patronageAffairs;
        _ladderAffairs = ladderAffairs;
        _favourLedger = favourLedger;
        _patronageRules = patronageRules;
        _standingRules = standingRules;
        _names = names;
    }

    public string Name => "Service";

    public IReadOnlyList<LedgerRow> Rows()
    {
        string heroId = _campaignLookup.PlayerHeroId!;
        var rows = new List<LedgerRow> { LedgerRow.Heading("Soldiering"), Company() };

        rows.Add(LedgerRow.Heading("Favour"));
        List<string> patronIds = _favourLedger.PatronsOf(heroId)
            .OrderByDescending(patronId => _favourLedger.FavourWith(heroId, patronId))
            .ToList();

        if (patronIds.Count == 0)
        {
            rows.Add(new LedgerRow("Nobody knows your name", "Favour is won by deeds done in a patron's sight."));
        }

        foreach (string patronId in patronIds)
        {
            int favour = _favourLedger.FavourWith(heroId, patronId);
            rows.Add(new LedgerRow(_names.Patron(patronId), Opens(patronId, favour), favour + " / 100"));
        }

        return rows;
    }

    private LedgerRow Company()
    {
        Enlistment? enlistment = _serviceAffairs.Current;

        if (enlistment is null)
        {
            return new LedgerRow(
                "You serve in no lord's company",
                "Speak to a lord to take his wages: " + _serviceAffairs.DailyWage + " denars a day at your degree.");
        }

        return new LedgerRow(
            "In the company of " + _names.Hero(enlistment.LordHeroId),
            enlistment.DaysServed + " days served of a term of " + _serviceAffairs.MinimumTermDays + ". " + Absence(enlistment),
            _serviceAffairs.DailyWage + " a day",
            "Take your leave",
            _serviceAffairs.Discharge);
    }

    /// <summary>Only days spent with the lord are paid and counted, so the page says when the player is away.</summary>
    private string Absence(Enlistment enlistment)
    {
        if (!_serviceAffairs.LordKeepsCompany)
        {
            return "He leads no company just now: your term waits, and you may take your leave without blame.";
        }

        int daysAway = (int)(_campaignLookup.Today - enlistment.LastAttendedDay);

        return daysAway >= 1
            ? "Away " + daysAway + " days, unpaid: after " + _serviceAffairs.DesertionAfterDays + " you are struck off as a deserter."
            : "Leave early and he will remember it.";
    }

    /// <summary>What the patron would do for the player next, given what he has already done.</summary>
    private string Opens(string patronId, int favour)
    {
        if (_names.IsSee(patronId))
        {
            return "A bishop's favour opens the offices in his gift.";
        }

        if (_patronageAffairs.LordClanId != patronId)
        {
            return Livery(patronId, favour);
        }

        return "Your lord. " + NextReward(favour, patronId);
    }

    /// <summary>
    /// Whether the patron would retain the player. Favour alone does not seal an indenture, so when
    /// something else bars it the page names that bar and not the favour still wanting.
    /// </summary>
    private string Livery(string patronId, int favour)
    {
        IndentureResult? bar = _patronageAffairs.BarToIndenture(patronId);
        bool hasTheFavour = favour >= _patronageRules.FavourForIndenture;

        if (bar is null)
        {
            return hasTheFavour
                ? "Would retain you by indenture. Favour also opens the offices in his gift."
                : (favour > 0 ? "Knows your face. " : "Has no cause to think well of you. ")
                  + (_patronageRules.FavourForIndenture - favour) + " more favour and he would retain you.";
        }

        // A commoner can hold no office, and a house at war with a patron none of his.
        bool officesOpen = hasTheFavour && bar != IndentureResult.NotGentle && bar != IndentureResult.Hostile;

        return (hasTheFavour ? "Thinks well of you, but" : favour > 0 ? "Knows your face, but" : "Has no cause to think well of you, and")
               + " would not retain you. " + _patronageAffairs.WhyNotRetained(patronId)
               + (officesOpen ? " Favour still opens the offices in his gift." : "");
    }

    private string NextReward(int favour, string lordClanId)
    {
        if (_patronageAffairs.WouldDubNow(lordClanId))
        {
            return "Would dub you now: you won a battle at his side against another lord's men.";
        }

        if (_ladderAffairs.Rank == Dignity.Esquire)
        {
            return favour >= _standingRules.FavourForDubbing
                ? "Would dub you after a battle won at his side against another lord's men."
                : "At " + _standingRules.FavourForDubbing
                        + " favour he would dub you after a battle won at his side against another lord's men.";
        }

        if (favour >= _patronageRules.FavourForManor)
        {
            return "Would hear a petition for a manor.";
        }

        if (favour >= _patronageRules.FavourForPromise)
        {
            return "Would promise a knight a barony in his feud. At " + _patronageRules.FavourForManor + " he would grant a manor.";
        }

        return "At " + _patronageRules.FavourForPromise + " favour he would promise a knight a barony in his feud.";
    }
}
