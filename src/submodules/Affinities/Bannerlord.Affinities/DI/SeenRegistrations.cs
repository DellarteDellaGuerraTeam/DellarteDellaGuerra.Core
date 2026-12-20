using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Seen;
using Bannerlord.Affinities.UI;
using Microsoft.Extensions.DependencyInjection;

namespace Bannerlord.Affinities.DI;

/// <summary>
/// Registers what the map shows of the affinities: the hovers over parties and settlements, the
/// encyclopedia lines, and "Ask who holds office here" in a settlement.
/// </summary>
public sealed class SeenRegistrations
{
    public void AddTo(IServiceCollection services)
    {
        services.AddSingleton<ReputeBands>();
        services.AddSingleton<QuietFault>();
        services.AddSingleton<HouseFactsReader>();
        services.AddSingleton<OfficeHeldReader>();
        services.AddSingleton<SeatFactsReader>();
        services.AddSingleton<IPetitionCheck, PlayerPetitions>();
        services.AddSingleton<WhoHoldsFactsReader>();
        services.AddSingleton<PartyLinesWords>();
        services.AddSingleton<SeatLinesWords>();
        services.AddSingleton<HouseRecordWords>();
        services.AddSingleton<WhoHoldsWords>();
        services.AddSingleton<SeenLines>();

        services.AddSingleton<MapTooltipLines>();
        services.AddSingleton<MapHoverCampaignBehavior>();
        services.AddSingleton<WhoHoldsOfficeCampaignBehavior>();
        services.AddSingleton<SeenConsole>();
    }
}
