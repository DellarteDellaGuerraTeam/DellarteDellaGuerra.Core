using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;

namespace Bannerlord.Affinities.Tests.DutiesTests;

/// <summary>
/// The duties wired over a rig and their own fakes, with a world ready to use: the player's house
/// "player" headed by "hero", the shire "warwickshire" governed by the Crown "york", with the town
/// "warwick", the castle "kenilworth" and the village "stoneleigh", each lorded over by "york".
/// The player is sheriff of the shire by York's gift. Two houses, "beaumont" and "clinton", hold
/// manors at Stoneleigh. A band of outlaws is abroad in the shire unless a test clears Outlaws.
/// </summary>
public sealed class DutyRig
{
    public const string Player = "player";
    public const string Hero = "hero";
    public const string Crown = "york";
    public const string Shire = "warwickshire";
    public const string Sheriff = "warwickshire:Sheriff";

    public DutyRig()
    {
        ShireFixtures.Govern(Rig, ShireFixtures.Royal(
            Shire, Crown, ShireFixtures.Town("warwick"), ShireFixtures.Castle("kenilworth"), ShireFixtures.Village("stoneleigh")));
        Rig.World.AddHouse(Player, Hero, 5000).AddHouse(Crown, "edward").AddHouse("beaumont", "john_beaumont", 2000)
            .AddHouse("clinton", "will_clinton", 2000).AddHouse("beauchamp", "richard");
        Rig.World.LordBySettlement["warwick"] = Crown;
        Rig.World.LordBySettlement["kenilworth"] = Crown;
        Rig.World.LordBySettlement["stoneleigh"] = Crown;
        Rig.Manors.Save(new Manor("hall", "Hall manor", "stoneleigh", "beaumont", 600, false));
        Rig.Manors.Save(new Manor("grange", "Grange manor", "stoneleigh", "clinton", 600, false));

        Rig.VacancyWatches.Watches.Add(new DutiesEndWithOffice(Duties));
        Outlaws.OutlawShires.Add(Shire);

        Plans = new DutyPlans(Rules);
        Ground = new DutyGround(Rig.World, Sieges, Rig.World, Rig.World, Outlaws, Plans, Rules);
        Places = new DutyPlaces(Rig.ShireMap, Plans, Draw, Ground);
        Discharge = new DutyDischarge(Duties, Rig.OfficePatrons, Rig.RecordDeed, Rig.World, Rules);
        Cases = new CourtCases(Rig.Manors, Rig.Offices, Rig.World, Rig.ShireMap, Rig.Affinity, Draw, Discharge);
        Lay = new LayDutyUseCase(Duties, Plans, Places, Cases, Rules);
        Round = new DutyRoundUseCase(
            Duties, Rig.Offices, Lay, Ground, Discharge, Rig.OfficeRegister, Rig.TalkOfTheShire, Rules, Rig.PetitionBars);
        Habit = new CorruptionHabit(Judgements, Rules);
        Judge = new JudgeCaseUseCase(Judgements, Rig.World, Rig.World, Regard, Rig.RecordDeed, Discharge, Rig.TalkOfTheShire, Rules, Rig.Affinity);
        Folk = new DutyFolk(Notables, Rig.World);
        Options = new DutyOptions(Plans, Judge, Provisions, Rig.World, Rules, Habit, Discharge, Folk);
        Do = new DoDutyUseCase(
            Duties, Rig.Offices, Options, Judge, Discharge, Provisions, Rig.World, Rig.Favour, Plans,
            new DutyConsequences(Habit, Discharge, Regard), Works, Rules);
    }

    public Rig Rig { get; } = new();
    public DutyRules Rules { get; } = new();
    public FakeDutyRepository Duties { get; } = new();
    public FakeJudgementRoll Judgements { get; } = new();
    public FakeDutyDraw Draw { get; } = new();
    public FakeSieges Sieges { get; } = new();
    public FakeProvisions Provisions { get; } = new();
    public FakeRegard Regard { get; } = new();
    public FakeOutlaws Outlaws { get; } = new();
    public FakeWorks Works { get; } = new();
    public FakePlaceNotables Notables { get; } = new();
    public DutyFolk Folk { get; }

    public DutyPlans Plans { get; }
    public DutyPlaces Places { get; }
    public CourtCases Cases { get; }
    public DutyGround Ground { get; }
    public CorruptionHabit Habit { get; }
    public DutyDischarge Discharge { get; }
    public LayDutyUseCase Lay { get; }
    public DutyRoundUseCase Round { get; }
    public JudgeCaseUseCase Judge { get; }
    public DutyOptions Options { get; }
    public DoDutyUseCase Do { get; }

    /// <summary>Saves an office and appoints the house to it by the patron's gift on the day.</summary>
    public Office Appoint(string officeId, OfficeKind kind, string seatId, string holderClanId = Player, string patronId = Crown, float day = 0f)
    {
        var office = new Office(officeId, kind, seatId, Shire);
        Rig.Offices.Save(office);
        Rig.OfficeRegister.Appoint(office, holderClanId, patronId, day);

        return Rig.Offices.Find(officeId)!;
    }

    public Office MakeSheriff(float day = 0f) => Appoint(Sheriff, OfficeKind.Sheriff, Shire, day: day);

    /// <summary>Makes a house the man of a lord.</summary>
    public void Retain(string clanId, string lordClanId) => Rig.Indentures.Save(new Indenture(clanId, lordClanId, 0, 0f));

    public IReadOnlyList<DutyEvent> RoundOn(float day) => Round.Execute(Hero, Player, day);
}
