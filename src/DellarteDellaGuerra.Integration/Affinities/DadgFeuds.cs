using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.PrivateWars.Api;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>The private wars a house is leading, lowest war id first, and the house it leads each against.</summary>
public sealed class DadgFeuds : IFeuds
{
    private readonly IPrivateWarsApi _privateWarsApi;

    public DadgFeuds(IPrivateWarsApi privateWarsApi)
    {
        _privateWarsApi = privateWarsApi;
    }

    public bool IsWaged(string warId) =>
        _privateWarsApi.GetAllWars().Any(war => war.Id == warId && war.Status == PrivateWarStatus.Active);

    public IReadOnlyList<Feud> FeudsOf(string clanId) =>
        _privateWarsApi.GetWarsByClan(clanId)
            .Where(each => each.Status == PrivateWarStatus.Active
                           && (each.AttackerClanId == clanId || each.DefenderClanId == clanId))
            .OrderBy(each => each.Id, StringComparer.Ordinal)
            .Select(war => new Feud(war.Id, war.AttackerClanId == clanId ? war.DefenderClanId : war.AttackerClanId))
            .ToList();
}
