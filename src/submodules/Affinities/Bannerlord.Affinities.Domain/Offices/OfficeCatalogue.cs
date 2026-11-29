using Bannerlord.Affinities.Domain.Common;

namespace Bannerlord.Affinities.Domain.Offices;

/// <summary>
/// What an office asks and gives: the least degree that may hold it, its yearly fee, how long it
/// is held for (null for an office held at pleasure), the favour its patron wants, and what it
/// counts for in the shire.
/// </summary>
public readonly struct OfficeTerms
{
    public OfficeTerms(Dignity minimumRank, int annualFee, int? termDays, int favourNeeded, float power)
    {
        MinimumRank = minimumRank;
        AnnualFee = annualFee;
        TermDays = termDays;
        FavourNeeded = favourNeeded;
        Power = power;
    }

    public Dignity MinimumRank { get; }
    public int AnnualFee { get; }
    public int? TermDays { get; }
    public int FavourNeeded { get; }
    public float Power { get; }
}

/// <summary>The terms of every kind of office, and the limits on holding them.</summary>
public sealed class OfficeCatalogue
{
    public int MaximumOfficesPerHouse => 2;

    /// <summary>The extra favour a patron wants before he turns a sitting officer out for a newcomer.</summary>
    public int SupplantingMargin => 20;

    public OfficeTerms TermsOf(OfficeKind kind) =>
        kind == OfficeKind.Bailiff ? new OfficeTerms(Dignity.Gentleman, 1600, null, 15, 2f) :
        kind == OfficeKind.Steward ? new OfficeTerms(Dignity.Esquire, 4000, null, 30, 8f) :
        kind == OfficeKind.Constable ? new OfficeTerms(Dignity.Esquire, 5000, null, 40, 10f) :
        kind == OfficeKind.JusticeOfThePeace ? new OfficeTerms(Dignity.Esquire, 2500, null, 30, 8f) :
        kind == OfficeKind.Sheriff ? new OfficeTerms(Dignity.Knight, 6000, FeudalYear.Days, 50, 20f) :
        new OfficeTerms(Dignity.Knight, 12000, null, 70, 30f);
}
