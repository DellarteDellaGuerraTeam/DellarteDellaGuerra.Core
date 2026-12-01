namespace Bannerlord.Affinities.Domain.Common.Port;

/// <summary>Whether a hero is alive.</summary>
public interface ILivingHeroes
{
    bool IsAlive(string heroId);
}
