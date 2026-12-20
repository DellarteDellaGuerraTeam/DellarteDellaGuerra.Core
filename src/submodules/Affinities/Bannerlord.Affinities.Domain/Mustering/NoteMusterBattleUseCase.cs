using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Mustering.Port;

namespace Bannerlord.Affinities.Domain.Mustering;

/// <summary>
/// Writes down that called houses stood in a battle on the same side as their lord, won or lost,
/// so that at the muster's end they are not counted as men called out for nothing.
/// </summary>
public sealed class NoteMusterBattleUseCase
{
    private readonly IMusterRoll _musterRoll;

    public NoteMusterBattleUseCase(IMusterRoll musterRoll)
    {
        _musterRoll = musterRoll;
    }

    /// <summary>Takes the houses on one side of a battle; returns how many called houses were noted.</summary>
    public int Execute(IReadOnlyCollection<string> clanIdsOnSide)
    {
        int noted = 0;

        if (_musterRoll.IsEmpty)
        {
            return noted;
        }

        foreach (MusterCall musterCall in _musterRoll.All().Where(call => clanIdsOnSide.Contains(call.LordClanId)).ToList())
        {
            List<string> fought = musterCall.CalledClanIds
                .Where(clanId => clanIdsOnSide.Contains(clanId) && !musterCall.SawBattle(clanId))
                .ToList();

            if (fought.Count == 0)
            {
                continue;
            }

            _musterRoll.Save(musterCall.WithBattle(fought));
            noted += fought.Count;
        }

        return noted;
    }
}
