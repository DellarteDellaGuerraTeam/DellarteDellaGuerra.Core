using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Remembers a battle won by a lord and a house of his livery side by side. It is what a lord
/// looks back on when he thinks of dubbing an esquire of his affinity. Only a battle that a house
/// of the map lost is remembered: beating bandits makes no knight.
/// </summary>
public sealed class RecordSharedVictoriesUseCase
{
    private readonly Affinity _affinity;
    private readonly IVictoryRoll _victoryRoll;

    public RecordSharedVictoriesUseCase(Affinity affinity, IVictoryRoll victoryRoll)
    {
        _affinity = affinity;
        _victoryRoll = victoryRoll;
    }

    /// <summary>
    /// Takes the houses that fought on the winning side and those on the losing side. Returns how
    /// many victories were written down.
    /// </summary>
    public int Execute(IReadOnlyCollection<string> winnerClanIds, IReadOnlyCollection<string> loserClanIds, float day)
    {
        int recorded = 0;

        if (loserClanIds.Count == 0)
        {
            return recorded;
        }

        foreach (string clanId in winnerClanIds)
        {
            string? lordClanId = _affinity.LordOf(clanId);

            if (lordClanId is null || !winnerClanIds.Contains(lordClanId))
            {
                continue;
            }

            _victoryRoll.Save(new SharedVictory(clanId, lordClanId, day));
            recorded++;
        }

        return recorded;
    }
}
