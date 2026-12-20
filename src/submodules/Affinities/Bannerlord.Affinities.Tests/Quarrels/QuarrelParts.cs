using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Registry;
using Bannerlord.Affinities.Tests.DutiesTests;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.QuarrelsTests;

/// <summary>
/// The quarrels wired over a duty rig, whose court they bring cases to. The world: the shire
/// "warwickshire" of the Crown "york", with the town "warwick", the castle "kenilworth" and the
/// village "stoneleigh"; "beaumont" holds Hall manor and "clinton" Grange manor at Stoneleigh.
/// Here every house is of the realm "england"; "warwick" and "willoughby" are earls, Beaumont wears
/// Warwick's livery and Clinton Willoughby's, and both are knights' houses. The rolls are the
/// module's own registries; chance is a fake that draws what it is told, 0 when it is told nothing.
/// </summary>
public sealed class QuarrelParts
{
    public const string Player = DutyRig.Player;
    public const string Hero = DutyRig.Hero;

    public QuarrelParts()
    {
        Rig.World.AddHouse("warwick", "richard_neville", 3000).AddHouse("willoughby", "robert_willoughby", 3000);
        Rig.World.PeerageByClan["warwick"] = Dignity.Earl;
        Rig.World.PeerageByClan["willoughby"] = Dignity.Earl;
        Rig.StandingLadder.Place("john_beaumont", Dignity.Knight, 0f);
        Rig.StandingLadder.Place("will_clinton", Dignity.Knight, 0f);
        Rig.StandingLadder.Place(Hero, Dignity.Esquire, 0f);

        foreach (string clanId in new[] { Player, "york", "beaumont", "clinton", "beauchamp", "warwick", "willoughby" })
        {
            Rig.World.RealmByClan[clanId] = "england";
        }

        Retain("beaumont", "warwick");
        Retain("clinton", "willoughby");

        Bar = new QuarrelBar(Rig.World, Rig.World, Rig.World, Rig.ShireMap, Rig.Affinity);
        Neighbours = new QuarrelNeighbours(Rig.Manors, Rig.Offices, Bar);
        Weight = new QuarrelWeight(Rig.RegionalPower, Rig.ShireMap, Rig.Offices, Draw, Rules);
        Post = new MessengerPost(Queue, Rules);
        Withheld = new WithheldIncome(Rig.Manors, Rig.Offices, Rig.World, Rig.OfficeCatalogue, Rig.DailyRate, Rig.World, Rig.World, Roll, Rules);
        Ending = new QuarrelEnding(Roll, Post, Rig.GoodLordship, Rig.TalkOfTheShire, Withheld, Rules);
        Begin = new BeginQuarrelUseCase(Roll, Draw, Rig.Offices, Rig.Affinity, Post, Rig.TalkOfTheShire, Rules);
        DrawQuarrels = new DrawQuarrelsUseCase(Roll, Draw, Rig.ShireMap, Rig.World, Rig.Affinity, Neighbours, Begin, Rules);
        Stage = new StageQuarrelUseCase(Roll, Rig.ShireMap, Rig.Affinity, Bar, Neighbours, Begin);
        Settle = new SettleByWeightUseCase(Rig.Affinity, Weight, Ending);
        HisMans = new HisMansQuarrelUseCase(
            Rig.World, Rig.World, Rig.World, Duty.Regard, Rig.DignityRoll, Rig.Affinity, Rig.GoodLordship, Weight, Ending, Rules);
        HisHolding = new HisHoldingQuarrelUseCase(
            Rig.World, Rig.World, Rig.Favour, Rig.World, Rig.FavourBook, Renown, Rig.Manors, Rig.Offices, Roll, Rig.Affinity, Weight, Ending, Rules);
        Court = new CourtQuarrelUseCase(Rig.Offices, Rig.World, Duty.Duties, Duty.Plans, Duty.Cases, Duty.Judge, Duty.Do, Settle, Ending);
        Answer = new AnswerQuarrelUseCase(Roll, HisMans, HisHolding, Court, Settle);
        Round = new QuarrelRoundUseCase(Roll, Bar, Rig.Affinity, Begin, Settle, HisMans, HisHolding, Ending, Post, Withheld);
        SuitorMessenger = new SuitorMessengerUseCase(Queue, Post, Rig.Suitors, Rules);
        EstateIncome = new EstateIncome(Rig.Manors, Rig.World, Rig.World, Rig.World, Roll);
    }

    public DutyRig Duty { get; } = new();
    public Rig Rig => Duty.Rig;
    public QuarrelRules Rules { get; } = new();
    public QuarrelRegistry Roll { get; } = new(new SaveLine());
    public MessengerRegistry Queue { get; } = new(new SaveLine());
    public FakeQuarrelDraw Draw { get; } = new();
    public FakeRenownLoss Renown { get; } = new();

    public QuarrelBar Bar { get; }
    public QuarrelNeighbours Neighbours { get; }
    public QuarrelWeight Weight { get; }
    public MessengerPost Post { get; }
    public WithheldIncome Withheld { get; }
    public QuarrelEnding Ending { get; }
    public BeginQuarrelUseCase Begin { get; }
    public DrawQuarrelsUseCase DrawQuarrels { get; }
    public StageQuarrelUseCase Stage { get; }
    public SettleByWeightUseCase Settle { get; }
    public HisMansQuarrelUseCase HisMans { get; }
    public HisHoldingQuarrelUseCase HisHolding { get; }
    public CourtQuarrelUseCase Court { get; }
    public AnswerQuarrelUseCase Answer { get; }
    public QuarrelRoundUseCase Round { get; }
    public SuitorMessengerUseCase SuitorMessenger { get; }
    public EstateIncome EstateIncome { get; }

    public Shire Shire => Rig.ShireMap.Find(DutyRig.Shire)!;

    /// <summary>Makes a house the man of a lord.</summary>
    public void Retain(string clanId, string lordClanId) => Rig.Indentures.Save(new Indenture(clanId, lordClanId, 0, 0f));

    /// <summary>Gives the house the shire's office of that kind.</summary>
    public Office Appoint(OfficeKind kind, string holderClanId) =>
        Duty.Appoint(DutyRig.Shire + ":" + kind, kind, DutyRig.Shire, holderClanId);

    /// <summary>Begins the Beaumont and Clinton quarrel over the mill at Stoneleigh, Beaumont first.</summary>
    public Quarrel BeaumontAndClinton(float day = 10f, string? holdingId = null, string first = "beaumont", string second = "clinton") =>
        Begin.Begin(new NeighbourPair(first, second, "stoneleigh", DutyRig.Shire, holdingId), Player, day);

    /// <summary>Gives the player's house a manor at Stoneleigh.</summary>
    public Manor PlayersManor()
    {
        var manor = new Manor("croft", "Croft manor", "stoneleigh", Player, 840, false);
        Rig.Manors.Save(manor);

        return manor;
    }

    /// <summary>The words of the quarrels over the rig, naming every house by its id.</summary>
    public QuarrelWords Words()
    {
        var names = new Names(new CampaignLookup(), Rig.ShireMap, new PlaceNames());

        return new QuarrelWords(names, ThingWords(names), new FakeCalendar(), Rig.Affinity, Rules);
    }

    public QuarrelThingWords ThingWords(Names names) =>
        new(names, new OfficePlaceWords(names), Rig.Manors, Rig.Offices);
}

/// <summary>Draws what it is told, in order, and 0 once it has nothing left to tell.</summary>
public sealed class FakeQuarrelDraw : IQuarrelDraw
{
    public Queue<int> Next { get; } = new();

    public int Below(int count) => Next.Count == 0 ? 0 : Math.Min(Next.Dequeue(), count - 1);

    /// <summary>Lines up the draws in order.</summary>
    public void Then(params int[] draws)
    {
        foreach (int draw in draws)
        {
            Next.Enqueue(draw);
        }
    }
}

public sealed class FakeRenownLoss : IRenownLoss
{
    public Dictionary<string, float> Lost { get; } = new();

    public void Lose(string clanId, float renown) => Lost[clanId] = (Lost.TryGetValue(clanId, out float lost) ? lost : 0f) + renown;
}
