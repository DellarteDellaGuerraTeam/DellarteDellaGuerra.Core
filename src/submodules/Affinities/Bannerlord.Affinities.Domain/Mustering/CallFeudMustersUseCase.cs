using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Mustering;

/// <summary>
/// Each day every lord who leads a side of a private war and retains houses calls them out, unless
/// his men are out already or came home less than a fortnight ago. The player's house is left to
/// call its own men.
/// </summary>
public sealed class CallFeudMustersUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly CallMusterUseCase _callMusterUseCase;
    private readonly IMusterMemory _musterMemory;
    private readonly MusterRules _musterRules;

    public CallFeudMustersUseCase(
        IIndentureRepository indentureRepository,
        CallMusterUseCase callMusterUseCase,
        IMusterMemory musterMemory,
        MusterRules musterRules)
    {
        _indentureRepository = indentureRepository;
        _callMusterUseCase = callMusterUseCase;
        _musterMemory = musterMemory;
        _musterRules = musterRules;
    }

    public IReadOnlyList<MusterCall> Execute(string? playerClanId, float day)
    {
        var called = new List<MusterCall>();
        List<string> lordClanIds = _indentureRepository.GetAll().Select(indenture => indenture.LordClanId).Distinct().ToList();

        foreach (string lordClanId in lordClanIds)
        {
            float? lastEnded = _musterMemory.LastEnded(lordClanId);

            if (lordClanId == playerClanId || (lastEnded is not null && day - lastEnded.Value < _musterRules.FeudRecallDays))
            {
                continue;
            }

            MusterCall? musterCall = _callMusterUseCase.CallForFeud(lordClanId, playerClanId, day);

            if (musterCall is not null)
            {
                called.Add(musterCall);
            }
        }

        return called;
    }
}
