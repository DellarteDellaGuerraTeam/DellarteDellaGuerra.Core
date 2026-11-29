using System;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Estates.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// The private army a house can keep beyond what the realm allows it: men who follow its degree,
/// tenants off its manors, and the companies of the houses it retains.
/// </summary>
public sealed class Retinue
{
    private const int MenPerManor = 2;
    private const int MostMenFromManors = 20;
    private const int MenPerRetainerHouse = 5;
    private const int MostMenFromRetainers = 30;

    private readonly DignityRoll _dignityRoll;
    private readonly IManorRepository _manorRepository;
    private readonly Affinity _affinity;

    public Retinue(DignityRoll dignityRoll, IManorRepository manorRepository, Affinity affinity)
    {
        _dignityRoll = dignityRoll;
        _manorRepository = manorRepository;
        _affinity = affinity;
    }

    public int MenForDegree(Dignity degree) =>
        degree >= Dignity.Baron ? 30 :
        degree == Dignity.Knight ? 20 :
        degree == Dignity.Esquire ? 10 :
        degree == Dignity.Gentleman ? 5 :
        0;

    public int MenForDegreeOf(string clanId) => MenForDegree(_dignityRoll.Of(clanId));

    public int MenFromManors(string clanId) =>
        Math.Min(MostMenFromManors, _manorRepository.HeldBy(clanId).Count * MenPerManor);

    public int MenFromRetainers(string clanId) =>
        Math.Min(MostMenFromRetainers, _affinity.RetainerCountOf(clanId) * MenPerRetainerHouse);

    public int MenOf(string clanId) =>
        MenForDegreeOf(clanId) + MenFromManors(clanId) + MenFromRetainers(clanId);
}
