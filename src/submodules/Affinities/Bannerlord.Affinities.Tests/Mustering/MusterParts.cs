using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Bannerlord.Affinities.Registry;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;

namespace Bannerlord.Affinities.Tests.MusteringTests;

/// <summary>
/// The muster's rules wired over a rig. The roll is the module's own registry, which keeps
/// nothing but plain data; the talk of the shire is a fake that writes down what it heard.
/// </summary>
public sealed class MusterParts
{
    public MusterParts(Rig rig)
    {
        Rig = rig;
        Roll = new MusterRoll(new SaveLine());
        CallMuster = new CallMusterUseCase(Roll, Roll, Rumours, rig.World, rig.Affinity, Rules);
        CallFeudMusters = new CallFeudMustersUseCase(rig.Indentures, CallMuster, Roll, Rules);
        Over = new MusterOver(rig.World, rig.World);
        EndMuster = new EndMusterUseCase(Roll, Roll, Over, rig.Affinity, rig.GoodLordship, Rules);
        AnswerSummons = new AnswerSummonsUseCase(Roll, Roll, Over, rig.World, Reach, rig.World, rig.Affinity, rig.RecordDeed, Rules);
        NoteBattle = new NoteMusterBattleUseCase(Roll);
        NoteRider = new NoteMusterRiderUseCase(Roll);
        Ride = new MusterRide(Rules);
    }

    public Rig Rig { get; }
    public MusterRules Rules { get; } = new();
    public MusterRoll Roll { get; }
    public FakeMusterRumours Rumours { get; } = new();
    public FakeSummonsReach Reach { get; } = new();
    public MusterOver Over { get; }
    public CallMusterUseCase CallMuster { get; }
    public CallFeudMustersUseCase CallFeudMusters { get; }
    public EndMusterUseCase EndMuster { get; }
    public AnswerSummonsUseCase AnswerSummons { get; }
    public NoteMusterBattleUseCase NoteBattle { get; }
    public NoteMusterRiderUseCase NoteRider { get; }
    public MusterRide Ride { get; }

    /// <summary>Adds a lord and the knights' houses he retains.</summary>
    public void Lord(string lordClanId, params string[] retainerClanIds)
    {
        var houseBuilder = new HouseBuilder(Rig);
        houseBuilder.House(lordClanId, Dignity.Earl);

        foreach (string retainerClanId in retainerClanIds)
        {
            houseBuilder.House(retainerClanId, Dignity.Knight);
            houseBuilder.Retain(retainerClanId, lordClanId);
        }
    }

    /// <summary>Writes down that the called houses were free to ride to their lord, as the ride hook does.</summary>
    public void Rode(string lordClanId, params string[] clanIds)
    {
        foreach (string clanId in clanIds)
        {
            NoteRider.Execute(lordClanId, clanId);
        }
    }
}

/// <summary>Writes down every muster the talk of the shire hears of.</summary>
public sealed class FakeMusterRumours : IMusterRumours
{
    public List<(MusterCall Call, float Day)> Heard { get; } = new();

    public void Called(MusterCall musterCall, float day) => Heard.Add((musterCall, day));
}

/// <summary>Every lord can be joined, but those it is told cannot.</summary>
public sealed class FakeSummonsReach : ISummonsReach
{
    public HashSet<string> Unreachable { get; } = new();

    public bool CanBeJoined(string lordHeroId) => !Unreachable.Contains(lordHeroId);
}
