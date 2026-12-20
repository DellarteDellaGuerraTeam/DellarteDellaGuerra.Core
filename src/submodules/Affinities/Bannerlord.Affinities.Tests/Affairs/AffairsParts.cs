using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace Bannerlord.Affinities.Tests.AffairsTests;

/// <summary>
/// The game-layer pieces several affairs share, wired over a rig: the names, the notifier, the
/// ladder's affairs and the king's officers. Nothing here reaches the game until it is asked
/// about the player, so a test may build them freely.
/// </summary>
public sealed class AffairsParts
{
    public AffairsParts(Rig rig)
    {
        CampaignLookup = new CampaignLookup();
        Notifier = new Notifier(NullLogger<Notifier>.Instance);
        Names = new Names(CampaignLookup, rig.ShireMap, new PlaceNames());
        DistraintSummons = new DistraintSummons(rig.StandingRules);
        LadderAffairs = new LadderAffairs(
            CampaignLookup, rig.Standings, rig.StandingLadder, rig.GrantArms, new ArmsPrice(rig.ServiceRoll, rig.StandingRules),
            rig.Distraint, rig.Ennoble, new LapseBaronyUseCase(rig.Standings, rig.World, rig.World, rig.StandingLadder),
            rig.StandingRules, new PeerageHerald(rig.DignityRoll, Notifier), DistraintSummons);
        DistraintOfficers = new DistraintOfficers(CampaignLookup, LadderAffairs, DistraintSummons, Notifier, new DistraintPrompt());
    }

    public CampaignLookup CampaignLookup { get; }
    public Notifier Notifier { get; }
    public Names Names { get; }
    public DistraintSummons DistraintSummons { get; }
    public LadderAffairs LadderAffairs { get; }
    public DistraintOfficers DistraintOfficers { get; }
}
