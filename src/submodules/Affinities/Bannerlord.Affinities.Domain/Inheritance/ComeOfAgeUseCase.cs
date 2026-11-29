using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Estates.Port;

namespace Bannerlord.Affinities.Domain.Inheritance;

/// <summary>
/// A ward comes of age: the wardship of his manors ends, and he may now sue out livery of them.
/// </summary>
public sealed class ComeOfAgeUseCase
{
    private readonly IManorRepository _manorRepository;
    private readonly InheritanceRules _inheritanceRules;

    public ComeOfAgeUseCase(IManorRepository manorRepository, InheritanceRules inheritanceRules)
    {
        _manorRepository = manorRepository;
        _inheritanceRules = inheritanceRules;
    }

    /// <summary>Returns how many manors left wardship.</summary>
    public int Execute(string clanId, float headAge)
    {
        if (headAge < _inheritanceRules.AgeOfMajority)
        {
            return 0;
        }

        int released = 0;

        foreach (Manor manor in _manorRepository.HeldBy(clanId))
        {
            if (manor.Status != ManorStatus.InWardship)
            {
                continue;
            }

            _manorRepository.Save(manor with { Status = ManorStatus.InLivery });
            released++;
        }

        return released;
    }
}
