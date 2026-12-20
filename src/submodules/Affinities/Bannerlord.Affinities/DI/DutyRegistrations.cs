using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.Cheats;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices.Port;
using Bannerlord.Affinities.Ledger;
using Bannerlord.Affinities.Registry;
using Microsoft.Extensions.DependencyInjection;

namespace Bannerlord.Affinities.DI;

/// <summary>
/// Registers the duties of the player's offices: their rules, their saved state, the game they
/// touch (sieges and raids, the party's food and men, bands abroad, building works, relations,
/// chance), their words, the round, the
/// settlement menu, the Offices page rows and the console.
/// </summary>
public sealed class DutyRegistrations
{
    public void AddTo(IServiceCollection services)
    {
        AddRules(services);
        AddPorts(services);
        AddWords(services);

        services.AddSingleton<DutyRows>();
        services.AddSingleton<DutyMenuPlaces>();
        services.AddSingleton<SettlementMenuRefresh>();
        services.AddSingleton<DutyRoundCampaignBehavior>();
        services.AddSingleton<DutyMenuCampaignBehavior>();
        services.AddSingleton<DutyConsole>();
    }

    private void AddRules(IServiceCollection services)
    {
        services.AddSingleton(new DutyRules());
        services.AddSingleton<DutyPlans>();
        services.AddSingleton<DutyPlaces>();
        services.AddSingleton<CourtCases>();
        services.AddSingleton<DutyGround>();
        services.AddSingleton<DutyDischarge>();
        services.AddSingleton<CorruptionHabit>();
        services.AddSingleton<IVacancyWatch, DutiesEndWithOffice>();
        services.AddSingleton<LayDutyUseCase>();
        services.AddSingleton<DutyRoundUseCase>();
        services.AddSingleton<JudgeCaseUseCase>();
        services.AddSingleton<DutyOptions>();
        services.AddSingleton<DutyFolk>();
        services.AddSingleton<DutyConsequences>();
        services.AddSingleton<DoDutyUseCase>();
        services.AddSingleton<NeglectedOffices>();
    }

    private void AddPorts(IServiceCollection services)
    {
        services.AddSingleton<DutyRegistry>();
        services.AddSingleton<IDutyRepository>(provider => provider.GetRequiredService<DutyRegistry>());
        services.AddSingleton<ISavedState>(provider => provider.GetRequiredService<DutyRegistry>());
        services.AddSingleton<JudgementRoll>();
        services.AddSingleton<IJudgementRoll>(provider => provider.GetRequiredService<JudgementRoll>());
        services.AddSingleton<ISavedState>(provider => provider.GetRequiredService<JudgementRoll>());

        services.AddSingleton<PetitionBarRegistry>();
        services.AddSingleton<IPetitionBars>(provider => provider.GetRequiredService<PetitionBarRegistry>());
        services.AddSingleton<ISavedState>(provider => provider.GetRequiredService<PetitionBarRegistry>());

        services.AddSingleton<IDutyDraw, RandomDutyDraw>();
        services.AddSingleton<ISieges, CampaignSieges>();
        services.AddSingleton<IProvisions, CampaignProvisions>();
        services.AddSingleton<IOutlawsAbroad, CampaignOutlaws>();
        services.AddSingleton<ISettlementWorks, CampaignWorks>();
        services.AddSingleton<IRegard, CampaignRegard>();
        services.AddSingleton<IPlaceNotables, CampaignPlaceNotables>();
    }

    private void AddWords(IServiceCollection services)
    {
        services.AddSingleton<DutyWords>();
        services.AddSingleton<CaseWords>();
        services.AddSingleton<DutyDoneWords>();
        services.AddSingleton<DutyChoiceWords>();
        services.AddSingleton<DutyTidingWords>();
        services.AddSingleton<DutyAffairs>();
        services.AddSingleton<DutyTidings>();
    }
}
