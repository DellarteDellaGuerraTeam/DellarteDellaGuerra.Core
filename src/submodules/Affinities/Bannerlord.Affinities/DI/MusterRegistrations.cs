using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Domain.Mustering;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Registry;
using Microsoft.Extensions.DependencyInjection;

namespace Bannerlord.Affinities.DI;

/// <summary>
/// Registers the muster: a lord calls out his affinity, his men ride to him, and the player
/// answers a summons or calls out his own. The talk of the shire hears of every muster called,
/// through <see cref="MusterGossip"/>.
/// </summary>
public sealed class MusterRegistrations
{
    public void AddTo(IServiceCollection services)
    {
        services.AddSingleton(new MusterRules());
        services.AddSingleton<MusterRoll>();
        services.AddSingleton<IMusterRoll>(provider => provider.GetRequiredService<MusterRoll>());
        services.AddSingleton<IMusterMemory>(provider => provider.GetRequiredService<MusterRoll>());
        services.AddSingleton<ISavedState>(provider => provider.GetRequiredService<MusterRoll>());
        services.AddSingleton<IMusterRumours, MusterGossip>();

        services.AddSingleton<ISummonsReach, CampaignSummonsReach>();

        services.AddSingleton<MusterOver>();
        services.AddSingleton<CallMusterUseCase>();
        services.AddSingleton<CallFeudMustersUseCase>();
        services.AddSingleton<EndMusterUseCase>();
        services.AddSingleton<AnswerSummonsUseCase>();
        services.AddSingleton<NoteMusterBattleUseCase>();
        services.AddSingleton<NoteMusterRiderUseCase>();
        services.AddSingleton<MusterRide>();
        services.AddSingleton<MusterEscorts>();
        services.AddSingleton<EscortSighting>();

        services.AddSingleton<MusterWords>();
        services.AddSingleton<MusterAffairs>();
        services.AddSingleton<MusterTidings>();
        services.AddSingleton<MusterField>();
        services.AddSingleton<RideFactsReader>();
        services.AddSingleton<MusterEscortOrders>();
        services.AddSingleton<MusterEscortRound>();

        services.AddSingleton<MusterRoundCampaignBehavior>();
        services.AddSingleton<MusterRideCampaignBehavior>();
        services.AddSingleton<MusterTalkCampaignBehavior>();
        services.AddSingleton<MusterMenuCampaignBehavior>();
        services.AddSingleton<MusterPartyReport>();
        services.AddSingleton<MusterConsole>();
    }
}
