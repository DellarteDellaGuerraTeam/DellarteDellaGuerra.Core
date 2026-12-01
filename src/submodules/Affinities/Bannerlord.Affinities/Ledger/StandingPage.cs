using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Standing.Port;

namespace Bannerlord.Affinities.Ledger;

/// <summary>Where the player stands on the ladder, what the next rung asks of him, and his late deeds.</summary>
public sealed class StandingPage : ILedgerPage
{
    private const int DeedsShown = 6;

    private readonly CampaignLookup _campaignLookup;
    private readonly LadderAffairs _ladderAffairs;
    private readonly IRenown _renown;
    private readonly IEstateIncome _estateIncome;
    private readonly IDeedLog _deedLog;
    private readonly DeedTariff _deedTariff;
    private readonly Retinue _retinue;
    private readonly StandingRules _standingRules;
    private readonly Names _names;

    public StandingPage(
        CampaignLookup campaignLookup,
        LadderAffairs ladderAffairs,
        IRenown renown,
        IEstateIncome estateIncome,
        IDeedLog deedLog,
        DeedTariff deedTariff,
        Retinue retinue,
        StandingRules standingRules,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _ladderAffairs = ladderAffairs;
        _renown = renown;
        _estateIncome = estateIncome;
        _deedLog = deedLog;
        _deedTariff = deedTariff;
        _retinue = retinue;
        _standingRules = standingRules;
        _names = names;
    }

    public string Name => "Standing";

    public IReadOnlyList<LedgerRow> Rows()
    {
        string heroId = _campaignLookup.PlayerHeroId!;
        string clanId = _campaignLookup.PlayerClanId!;
        Dignity rank = _ladderAffairs.Rank;
        var rows = new List<LedgerRow>
        {
            LedgerRow.Heading("Your degree"),
            new LedgerRow("Degree", NextStep(rank), _names.Degree(rank)),
            Renown(heroId, rank),
            Income(clanId, rank),
            new LedgerRow(
                "Retinue",
                "Added to your party's limit: " + _retinue.MenForDegreeOf(clanId) + " by your degree, "
                + _retinue.MenFromManors(clanId)
                + " for your manors, " + _retinue.MenFromRetainers(clanId) + " from retained houses.",
                "+" + _retinue.MenOf(clanId) + " men")
        };

        rows.Add(LedgerRow.Heading("Recent deeds"));
        rows.AddRange(Deeds(heroId));

        return rows;
    }

    private string NextStep(Dignity rank) =>
        rank == Dignity.Commoner
            ? RoadsToArms()
            : rank == Dignity.Gentleman
                ? "Next: esquire. Win a lord's favour and seal an indenture with him."
                : rank == Dignity.Esquire
                    ? "Next: knight. Win a battle at a lord's side against another lord's men and have him dub you, "
                      + "or grow rich in manors. Beating bandits makes no knight."
                    : rank == Dignity.Knight
                        ? "Next: baron. Hold a barony, by a lord's promise kept or by grant."
                        : "You sit among the peers of the realm.";

    /// <summary>The three roads to the first rung: renown, the purse, and service under arms that lightens the purse's road.</summary>
    private string RoadsToArms()
    {
        int days = _ladderAffairs.DaysUnderArms;

        return "Next: bear arms. Earn " + _standingRules.RenownForArms + " renown, or pay the heralds "
               + _ladderAffairs.ArmsPriceToday + " denars. Each day served as a lord's soldier takes "
               + _standingRules.ArmsDiscountPerDayServed + " off their price, down to "
               + _standingRules.ArmsGrantFloor + "."
               + (days > 0
                   ? " You have served " + days + (days == 1 ? " day" : " days") + ", worth "
                     + _ladderAffairs.ArmsPriceSaved + " denars."
                   : "");
    }

    private LedgerRow Renown(string heroId, Dignity rank)
    {
        string renown = ((int)_renown.RenownOf(heroId)).ToString();

        return rank == Dignity.Commoner
            ? new LedgerRow(
                "Renown",
                "The heralds grant arms unasked at " + _standingRules.RenownForArms + " renown.",
                renown,
                "Buy arms (" + _ladderAffairs.ArmsPriceToday + ")",
                _ladderAffairs.BuyArms)
            : new LedgerRow("Renown", "Your name as it stands in the realm.", renown);
    }

    private LedgerRow Income(string clanId, Dignity rank)
    {
        string income = _estateIncome.AnnualIncomeOf(clanId) + " a year";

        return _ladderAffairs.IsDistraintDue
            ? new LedgerRow(
                "Manor rents",
                "The king's officers press knighthood on you. Fees: " + _standingRules.KnightingFee + " denars.",
                income,
                "Take knighthood",
                _ladderAffairs.TakeKnighthood)
            : new LedgerRow(
                "Manor rents",
                rank >= Dignity.Knight
                    ? "What your manors are worth to you in a year."
                    : "An esquire worth " + _standingRules.DistraintAnnualIncome + " a year is distrained to knighthood.",
                income);
    }

    private IEnumerable<LedgerRow> Deeds(string heroId)
    {
        List<Deed> deeds = _deedLog.DeedsOf(heroId).Reverse().Take(DeedsShown).ToList();

        if (deeds.Count == 0)
        {
            return new[] { new LedgerRow("Nothing yet", "Fight beside a lord, win in the lists, or keep the peace of a shire.") };
        }

        return deeds.Select(deed => new LedgerRow(
            Describe(deed.Kind),
            "Seen by " + _names.Patron(deed.PatronId) + ", " + _names.Date(deed.Day) + ".",
            Signed(_deedTariff.FavourFor(deed.Kind))));
    }

    private string Describe(DeedKind kind) =>
        kind == DeedKind.BattleWon ? "A battle won" :
        kind == DeedKind.SkirmishWon ? "A skirmish won, no lord's men beaten" :
        kind == DeedKind.BattleLost ? "A battle lost, but fought" :
        kind == DeedKind.TournamentWon ? "A tournament won" :
        kind == DeedKind.WeekOfService ? "A week of service" :
        kind == DeedKind.OfficeServed ? "An office served out" :
        kind == DeedKind.Desertion ? "Desertion" :
        kind == DeedKind.EarlyDischarge ? "Service cut short" :
        kind == DeedKind.PeaceKept ? "The peace kept" :
        "An offering";

    private string Signed(int favour) => favour > 0 ? "+" + favour : favour.ToString();
}
