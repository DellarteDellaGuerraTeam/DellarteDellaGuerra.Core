using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Patronage;

/// <summary>
/// A private war is over. The lords who won it stand higher with the men who follow them and the
/// lords who lost it lower, and then the promises made on the war fall due. The judging comes
/// first, so a lord's victory counts towards whether he keeps his word.
/// </summary>
public sealed class ConcludeFeudUseCase
{
    private readonly GoodLordship _goodLordship;
    private readonly SettlePromisesUseCase _settlePromisesUseCase;

    public ConcludeFeudUseCase(GoodLordship goodLordship, SettlePromisesUseCase settlePromisesUseCase)
    {
        _goodLordship = goodLordship;
        _settlePromisesUseCase = settlePromisesUseCase;
    }

    /// <summary>
    /// Concludes the war for the houses that led each side. Both lists are empty for a white
    /// peace, which judges nobody and voids every promise. The exempt house is the one that keeps
    /// its own counsel over its promises. Returns the promises as settled.
    /// </summary>
    public IReadOnlyList<Promise> Execute(
        string warId,
        IReadOnlyCollection<string> winnerClanIds,
        IReadOnlyCollection<string> loserClanIds,
        float day,
        string? exemptClanId)
    {
        foreach (string clanId in winnerClanIds)
        {
            _goodLordship.Judge(clanId, LordshipEvent.WarWon);
        }

        foreach (string clanId in loserClanIds)
        {
            _goodLordship.Judge(clanId, LordshipEvent.WarLost);
        }

        return _settlePromisesUseCase.Execute(warId, winnerClanIds, day, exemptClanId, loserClanIds);
    }
}
