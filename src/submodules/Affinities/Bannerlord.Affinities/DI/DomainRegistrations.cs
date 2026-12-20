using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Inheritance;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Standing.Port;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Domain.Talk.Port;
using Microsoft.Extensions.DependencyInjection;

namespace Bannerlord.Affinities.DI;

/// <summary>Registers the rules of the domain: the rule tables, the use cases and the accounts.</summary>
public sealed class DomainRegistrations
{
    public void AddTo(IServiceCollection services)
    {
        AddStandingAndService(services);
        AddRetainingAndPatronage(services);
        AddEstatesAndInheritance(services);
        AddOfficesAndJurisdiction(services);
        AddAccounts(services);
        AddTalk(services);
    }

    private void AddStandingAndService(IServiceCollection services)
    {
        services.AddSingleton(new StandingRules());
        services.AddSingleton<StandingLadder>();
        services.AddSingleton<DignityRoll>();
        services.AddSingleton<ArmsPrice>();
        services.AddSingleton<GrantArmsUseCase>();
        services.AddSingleton<DubKnightUseCase>();
        services.AddSingleton<DistraintUseCase>();
        services.AddSingleton<EnnobleUseCase>();
        services.AddSingleton<LapseBaronyUseCase>();
        services.AddSingleton<SeedStandingsUseCase>();

        services.AddSingleton(new ServiceRules());
        services.AddSingleton<DeedTariff>();
        services.AddSingleton<FavourBook>();
        services.AddSingleton<RecordDeedUseCase>();
        services.AddSingleton<RecordBattleDeedUseCase>();
        services.AddSingleton<EnlistUseCase>();
        services.AddSingleton<DischargeUseCase>();
        services.AddSingleton<EnlistmentRelease>();
        services.AddSingleton<TickEnlistmentUseCase>();
    }

    private void AddRetainingAndPatronage(IServiceCollection services)
    {
        services.AddSingleton(new RetainingRules());
        services.AddSingleton<Affinity>();
        services.AddSingleton<GoodLordship>();
        services.AddSingleton<Retinue>();
        services.AddSingleton<RetainerWillingness>();
        services.AddSingleton<SealIndentureUseCase>();
        services.AddSingleton<BreakIndentureUseCase>();
        services.AddSingleton<ReviewAffinitiesUseCase>();
        services.AddSingleton<ReRateFeesUseCase>();
        services.AddSingleton<RecordSharedVictoriesUseCase>();
        services.AddSingleton<DubRetainerUseCase>();
        services.AddSingleton<LordsDubUseCase>();
        services.AddSingleton<SeedAffinitiesUseCase>();
        services.AddSingleton<Suitors>();
        services.AddSingleton<LordsRetainUseCase>();
        services.AddSingleton<RetainSuitorUseCase>();
        services.AddSingleton<FeesDue>();
        services.AddSingleton<JudgeUnpaidFeesUseCase>();
        services.AddSingleton<FadeGoodLordshipUseCase>();

        services.AddSingleton(new PatronageRules());
        services.AddSingleton<SeekIndentureUseCase>();
        services.AddSingleton<PetitionManorUseCase>();
        services.AddSingleton<MakePromiseUseCase>();
        services.AddSingleton<PromiseBond>();
        services.AddSingleton<BaronyRealm>();
        services.AddSingleton<PromisedHouse>();
        services.AddSingleton<FeudBaronies>();
        services.AddSingleton<GiveWordUseCase>();
        services.AddSingleton<BreakWordUseCase>();
        services.AddSingleton<SettlePromisesUseCase>();
        services.AddSingleton<VoidStrandedPromisesUseCase>();
        services.AddSingleton<VoidForeignPromisesUseCase>();
        services.AddSingleton<VoidLapsedPromisesUseCase>();
        services.AddSingleton<PassOnPromisesUseCase>();
        services.AddSingleton<ConcludeFeudUseCase>();
    }

    private void AddEstatesAndInheritance(IServiceCollection services)
    {
        services.AddSingleton(new EstateRules());
        services.AddSingleton<ManorSurvey>();
        services.AddSingleton<EstateIncome>();
        services.AddSingleton<IEstateIncome>(provider => provider.GetRequiredService<EstateIncome>());
        services.AddSingleton<PurchaseManorUseCase>();
        services.AddSingleton<SellManorUseCase>();
        services.AddSingleton<ReviewManorsUseCase>();
        services.AddSingleton<TenantLevyUseCase>();
        services.AddSingleton<LordsBuyManorsUseCase>();

        services.AddSingleton(new InheritanceRules());
        services.AddSingleton<SuccessionUseCase>();
        services.AddSingleton<PassOnStandingUseCase>();
        services.AddSingleton<SueLiveryUseCase>();
        services.AddSingleton<ComeOfAgeUseCase>();
    }

    private void AddOfficesAndJurisdiction(IServiceCollection services)
    {
        services.AddSingleton<OfficeCatalogue>();
        services.AddSingleton<OfficePatrons>();
        services.AddSingleton<OfficeSurvey>();
        services.AddSingleton<OfficeRewards>();
        services.AddSingleton<SeeFeeRelief>();
        services.AddSingleton<SeesKeepOfficersUseCase>();
        services.AddSingleton<OfficeRegister>();
        services.AddSingleton<PetitionOfficeUseCase>();
        services.AddSingleton<ReviewOfficesUseCase>();
        services.AddSingleton<OfficeCandidates>();
        services.AddSingleton<FillVacanciesUseCase>();
        services.AddSingleton<GrantOfficeUseCase>();
        services.AddSingleton<TakeBackOfficeUseCase>();

        services.AddSingleton(new PowerRules());
        services.AddSingleton<ShireMap>();
        services.AddSingleton<RealmShires>();
        services.AddSingleton<FarmOwed>();
        services.AddSingleton<PlaceNames>();
        services.AddSingleton<RegionalPower>();
        services.AddSingleton<MakeOfferingUseCase>();
    }

    private void AddAccounts(IServiceCollection services)
    {
        services.AddSingleton<DailyRate>();
        services.AddSingleton<AccountBook>();
        services.AddSingleton<IAccountSource, EstateAccounts>();
        services.AddSingleton<IAccountSource, RetainingAccounts>();
        services.AddSingleton<IAccountSource, OfficeAccounts>();
        services.AddSingleton<IAccountSource, ShireFarm>();
        services.AddSingleton<CloseDayUseCase>();
    }

    private void AddTalk(IServiceCollection services)
    {
        services.AddSingleton(new RumourRules());
        services.AddSingleton<TalkOfTheShire>();
        services.AddSingleton<IRumourMill>(provider => provider.GetRequiredService<TalkOfTheShire>());
        services.AddSingleton<NewsOfTheRealm>();
        services.AddSingleton<RoundGossip>();
        services.AddSingleton<ReputeBands>();
        services.AddSingleton<OfficeOpenings>();
        services.AddSingleton<PlacesGoing>();
    }
}
