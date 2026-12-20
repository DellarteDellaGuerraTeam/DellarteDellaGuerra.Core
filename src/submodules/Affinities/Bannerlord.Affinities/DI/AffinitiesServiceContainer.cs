using System;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Talk.Port;
using Bannerlord.Affinities.GameModels;
using Bannerlord.Affinities.Ledger;
using Bannerlord.Affinities.Registry;
using Bannerlord.Affinities.Spi;
using Bannerlord.Affinities.UI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Bannerlord.Affinities.DI;

/// <summary>
/// Composition root of the module. The rules of the domain are registered by
/// <see cref="DomainRegistrations"/>; this class adds everything that touches the game.
/// </summary>
public sealed class AffinitiesServiceContainer
{
    public IServiceProvider Build()
    {
        var services = new ServiceCollection();
        services.AddSingleton(AffinitiesRuntimeServices.ExternalLoggerFactory ?? (ILoggerFactory)NullLoggerFactory.Instance);
        services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));

        new DomainRegistrations().AddTo(services);
        new PortRegistrations().AddTo(services);
        AddAffairs(services);
        AddLedger(services);
        AddBehaviours(services);
        new SeenRegistrations().AddTo(services);
        new DutyRegistrations().AddTo(services);
        new MusterRegistrations().AddTo(services);
        new QuarrelRegistrations().AddTo(services);

        return services.BuildServiceProvider();
    }

    private void AddAffairs(IServiceCollection services)
    {
        services.AddSingleton<Names>();
        services.AddSingleton<ICalendar>(provider => provider.GetRequiredService<Names>());
        services.AddSingleton<Pronouns>();
        services.AddSingleton<Notifier>();
        services.AddSingleton<PeerageHerald>();
        services.AddSingleton<ISavedState>(provider => provider.GetRequiredService<PeerageHerald>());
        services.AddSingleton<DistraintSummons>();
        services.AddSingleton<ISavedState>(provider => provider.GetRequiredService<DistraintSummons>());
        services.AddSingleton<DistraintPrompt>();
        services.AddSingleton<DistraintOfficers>();
        services.AddSingleton<LadderAffairs>();
        services.AddSingleton<ServiceAffairs>();
        services.AddSingleton<PatronageAffairs>();
        services.AddSingleton<PromiseRequestAffairs>();
        services.AddSingleton<LordRequests>();
        services.AddSingleton<LordAnswers>();
        services.AddSingleton<PatronOffers>();
        services.AddSingleton<LordshipAffairs>();
        services.AddSingleton<GoodLordshipAffairs>();
        services.AddSingleton<PromiseAffairs>();
        services.AddSingleton<DubbingAffairs>();
        services.AddSingleton<PromiseTidings>();
        services.AddSingleton<ReviewTidings>();
        services.AddSingleton<FeeWords>();
        services.AddSingleton<RetainersKeptWords>();
        services.AddSingleton<EstateAffairs>();
        services.AddSingleton<OfficeAffairs>();
        services.AddSingleton<OfficeTidings>();
        services.AddSingleton<GiftTidings>();
        services.AddSingleton<SuccessionTidings>();
        services.AddSingleton<SuitorTidings>();
        services.AddSingleton<OfficesGivenBack>();
        AddTalk(services);
    }

    private void AddTalk(IServiceCollection services)
    {
        services.AddSingleton<IRumourMill, CarefulRumourMill>();
        services.AddSingleton<AddressWords>();
        services.AddSingleton<TalkAddress>();
        services.AddSingleton<OfficePlaceWords>();
        services.AddSingleton<RumourWords>();
        services.AddSingleton<TalkNews>();
        services.AddSingleton<HouseWords>();
        services.AddSingleton<HouseFactsReader>();
        services.AddSingleton<LordshipWords>();
        services.AddSingleton<ShireWords>();
        services.AddSingleton<ShireFactsReader>();
        services.AddSingleton<OpeningWords>();
        services.AddSingleton<LandWords>();
        services.AddSingleton<LandFactsReader>();
        services.AddSingleton<ServiceWords>();
        services.AddSingleton<HouseQuestion>();
        services.AddSingleton<MannerQuestion>();
        services.AddSingleton<ShireQuestion>();
        services.AddSingleton<PlacesQuestion>();
        services.AddSingleton<NewsQuestion>();
        services.AddSingleton<OwnLordQuestion>();
        services.AddSingleton<OwnManQuestion>();
        services.AddSingleton<LordTalkQuestions>();
        services.AddSingleton<TalkPartner>();
        services.AddSingleton<NotableTalkAnswers>();
        services.AddSingleton<TalkConsole>();
        services.AddSingleton<ShireTalkCampaignBehavior>();
    }

    private void AddLedger(IServiceCollection services)
    {
        services.AddSingleton<Whereabouts>();
        services.AddSingleton<OfficesInGiftSection>();
        services.AddSingleton<ShireShown>();
        services.AddSingleton<DegreeShown>();
        services.AddSingleton<NextRewardWords>();
        services.AddSingleton<FeeDueNote>();
        services.AddSingleton<RealmShiresSection>();
        services.AddSingleton<BaronyPromisesSection>();
        services.AddSingleton<DubbingSection>();
        services.AddSingleton<DeedWords>();
        services.AddSingleton<FavourHistorySection>();
        services.AddSingleton<DistraintRows>();
        services.AddSingleton<ShireFarmWords>();
        services.AddSingleton<ShireFarmSection>();
        services.AddSingleton<ILedgerPage, StandingPage>();
        services.AddSingleton<ILedgerPage, ServicePage>();
        services.AddSingleton<ILedgerPage, EstatesPage>();
        services.AddSingleton<ILedgerPage, OfficesPage>();
        services.AddSingleton<ILedgerPage, AffinityPage>();
        services.AddSingleton<ILedgerPage, ShiresPage>();
        services.AddSingleton<LedgerOpener>();
        services.AddSingleton<LedgerHotKey>();

        services.AddSingleton<KnownIds>();
        services.AddSingleton<LedgerConsole>();
        services.AddSingleton<FixtureConsole>();
        services.AddSingleton<FavourConsole>();
        services.AddSingleton<SurveyConsole>();
        services.AddSingleton<LordConsole>();
        services.AddSingleton<HouseConsole>();
        services.AddSingleton<FieldConsole>();
        services.AddSingleton<ServiceConsole>();
    }

    private void AddBehaviours(IServiceCollection services)
    {
        services.AddSingleton<Muster>();
        services.AddSingleton<ISavedState>(provider => provider.GetRequiredService<Muster>());

        services.AddSingleton<BattleRoll>();
        services.AddSingleton<BattleHouses>();
        services.AddSingleton<FieldOfBattle>();
        services.AddSingleton<SavedStateCampaignBehavior>();
        services.AddSingleton<EstateRoundCampaignBehavior>();
        services.AddSingleton<OfficeRoundCampaignBehavior>();
        services.AddSingleton<AffinityRoundCampaignBehavior>();
        services.AddSingleton<LadderCampaignBehavior>();
        services.AddSingleton<DeedsCampaignBehavior>();
        services.AddSingleton<GoodLordshipCampaignBehavior>();
        services.AddSingleton<SuccessionCampaignBehavior>();
        services.AddSingleton<PromiseRoundCampaignBehavior>();
        services.AddSingleton<AccountsCampaignBehavior>();
        services.AddSingleton<LedgerAccessCampaignBehavior>();
        services.AddSingleton<SettlementAffairsCampaignBehavior>();
        services.AddSingleton<LordTalkCampaignBehavior>();

        services.AddSingleton<AffinitiesClanFinanceModel>();
        services.AddSingleton<AffinitiesPartySizeLimitModel>();
    }
}
