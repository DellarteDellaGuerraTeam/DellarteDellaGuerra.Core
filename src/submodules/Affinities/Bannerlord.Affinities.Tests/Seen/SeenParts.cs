using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Seen;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.SeenTests;

/// <summary>
/// The readers of what the map shows, wired over a rig. With no game loaded every id reads as its
/// own name, so a test asserts on ids.
/// </summary>
public sealed class SeenParts
{
    public SeenParts(Rig rig)
    {
        Names = new Names(new CampaignLookup(), rig.ShireMap, new PlaceNames());
        ReputeBands = new ReputeBands(rig.RetainingRules);
        HouseFactsReader = new HouseFactsReader(
            rig.Affinity, rig.DignityRoll, rig.GoodLordship, ReputeBands, rig.Offices, rig.OfficeCatalogue, rig.World, Names);
        OfficeHeldReader = new OfficeHeldReader(rig.OfficePatrons, rig.OfficeCatalogue, Names);
        SeatFactsReader = new SeatFactsReader(rig.ShireMap, rig.Offices, rig.Manors, rig.World, OfficeHeldReader, Names);
        WhoHoldsFactsReader = new WhoHoldsFactsReader(rig.ShireMap, rig.Offices, OfficeHeldReader, PetitionCheck, Names);
    }

    public Names Names { get; }
    public ReputeBands ReputeBands { get; }
    public HouseFactsReader HouseFactsReader { get; }
    public OfficeHeldReader OfficeHeldReader { get; }
    public SeatFactsReader SeatFactsReader { get; }
    public FakePetitionCheck PetitionCheck { get; } = new();
    public WhoHoldsFactsReader WhoHoldsFactsReader { get; }
}

/// <summary>Stands in for the player's petitions: refuses the offices it is told to, and spends 7 favour on any.</summary>
public sealed class FakePetitionCheck : IPetitionCheck
{
    public Dictionary<string, string> RefusalByOfficeId { get; } = new();

    public string? WhyNot(Office office) => RefusalByOfficeId.TryGetValue(office.Id, out string? refusal) ? refusal : null;

    public int FavourSpentOn(Office office) => 7;
}
