using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Service;

/// <summary>
/// Writes down a fight the hero fought on a lord's side. Won, it is a battle only when a house of
/// the map was beaten. Won against bandits alone it is a skirmish: the lord's favour is the same,
/// but a skirmish opens no knighthood. Lost, it is a battle lost whoever the enemy was.
/// </summary>
public sealed class RecordBattleDeedUseCase
{
    private readonly RecordDeedUseCase _recordDeedUseCase;

    public RecordBattleDeedUseCase(RecordDeedUseCase recordDeedUseCase)
    {
        _recordDeedUseCase = recordDeedUseCase;
    }

    /// <summary>Takes the houses that fought on the other side. Returns the hero's favour with the lord after the deed.</summary>
    public int Execute(
        string heroId, string lordClanId, bool won, IReadOnlyCollection<string> enemyClanIds, float day)
    {
        DeedKind kind =
            !won ? DeedKind.BattleLost :
            enemyClanIds.Count > 0 ? DeedKind.BattleWon :
            DeedKind.SkirmishWon;

        return _recordDeedUseCase.Execute(heroId, lordClanId, kind, day);
    }
}
