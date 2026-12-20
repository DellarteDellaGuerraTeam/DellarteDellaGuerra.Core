using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Registry;
using Microsoft.Extensions.DependencyInjection;

namespace Bannerlord.Affinities.DI;

/// <summary>
/// Registers "things come to you": the quarrels between neighbours (their rules, saved roll,
/// chance, words, round and talk), the messengers who bring quarrels, offers and suitors to the
/// player, and their consoles. The quarrels' roll is also what stops the rents and fees of a
/// disputed manor or office (<see cref="IContestedHoldings"/>).
/// </summary>
public sealed class QuarrelRegistrations
{
    public void AddTo(IServiceCollection services)
    {
        AddRules(services);
        AddPorts(services);
        AddWords(services);

        services.AddSingleton<QuarrelRoundCampaignBehavior>();
        services.AddSingleton<QuarrelTalkCampaignBehavior>();
        services.AddSingleton<MessengerCampaignBehavior>();
        services.AddSingleton<QuarrelConsole>();
        services.AddSingleton<MessengerConsole>();
        services.AddSingleton<WindowConsole>();
    }

    private void AddRules(IServiceCollection services)
    {
        services.AddSingleton(new QuarrelRules());
        services.AddSingleton<QuarrelBar>();
        services.AddSingleton<QuarrelNeighbours>();
        services.AddSingleton<QuarrelWeight>();
        services.AddSingleton<MessengerPost>();
        services.AddSingleton<WithheldIncome>();
        services.AddSingleton<HoldingAtLawWords>();
        services.AddSingleton<QuarrelEnding>();
        services.AddSingleton<BeginQuarrelUseCase>();
        services.AddSingleton<DrawQuarrelsUseCase>();
        services.AddSingleton<StageQuarrelUseCase>();
        services.AddSingleton<SettleByWeightUseCase>();
        services.AddSingleton<HisMansQuarrelUseCase>();
        services.AddSingleton<HisHoldingQuarrelUseCase>();
        services.AddSingleton<CourtQuarrelUseCase>();
        services.AddSingleton<AnswerQuarrelUseCase>();
        services.AddSingleton<QuarrelRoundUseCase>();
        services.AddSingleton<SuitorMessengerUseCase>();
    }

    private void AddPorts(IServiceCollection services)
    {
        services.AddSingleton<QuarrelRegistry>();
        services.AddSingleton<IQuarrelRoll>(provider => provider.GetRequiredService<QuarrelRegistry>());
        services.AddSingleton<IContestedHoldings>(provider => provider.GetRequiredService<QuarrelRegistry>());
        services.AddSingleton<ISavedState>(provider => provider.GetRequiredService<QuarrelRegistry>());
        services.AddSingleton<MessengerRegistry>();
        services.AddSingleton<IMessengerQueue>(provider => provider.GetRequiredService<MessengerRegistry>());
        services.AddSingleton<ISavedState>(provider => provider.GetRequiredService<MessengerRegistry>());

        services.AddSingleton<IQuarrelDraw, RandomQuarrelDraw>();
        services.AddSingleton<IRenownLoss, CampaignRenownLoss>();
        services.AddSingleton<MessengerMoment>();
    }

    private void AddWords(IServiceCollection services)
    {
        services.AddSingleton<QuarrelThingWords>();
        services.AddSingleton<QuarrelWords>();
        services.AddSingleton<QuarrelTidingWords>();
        services.AddSingleton<QuarrelTidings>();
        services.AddSingleton<QuarrelTalkWords>();
        services.AddSingleton<IMessengerMatter, QuarrelMessengers>();
        services.AddSingleton<IMessengerMatter, OfferMessengers>();
        services.AddSingleton<IMessengerMatter, SuitorMessengers>();
        services.AddSingleton<MessengerDesk>();
    }
}
