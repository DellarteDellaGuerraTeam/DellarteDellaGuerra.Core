using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// The weekly round in which every lord dubs the esquires of his livery who lately won a battle
/// at his side, so that the lesser houses rise over a campaign. The exempt house neither dubs nor
/// is dubbed here: the player dubs his own men by his own hand, and asks his lord for his own
/// knighthood.
/// </summary>
public sealed class LordsDubUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly DubRetainerUseCase _dubRetainerUseCase;

    public LordsDubUseCase(IIndentureRepository indentureRepository, DubRetainerUseCase dubRetainerUseCase)
    {
        _indentureRepository = indentureRepository;
        _dubRetainerUseCase = dubRetainerUseCase;
    }

    /// <summary>Returns the indentures of the houses whose heads were dubbed.</summary>
    public IReadOnlyList<Indenture> Execute(string? exemptClanId, float day)
    {
        var dubbed = new List<Indenture>();

        foreach (Indenture indenture in _indentureRepository.GetAll())
        {
            if (indenture.RetainerClanId == exemptClanId || indenture.LordClanId == exemptClanId)
            {
                continue;
            }

            DubRetainerResult result = _dubRetainerUseCase.Execute(indenture.LordClanId, indenture.RetainerClanId, day);

            if (result == DubRetainerResult.Dubbed)
            {
                dubbed.Add(indenture);
            }
        }

        return dubbed;
    }
}
