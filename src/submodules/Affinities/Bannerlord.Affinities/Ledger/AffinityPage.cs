using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// Whose livery the player wears, who wears his, the houses that would take his fee, and the great
/// affinities of the realm.
/// </summary>
public sealed class AffinityPage : ILedgerPage
{
    private const int GreatAffinitiesShown = 10;

    private readonly CampaignLookup _campaignLookup;
    private readonly IIndentureRepository _indentureRepository;
    private readonly IOverlords _overlords;
    private readonly Affinity _affinity;
    private readonly GoodLordship _goodLordship;
    private readonly DignityRoll _dignityRoll;
    private readonly PatronageAffairs _patronageAffairs;
    private readonly PromiseRequestAffairs _promiseRequestAffairs;
    private readonly LordshipAffairs _lordshipAffairs;
    private readonly GoodLordshipAffairs _goodLordshipAffairs;
    private readonly ServiceAffairs _serviceAffairs;
    private readonly BaronyPromisesSection _baronyPromisesSection;
    private readonly DubbingSection _dubbingSection;
    private readonly FeeDueNote _feeDueNote;
    private readonly Names _names;

    public AffinityPage(
        CampaignLookup campaignLookup,
        IIndentureRepository indentureRepository,
        IOverlords overlords,
        Affinity affinity,
        GoodLordship goodLordship,
        DignityRoll dignityRoll,
        PatronageAffairs patronageAffairs,
        PromiseRequestAffairs promiseRequestAffairs,
        LordshipAffairs lordshipAffairs,
        GoodLordshipAffairs goodLordshipAffairs,
        ServiceAffairs serviceAffairs,
        BaronyPromisesSection baronyPromisesSection,
        DubbingSection dubbingSection,
        FeeDueNote feeDueNote,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _indentureRepository = indentureRepository;
        _overlords = overlords;
        _affinity = affinity;
        _goodLordship = goodLordship;
        _dignityRoll = dignityRoll;
        _patronageAffairs = patronageAffairs;
        _promiseRequestAffairs = promiseRequestAffairs;
        _lordshipAffairs = lordshipAffairs;
        _goodLordshipAffairs = goodLordshipAffairs;
        _serviceAffairs = serviceAffairs;
        _baronyPromisesSection = baronyPromisesSection;
        _dubbingSection = dubbingSection;
        _feeDueNote = feeDueNote;
        _names = names;
    }

    public string Name => "Affinity";

    public IReadOnlyList<LedgerRow> Rows()
    {
        string clanId = _campaignLookup.PlayerClanId!;
        var rows = new List<LedgerRow> { LedgerRow.Heading("Your lord"), Lord(clanId) };
        rows.AddRange(_promiseRequestAffairs.OpenPromises().Select(promise => new LedgerRow("A lord's word", promise, "Promised")));

        rows.Add(LedgerRow.Heading("Your affinity"));
        string? nameForGoodLordship = _goodLordshipAffairs.NameForGoodLordshipOf(clanId);

        if (nameForGoodLordship is not null)
        {
            rows.Add(new LedgerRow(
                "Your name for good lordship", nameForGoodLordship, _goodLordship.ScoreOf(clanId) + " of 100"));
        }

        IReadOnlyList<Indenture> retainers = _indentureRepository.GetByLord(clanId);

        if (retainers.Count == 0)
        {
            rows.Add(new LedgerRow("No house wears your livery", "You choose your own men among the houses that would take your fee."));
        }

        rows.AddRange(retainers.Select(Retainer));
        rows.AddRange(_dubbingSection.Offers());
        rows.AddRange(_baronyPromisesSection.Offers());
        rows.AddRange(_baronyPromisesSection.Given());

        rows.Add(LedgerRow.Heading("Houses that would take your fee"));
        rows.AddRange(Suitors());

        rows.Add(LedgerRow.Heading("The great affinities"));
        rows.AddRange(GreatAffinities(clanId));

        return rows;
    }

    private LedgerRow Retainer(Indenture indenture)
    {
        string house = _names.Patron(indenture.RetainerClanId);
        string since = "Retained since " + _names.Date(indenture.SealedDay) + "." + _feeDueNote.For(indenture);
        string fee = indenture.AnnualFee + " a year";

        // A house his word holds cannot be cast off, so its row has no button.
        if (_lordshipAffairs.IsHeldByYourWord(indenture.RetainerClanId))
        {
            return new LedgerRow(house, since + " Your word of a barony stands: take it back before you cast them off.", fee);
        }

        string note = _baronyPromisesSection.RetainerNote(indenture.RetainerClanId)
                      + _dubbingSection.RetainerNote(indenture.RetainerClanId);

        return new LedgerRow(house, since + note, fee, "Dismiss", () => _lordshipAffairs.Dismiss(indenture.RetainerClanId));
    }

    private IEnumerable<LedgerRow> Suitors()
    {
        IReadOnlyList<string> suitorClanIds = _lordshipAffairs.SuitorClanIds();

        if (suitorClanIds.Count == 0)
        {
            return new[] { new LedgerRow("No house would take your fee", _goodLordshipAffairs.WhyNoSuitors()) };
        }

        return suitorClanIds.Select(Suitor);
    }

    private LedgerRow Suitor(string clanId)
    {
        string? lordClanId = _affinity.LordOf(clanId);
        int fee = _lordshipAffairs.FeeOf(clanId);

        return new LedgerRow(
            _names.Patron(clanId),
            _names.Degree(_dignityRoll.Of(clanId)) + "'s house. "
            + (lordClanId is null ? "Serves nobody." : "Serves " + _names.Patron(lordClanId) + " now."),
            fee + " a year",
            "Retain (" + fee + " a year)",
            () => _lordshipAffairs.Retain(clanId));
    }

    private LedgerRow Lord(string clanId)
    {
        Indenture? indenture = _indentureRepository.FindByRetainer(clanId);

        if (indenture is null)
        {
            return new LedgerRow(
                "You wear no lord's livery",
                "A retained man draws a yearly fee, and his lord's power stands behind him.");
        }

        return new LedgerRow(
            _names.Patron(indenture.LordClanId),
            "Good lordship " + _goodLordship.ScoreOf(indenture.LordClanId) + " of 100. Your favour with him: "
            + _serviceAffairs.FavourWith(indenture.LordClanId) + ".",
            indenture.AnnualFee + " a year",
            "Leave his service",
            _patronageAffairs.LeaveLord);
    }

    /// <summary>
    /// The figure is the houses a lord retains himself; the note adds those who follow him through
    /// his retainers, because both are read as "his affinity" and they differ.
    /// </summary>
    private IEnumerable<LedgerRow> GreatAffinities(string playerClanId) =>
        _overlords.GetHouses()
            .Select(houseId => new
            {
                HouseId = houseId,
                Retained = _affinity.RetainerCountOf(houseId),
                Following = _affinity.FollowingOf(houseId).Count
            })
            .Where(house => house.Following > 0 && house.HouseId != playerClanId)
            .OrderByDescending(house => house.Retained)
            .ThenByDescending(house => house.Following)
            .ThenBy(house => house.HouseId, System.StringComparer.Ordinal)
            .Take(GreatAffinitiesShown)
            .Select(house => new LedgerRow(
                _names.Patron(house.HouseId),
                "Good lordship " + _goodLordship.ScoreOf(house.HouseId) + " of 100. Your favour: "
                + _serviceAffairs.FavourWith(house.HouseId) + "."
                + (house.Following > house.Retained ? " " + house.Following + " houses with their retainers' men." : ""),
                house.Retained + (house.Retained == 1 ? " house" : " houses")));
}
