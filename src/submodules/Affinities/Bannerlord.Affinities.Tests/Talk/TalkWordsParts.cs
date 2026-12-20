using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.TalkTests;

/// <summary>
/// The game-layer words of the talk wired over a rig. Without a campaign every house and
/// settlement is named by its id, and a shire by its name.
/// </summary>
public sealed class TalkWordsParts
{
    public TalkWordsParts(Rig rig)
    {
        Names = new Names(new CampaignLookup(), rig.ShireMap, new PlaceNames());
        OfficePlaceWords = new OfficePlaceWords(Names);
        RumourWords = new RumourWords(
            Names, OfficePlaceWords, rig.Offices, rig.Manors, rig.World, new QuarrelThingWords(Names, OfficePlaceWords, rig.Manors, rig.Offices));
        OpeningWords = new OpeningWords(Names, OfficePlaceWords, rig.Offices, rig.Manors);
        HouseFactsReader = new HouseFactsReader(rig.Affinity, rig.Offices, rig.World, rig.World, Names);
        ShireFactsReader = new ShireFactsReader(rig.ShireMap, rig.RegionalPower, rig.Offices, Names);
        LandFactsReader = new LandFactsReader(rig.World, rig.World, rig.ShireMap, rig.Manors, rig.Offices, rig.OfficePatrons, Names);
    }

    public Names Names { get; }
    public OfficePlaceWords OfficePlaceWords { get; }
    public RumourWords RumourWords { get; }
    public OpeningWords OpeningWords { get; }
    public HouseFactsReader HouseFactsReader { get; }
    public ShireFactsReader ShireFactsReader { get; }
    public LandFactsReader LandFactsReader { get; }
}
