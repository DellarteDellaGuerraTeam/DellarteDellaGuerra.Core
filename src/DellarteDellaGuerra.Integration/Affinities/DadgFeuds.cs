using System;
using System.Linq;
using Bannerlord.Affinities.Domain.Patronage.Port;
using Bannerlord.PrivateWars.Api;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>The private war a house is leading, if any, and the house it leads it against.</summary>
public sealed class DadgFeuds : IFeuds
{
    private readonly IPrivateWarsApi _privateWarsApi;

    public DadgFeuds(IPrivateWarsApi privateWarsApi)
    {
        _privateWarsApi = privateWarsApi;
    }

    public bool IsWaged(string warId) =>
        _privateWarsApi.GetAllWars().Any(war => war.Id == warId && war.Status == PrivateWarStatus.Active);

    public Feud? FeudOf(string clanId)
    {
        PrivateWarInfo? war = _privateWarsApi.GetWarsByClan(clanId)
            .Where(each => each.Status == PrivateWarStatus.Active
                           && (each.AttackerClanId == clanId || each.DefenderClanId == clanId))
            .OrderBy(each => each.Id, StringComparer.Ordinal)
            .FirstOrDefault();

        if (war is null)
        {
            return null;
        }

        return new Feud(war.Id, war.AttackerClanId == clanId ? war.DefenderClanId : war.AttackerClanId);
    }
}
