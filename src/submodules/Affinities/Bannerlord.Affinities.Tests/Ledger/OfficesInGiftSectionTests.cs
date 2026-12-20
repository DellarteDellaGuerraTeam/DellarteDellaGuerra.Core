using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Ledger;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.LedgerTests;

public class OfficesInGiftSectionTests
{
    private const string Patron = "york";
    private const string AnotherChoice = "Or give it to another house";

    private readonly Rig _rig = new();
    private readonly OfficesInGiftSection _officesInGiftSection;

    public OfficesInGiftSectionTests()
    {
        var campaignLookup = new CampaignLookup();
        var names = new Names(campaignLookup, _rig.ShireMap, new PlaceNames());
        var officeAffairs = new OfficeAffairs(
            campaignLookup, _rig.Offices, _rig.OfficePatrons, _rig.OfficeRegister, _rig.OfficeCatalogue,
            _rig.PetitionOffice, _rig.GrantOffice, _rig.TakeBackOffice, _rig.MakeOffering, _rig.GoodLordship, names, _rig.TalkOfTheShire,
            _rig.PetitionBars);

        ShireFixtures.Govern(_rig, ShireFixtures.Royal("Essex", Patron));
        _rig.Offices.Save(new Office("justice", OfficeKind.JusticeOfThePeace, "Essex", "Essex"));
        _officesInGiftSection = new OfficesInGiftSection(
            campaignLookup, _rig.Offices, _rig.OfficeCatalogue, _rig.OfficeCandidates, _rig.Affinity, officeAffairs, names);
    }

    private void Retain(params string[] retainerClanIds)
    {
        foreach (string retainerClanId in retainerClanIds)
        {
            _rig.Indentures.Save(new Indenture(retainerClanId, Patron, 0, 0f));
        }
    }

    private List<LedgerRow> Entries() => _officesInGiftSection.RowsFor(Patron).Where(row => !row.IsHeading).ToList();

    [Fact]
    public void RowsFor_NamesAVacantOfficeOnce_WhenSeveralHousesCouldTakeIt()
    {
        Retain("clan_a", "clan_b", "clan_c");

        IEnumerable<string> titles = Entries().Select(row => row.Title);

        Assert.Equal(new[] { "Justice of the Peace of Essex", AnotherChoice, AnotherChoice }, titles);
    }

    [Fact]
    public void RowsFor_GivesEachCandidateAGrantButtonOfItsOwn()
    {
        Retain("clan_a", "clan_b", "clan_c");

        List<LedgerRow> entries = Entries();

        Assert.Equal(new[] { "Grant to clan_a", "Grant to clan_b", "Grant to clan_c" }, entries.Select(row => row.ActionText));
        Assert.All(entries, row => Assert.NotNull(row.Action));
    }

    [Fact]
    public void RowsFor_WritesTheFeeOnlyOnTheRowThatNamesTheOffice()
    {
        Retain("clan_a", "clan_b", "clan_c");

        IEnumerable<string> fees = Entries().Select(row => row.Value);

        Assert.Equal(new[] { "2500 a year", "", "" }, fees);
    }

    [Fact]
    public void RowsFor_SaysVacantOnce_AndDescribesEveryCandidate()
    {
        Retain("clan_a", "clan_b", "clan_c");

        IEnumerable<string> details = Entries().Select(row => row.Detail);

        Assert.Equal(
            new[]
            {
                "Vacant. clan_a, your retainer, holds 0 offices.",
                "clan_b, your retainer, holds 0 offices.",
                "clan_c, your retainer, holds 0 offices."
            },
            details);
    }

    [Fact]
    public void RowsFor_ShowsThreeCandidatesAtMost()
    {
        Retain("clan_a", "clan_b", "clan_c", "clan_d");

        Assert.Equal(3, Entries().Count);
    }

    [Fact]
    public void RowsFor_WritesNoOtherChoice_WhenOneHouseAloneCouldTakeTheOffice()
    {
        Retain("clan_a");

        LedgerRow only = Assert.Single(Entries());

        Assert.Equal("Justice of the Peace of Essex", only.Title);
    }

    [Fact]
    public void RowsFor_NamesEachOfficeOnce_WhenTwoOfficesAreVacant()
    {
        Retain("clan_a", "clan_b");
        _rig.Offices.Save(new Office("sheriff", OfficeKind.Sheriff, "Essex", "Essex"));

        IEnumerable<string> titles = Entries().Select(row => row.Title);

        Assert.Equal(
            new[] { "Sheriff of Essex", AnotherChoice, "Justice of the Peace of Essex", AnotherChoice },
            titles);
    }

    [Fact]
    public void RowsFor_NamesARetainerWhoCanTakeNoVacantOffice_AndWhy()
    {
        Retain("clan_a", "clan_b", "clan_c");
        _rig.Offices.Save(new Office("c1", OfficeKind.Constable, "c1", "Essex", "clan_b", "lancaster"));
        _rig.Offices.Save(new Office("c2", OfficeKind.Constable, "c2", "Essex", "clan_b", "lancaster"));
        _rig.World.SetAtWar("clan_c", Patron);

        LedgerRow last = Entries().Last();

        Assert.Equal(
            ("Retainers not offered", "clan_b holds 2 offices already. clan_c is at war with you."),
            (last.Title, last.Detail));
        Assert.Null(last.Action);
    }

    [Fact]
    public void RowsFor_NamesNoRetainer_WhenEachCouldTakeAVacantOffice()
    {
        Retain("clan_a", "clan_b");

        Assert.DoesNotContain(Entries(), row => row.Title == "Retainers not offered");
    }

    [Fact]
    public void RowsFor_KeepsTheOfficesNameAndFee_WhenNobodyCouldTakeIt()
    {
        LedgerRow only = Assert.Single(Entries());

        Assert.Equal(("Justice of the Peace of Essex", "2500 a year"), (only.Title, only.Value));
        Assert.Null(only.Action);
    }
}
