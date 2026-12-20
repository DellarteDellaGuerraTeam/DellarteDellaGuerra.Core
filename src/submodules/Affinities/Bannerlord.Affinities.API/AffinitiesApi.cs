using System;
using System.Collections.Generic;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Domain.Standing.Port;
using Bannerlord.Affinities.Domain.Talk;
using Bannerlord.Affinities.Registry;
using Bannerlord.Affinities.Spi;

namespace Bannerlord.Affinities.Api;

/// <summary>
/// The API over the module's live services. They are looked up on each call, because a host
/// usually creates the API before the module has built its container.
/// </summary>
public sealed class AffinitiesApi : IAffinitiesApi
{
    private readonly Func<IServiceProvider?> _services;

    public AffinitiesApi(Func<IServiceProvider?> services)
    {
        _services = services;
    }

    public event Action<string, Dignity, Dignity> RankChanged
    {
        add => Service<StandingHerald>().RankChanged += value;
        remove => Service<StandingHerald>().RankChanged -= value;
    }

    public void SetShires(IShireProvider shireProvider) => Service<HostShires>().Set(shireProvider);

    public void SetPeerage(IPeerage peerage) => Service<HostPeerage>().Set(peerage);

    public void SetLesserGentry(ILesserGentry lesserGentry) => Service<HostLesserGentry>().Set(lesserGentry);

    public void SetOverlords(IOverlords overlords) => Service<HostOverlords>().Set(overlords);

    public void SetBaronies(IBaronies baronies) => Service<HostBaronies>().Set(baronies);

    public void SetFeuds(IFeuds feuds) => Service<HostBaronies>().Set(feuds);

    public void SetPrivateHostilities(Func<string, string, bool> areEnemies) =>
        Service<HostPrivateHostilities>().Set(areEnemies);

    public void SetChurchLands(Func<string, bool> isChurchLand) => Service<HostChurchLands>().Set(isChurchLand);

    public string? GetLordOf(string clanId) => Service<Affinity>().LordOf(clanId);

    public long AffinityRevision => Service<IndentureRegistry>().Revision;

    public IReadOnlyList<string> GetRetainersOf(string clanId) => Service<Affinity>().RetainersOf(clanId);

    public Dignity GetDegreeOf(string clanId) => Service<DignityRoll>().Of(clanId);

    public string? GetDominantHouseOf(string shireId)
    {
        Shire? shire = Service<ShireMap>().Find(shireId);

        return shire is null ? null : Service<RegionalPower>().Assess(shire).DominantClanId;
    }

    public void NotifyWarEnded(
        string warId, IReadOnlyCollection<string> winnerClanIds, IReadOnlyCollection<string> loserClanIds)
    {
        CampaignLookup campaignLookup = Service<CampaignLookup>();
        IReadOnlyList<Promise> settled = Service<ConcludeFeudUseCase>().Execute(
            warId, winnerClanIds, loserClanIds, campaignLookup.Today, campaignLookup.PlayerClanId);

        Service<PromiseTidings>().Tell(settled, winnerClanIds);
        Service<RoundGossip>().OfPromisesSettled(settled, campaignLookup.Today);
    }

    private TService Service<TService>() where TService : class
    {
        IServiceProvider services = _services()
            ?? throw new InvalidOperationException("Bannerlord.Affinities has not loaded yet.");

        return (TService)services.GetService(typeof(TService))!;
    }
}
