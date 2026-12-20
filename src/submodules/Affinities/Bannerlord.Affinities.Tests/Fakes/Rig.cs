using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Inheritance;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Talk;

namespace Bannerlord.Affinities.Tests.Fakes;

/// <summary>
/// The whole domain wired over the fakes, with the default rules. A test builds one rig, sets up
/// facts on <see cref="World"/> and the stores, runs a use case, and asserts on what changed.
/// </summary>
public sealed class Rig
{
    public FakeWorld World { get; } = new();
    public FakeStandingRepository Standings { get; } = new();
    public FakeDeedLog DeedLog { get; } = new();
    public FakeFavourLedger Favour { get; } = new();
    public FakeFavourHistory FavourHistory { get; } = new();
    public FakeEnlistmentRepository Enlistments { get; } = new();
    public FakeServiceRoll ServiceRoll { get; } = new();
    public FakeIndentureRepository Indentures { get; } = new();
    public FakeGoodLordshipLedger GoodLordshipLedger { get; } = new();
    public FakeManorRepository Manors { get; } = new();
    public FakeOfficeRepository Offices { get; } = new();
    public FakeSeeTreasury SeeTreasury { get; } = new();
    public FakePromiseRepository Promises { get; } = new();
    public FakeVictoryRoll VictoryRoll { get; } = new();
    public FakeLesserGentry LesserGentry { get; } = new();
    public FakePetitionBars PetitionBars { get; } = new();

    public StandingRules StandingRules { get; } = new();
    public ServiceRules ServiceRules { get; } = new();
    public RetainingRules RetainingRules { get; } = new();
    public EstateRules EstateRules { get; } = new();
    public PowerRules PowerRules { get; } = new();
    public PatronageRules PatronageRules { get; } = new();
    public InheritanceRules InheritanceRules { get; } = new();
    public OfficeCatalogue OfficeCatalogue { get; } = new();
    public DailyRate DailyRate { get; } = new();
    public AccountBook AccountBook { get; } = new();

    public FavourBook FavourBook { get; }
    public StandingLadder StandingLadder { get; }
    public DignityRoll DignityRoll { get; }
    public GrantArmsUseCase GrantArms { get; }
    public DubKnightUseCase DubKnight { get; }
    public DistraintUseCase Distraint { get; }
    public EnnobleUseCase Ennoble { get; }
    public SeedStandingsUseCase SeedStandings { get; }

    public RecordDeedUseCase RecordDeed { get; }
    public EnlistUseCase Enlist { get; }
    public DischargeUseCase Discharge { get; }
    public TickEnlistmentUseCase TickEnlistment { get; }

    public Affinity Affinity { get; }
    public GoodLordship GoodLordship { get; }
    public SealIndentureUseCase SealIndenture { get; }
    public BreakIndentureUseCase BreakIndenture { get; }
    public ReviewAffinitiesUseCase ReviewAffinities { get; }
    public ReRateFeesUseCase ReRateFees { get; }
    public RecordSharedVictoriesUseCase RecordSharedVictories { get; }
    public DubRetainerUseCase DubRetainer { get; }
    public LordsDubUseCase LordsDub { get; }
    public SeedAffinitiesUseCase SeedAffinities { get; }
    public RetainerWillingness RetainerWillingness { get; }
    public Suitors Suitors { get; }
    public LordsRetainUseCase LordsRetain { get; }
    public FeesDue FeesDue { get; }
    public RetainSuitorUseCase RetainSuitor { get; }
    public JudgeUnpaidFeesUseCase JudgeUnpaidFees { get; }
    public RetainingAccounts RetainingAccounts { get; }
    public Retinue Retinue { get; }

    public EstateIncome EstateIncome { get; }
    public ManorSurvey ManorSurvey { get; }
    public PurchaseManorUseCase PurchaseManor { get; }
    public SellManorUseCase SellManor { get; }
    public ReviewManorsUseCase ReviewManors { get; }
    public TenantLevyUseCase TenantLevy { get; }
    public LordsBuyManorsUseCase LordsBuyManors { get; }
    public EstateAccounts EstateAccounts { get; }

    public ShireMap ShireMap { get; }
    public RealmShires RealmShires { get; }
    public RegionalPower RegionalPower { get; }
    public ShireFarm ShireFarm { get; }
    public MakeOfferingUseCase MakeOffering { get; }

    public OfficePatrons OfficePatrons { get; }
    public OfficeRegister OfficeRegister { get; }
    public FakeVacancyWatches VacancyWatches { get; } = new();
    public OfficeSurvey OfficeSurvey { get; }
    public PetitionOfficeUseCase PetitionOffice { get; }
    public ReviewOfficesUseCase ReviewOffices { get; }
    public OfficeCandidates OfficeCandidates { get; }
    public FillVacanciesUseCase FillVacancies { get; }
    public GrantOfficeUseCase GrantOffice { get; }
    public TakeBackOfficeUseCase TakeBackOffice { get; }
    public OfficeAccounts OfficeAccounts { get; }

    public CloseDayUseCase CloseDay { get; }

    public SeekIndentureUseCase SeekIndenture { get; }
    public PetitionManorUseCase PetitionManor { get; }
    public MakePromiseUseCase MakePromise { get; }
    public SettlePromisesUseCase SettlePromises { get; }
    public PromiseBond PromiseBond { get; }
    public BaronyRealm BaronyRealm { get; }
    public PromisedHouse PromisedHouse { get; }
    public FeudBaronies FeudBaronies { get; }
    public GiveWordUseCase GiveWord { get; }
    public BreakWordUseCase BreakWord { get; }

    public SuccessionUseCase Succession { get; }
    public SueLiveryUseCase SueLivery { get; }
    public ComeOfAgeUseCase ComeOfAge { get; }
    public PassOnStandingUseCase PassOnStanding { get; }

    public FakeRumourLog Rumours { get; } = new();
    public FakeHeardRumours HeardRumours { get; } = new();
    public RumourRules RumourRules { get; } = new();
    public TalkOfTheShire TalkOfTheShire { get; }
    public NewsOfTheRealm NewsOfTheRealm { get; }
    public RoundGossip RoundGossip { get; }
    public ReputeBands ReputeBands { get; }
    public OfficeOpenings OfficeOpenings { get; }
    public PlacesGoing PlacesGoing { get; }

    public Rig()
    {
        FavourBook = new FavourBook(Favour, FavourHistory);
        StandingLadder = new StandingLadder(Standings, World);
        DignityRoll = new DignityRoll(Standings, World, World);
        EstateIncome = new EstateIncome(Manors, World, World, World);
        GrantArms = new GrantArmsUseCase(StandingLadder, World, World, new ArmsPrice(ServiceRoll, StandingRules), StandingRules);
        DubKnight = new DubKnightUseCase(StandingLadder, DignityRoll, Favour, FavourBook, DeedLog, StandingRules);
        Distraint = new DistraintUseCase(StandingLadder, Standings, EstateIncome, World, StandingRules);
        Ennoble = new EnnobleUseCase(StandingLadder, World);
        SeedStandings = new SeedStandingsUseCase(LesserGentry, World, Standings, StandingLadder);

        RecordDeed = new RecordDeedUseCase(DeedLog, Favour, FavourBook, new DeedTariff(new Bannerlord.Affinities.Domain.Duties.DutyRules(), new Bannerlord.Affinities.Domain.Mustering.MusterRules()), ServiceRules);
        Enlist = new EnlistUseCase(Enlistments, World, World, World, StandingLadder, ServiceRules);
        Discharge = new DischargeUseCase(Enlistments, World, RecordDeed, ServiceRules);
        TickEnlistment = new TickEnlistmentUseCase(
            Enlistments, World, ServiceRoll, World, StandingLadder, RecordDeed, ServiceRules, new EnlistmentRelease(World, World, World, World, StandingLadder, ServiceRules));

        Affinity = new Affinity(Indentures);
        GoodLordship = new GoodLordship(GoodLordshipLedger, RetainingRules);
        SealIndenture = new SealIndentureUseCase(Indentures, World, DignityRoll, Affinity, RetainingRules);
        OfficeRegister = new OfficeRegister(Offices, World, DignityRoll, OfficeCatalogue, new[] { VacancyWatches });
        PromiseBond = new PromiseBond(Promises, World, Affinity);
        BreakIndenture = new BreakIndentureUseCase(Indentures, GoodLordship, OfficeRegister, World, FavourBook, PromiseBond);
        ReviewAffinities = new ReviewAffinitiesUseCase(
            Indentures, World, World, World, DignityRoll, GoodLordship, RetainingRules, OfficeRegister, PromiseBond);
        ReRateFees = new ReRateFeesUseCase(Indentures, SealIndenture);
        RecordSharedVictories = new RecordSharedVictoriesUseCase(Affinity, VictoryRoll);
        DubRetainer = new DubRetainerUseCase(
            Affinity, DignityRoll, World, VictoryRoll, StandingLadder, GoodLordship, StandingRules);
        LordsDub = new LordsDubUseCase(Indentures, DubRetainer);
        SeedAffinities = new SeedAffinitiesUseCase(World, SealIndenture);
        RetainerWillingness = new RetainerWillingness(Affinity, GoodLordship, RetainingRules, PromiseBond);
        Suitors = new Suitors(World, World, Indentures, SealIndenture, RetainerWillingness, RetainingRules, DignityRoll);
        LordsRetain = new LordsRetainUseCase(
            Indentures, World, SealIndenture, Suitors, GoodLordship, RetainingRules, OfficeRegister, DignityRoll);
        FeesDue = new FeesDue(Indentures, World, World);
        RetainSuitor = new RetainSuitorUseCase(Indentures, Suitors, SealIndenture, OfficeRegister, FeesDue);
        JudgeUnpaidFees = new JudgeUnpaidFeesUseCase(Indentures, FeesDue, GoodLordship);
        RetainingAccounts = new RetainingAccounts(Indentures, DailyRate);
        Retinue = new Retinue(DignityRoll, Manors, Affinity);

        ManorSurvey = new ManorSurvey(Manors, World, EstateRules);
        PurchaseManor = new PurchaseManorUseCase(Manors, World, World, World, World, DignityRoll, EstateRules);
        SellManor = new SellManorUseCase(Manors, World, World, World, World, EstateRules);
        ReviewManors = new ReviewManorsUseCase(Manors, World, EstateIncome, EstateRules, World);
        TenantLevy = new TenantLevyUseCase(Manors, EstateIncome, EstateRules);
        LordsBuyManors = new LordsBuyManorsUseCase(Manors, World, World, PurchaseManor, EstateRules, World, World);
        EstateAccounts = new EstateAccounts(Manors, World, EstateIncome, DailyRate);

        ShireMap = new ShireMap(World);
        RealmShires = new RealmShires(ShireMap, World);
        RegionalPower = new RegionalPower(Manors, Offices, World, OfficeCatalogue, Affinity, PowerRules);
        ShireFarm = new ShireFarm(
            ShireMap, World, World, World, Offices, RegionalPower, new FarmOwed(ShireMap, World, World, World, PowerRules),
            PowerRules);
        MakeOffering = new MakeOfferingUseCase(ShireMap, World, SeeTreasury, DeedLog, RecordDeed, ServiceRules);

        OfficePatrons = new OfficePatrons(World, ShireMap, World);
        OfficeSurvey = new OfficeSurvey(Offices, World);
        PetitionOffice = new PetitionOfficeUseCase(
            Offices, Favour, FavourBook, OfficePatrons, OfficeRegister, OfficeCatalogue, ShireMap, PetitionBars);
        ReviewOffices = new ReviewOfficesUseCase(Offices, OfficePatrons, OfficeRegister, World, World);
        OfficeCandidates = new OfficeCandidates(Offices, OfficeRegister, Affinity, ShireMap, World, World);
        FillVacancies = new FillVacanciesUseCase(
            Offices, OfficePatrons, OfficeRegister, OfficeCandidates, ShireMap,
            new OfficeRewards(Offices, Affinity, GoodLordship, RetainingRules), DignityRoll);
        GrantOffice = new GrantOfficeUseCase(Offices, OfficePatrons, OfficeCandidates, OfficeRegister, new OfficeRewards(Offices, Affinity, GoodLordship, RetainingRules));
        TakeBackOffice = new TakeBackOfficeUseCase(Offices, OfficeRegister, GoodLordship);
        OfficeAccounts = new OfficeAccounts(Offices, OfficeCatalogue, DailyRate);

        CloseDay = new CloseDayUseCase(
            new IAccountSource[] { EstateAccounts, RetainingAccounts, OfficeAccounts, ShireFarm },
            AccountBook, ShireMap, SeeTreasury, new SeeFeeRelief(Offices, OfficeCatalogue, DailyRate, ShireMap, SeeTreasury));

        SeekIndenture = new SeekIndentureUseCase(Favour, SealIndenture, StandingLadder, PatronageRules);
        PetitionManor = new PetitionManorUseCase(Manors, Favour, FavourBook, Affinity, GoodLordship, PatronageRules);
        BaronyRealm = new BaronyRealm(World, World);
        MakePromise = new MakePromiseUseCase(Promises, World, Favour, FavourBook, StandingLadder, Affinity, BaronyRealm, PatronageRules);
        PromisedHouse = new PromisedHouse(World, World, World);
        SettlePromises = new SettlePromisesUseCase(Promises, World, PromisedHouse, GoodLordship, StandingLadder, BaronyRealm, PatronageRules);
        FeudBaronies = new FeudBaronies(World, World, BaronyRealm);
        GiveWord = new GiveWordUseCase(Promises, FeudBaronies, World, Affinity, DignityRoll);
        BreakWord = new BreakWordUseCase(Promises, World, GoodLordship);

        Succession = new SuccessionUseCase(
            Standings, Manors, Indentures, Enlistments, Favour, FavourBook, ServiceRoll, World, World,
            StandingLadder, OfficeRegister, InheritanceRules, new PassOnPromisesUseCase(Promises));
        SueLivery = new SueLiveryUseCase(Manors, World, World, ServiceRoll, InheritanceRules);
        ComeOfAge = new ComeOfAgeUseCase(Manors, InheritanceRules);
        PassOnStanding = new PassOnStandingUseCase(Standings, StandingLadder, InheritanceRules);

        TalkOfTheShire = new TalkOfTheShire(Rumours, ShireMap, World, RumourRules);
        NewsOfTheRealm = new NewsOfTheRealm(Rumours, HeardRumours, World, ShireMap);
        RoundGossip = new RoundGossip(TalkOfTheShire, OfficePatrons);
        ReputeBands = new ReputeBands(RetainingRules);
        OfficeOpenings = new OfficeOpenings(Offices, OfficePatrons, OfficeCatalogue, PetitionOffice);
        PlacesGoing = new PlacesGoing(
            OfficeOpenings, SeekIndenture, Affinity, FeudBaronies, ShireMap, Manors, PurchaseManor, StandingLadder, PatronageRules);
    }
}
