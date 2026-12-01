using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Ledger;

/// <summary>
/// The part of the Offices page that lets the player look at another shire of his realm: which
/// shire the page shows, the way back to where he stands, and one row for each shire of the realm.
/// </summary>
public sealed class RealmShiresSection
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Whereabouts _whereabouts;
    private readonly RealmShires _realmShires;
    private readonly ShireShown _shireShown;
    private readonly IOfficeRepository _officeRepository;
    private readonly Names _names;

    public RealmShiresSection(
        CampaignLookup campaignLookup,
        Whereabouts whereabouts,
        RealmShires realmShires,
        ShireShown shireShown,
        IOfficeRepository officeRepository,
        Names names)
    {
        _campaignLookup = campaignLookup;
        _whereabouts = whereabouts;
        _realmShires = realmShires;
        _shireShown = shireShown;
        _officeRepository = officeRepository;
        _names = names;
    }

    /// <summary>The shire whose offices the page lists, or null when the player stands in none and picked none.</summary>
    public Shire? Shown() =>
        _shireShown.Of(_whereabouts.ShireOfPlayer(), _realmShires.Of(_campaignLookup.PlayerClanId!));

    /// <summary>The row that leads back to where the player stands; nothing when the page already shows that shire.</summary>
    public IReadOnlyList<LedgerRow> WayBack(Shire shown)
    {
        Shire? here = _whereabouts.ShireOfPlayer();

        if (here?.Id == shown.Id)
        {
            return new List<LedgerRow>();
        }

        return new List<LedgerRow>
        {
            new(
                "You are not in " + shown.Name,
                (here is null ? "You stand in no shire." : "You stand in " + here.Name + ".")
                + " A petition is carried to the patron wherever you are: his favour decides.",
                "",
                "Back",
                GoBack)
        };
    }

    /// <summary>The heading and one row for each shire of the player's realm; nothing when he is of no realm.</summary>
    public IReadOnlyList<LedgerRow> Rows(Shire? shown)
    {
        Shire? here = _whereabouts.ShireOfPlayer();
        var rows = new List<LedgerRow>();
        IReadOnlyList<Shire> shires = _realmShires.Of(_campaignLookup.PlayerClanId!);

        if (shires.Count == 0)
        {
            return rows;
        }

        rows.Add(LedgerRow.Heading("The shires of your realm"));
        rows.AddRange(shires.Select(shire => Row(shire, shire.Id == shown?.Id, shire.Id == here?.Id)));

        return rows;
    }

    private LedgerRow Row(Shire shire, bool isShown, bool isHere)
    {
        IReadOnlyList<Office> offices = _officeRepository.InShire(shire.Id);
        int held = offices.Count(office => office.HolderClanId is not null);
        string detail = _names.Government(shire) + (shire.IsMarch ? ", a march" : "") + ". "
                        + offices.Count + " offices, " + held + " held."
                        + (isHere ? " You stand here." : "");

        return isShown
            ? new LedgerRow(shire.Name, detail, "Shown")
            : new LedgerRow(shire.Name, detail, "", "Show", () => Show(shire));
    }

    private Outcome Show(Shire shire)
    {
        _shireShown.Pick(shire.Id);

        return new Outcome(true, "The page shows the offices of " + shire.Name + ".");
    }

    private Outcome GoBack()
    {
        _shireShown.GoBack();

        return new Outcome(true, _whereabouts.ShireOfPlayer() is null
            ? "You stand in no shire: the page lists no shire's offices until you show one."
            : "The page shows the offices of the shire you stand in.");
    }
}
