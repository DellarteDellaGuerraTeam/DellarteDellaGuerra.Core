using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Retaining.Port;
using Bannerlord.Affinities.Domain.Standing;

namespace Bannerlord.Affinities.Domain.Retaining;

public enum IndentureResult
{
    Sealed,
    SameHouse,
    AlreadyRetained,
    NotGentle,
    LordNotGreater,
    WouldLoop,
    Hostile
}

/// <summary>
/// A lord retains a lesser house by indenture. The retainer must be gentle, the lord must outrank
/// him, and nobody can end up serving his own retainer.
/// </summary>
public sealed class SealIndentureUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly IHostilities _hostilities;
    private readonly DignityRoll _dignityRoll;
    private readonly Affinity _affinity;
    private readonly RetainingRules _retainingRules;

    public SealIndentureUseCase(
        IIndentureRepository indentureRepository,
        IHostilities hostilities,
        DignityRoll dignityRoll,
        Affinity affinity,
        RetainingRules retainingRules)
    {
        _indentureRepository = indentureRepository;
        _hostilities = hostilities;
        _dignityRoll = dignityRoll;
        _affinity = affinity;
        _retainingRules = retainingRules;
    }

    public IndentureResult Execute(string retainerClanId, string lordClanId, float day)
    {
        IndentureResult? refusal = Refusal(retainerClanId, lordClanId);

        if (refusal is not null)
        {
            return refusal.Value;
        }

        _indentureRepository.Save(new Indenture(retainerClanId, lordClanId, AnnualFeeOf(retainerClanId), day));

        return IndentureResult.Sealed;
    }

    /// <summary>The yearly fee the house is retained for. It goes by the house's own degree.</summary>
    public int AnnualFeeOf(string retainerClanId) =>
        _retainingRules.AnnualFeeFor(_dignityRoll.Of(retainerClanId));

    /// <summary>Why the indenture cannot be sealed, or null when it can.</summary>
    public IndentureResult? Refusal(string retainerClanId, string lordClanId)
    {
        if (retainerClanId != lordClanId && _indentureRepository.FindByRetainer(retainerClanId) is not null)
        {
            return IndentureResult.AlreadyRetained;
        }

        return Unfitness(retainerClanId, lordClanId);
    }

    /// <summary>
    /// Why the lord could never retain the house, whoever it serves today, or null when he could.
    /// </summary>
    public IndentureResult? Unfitness(string retainerClanId, string lordClanId)
    {
        if (retainerClanId == lordClanId)
        {
            return IndentureResult.SameHouse;
        }

        Dignity retainerRank = _dignityRoll.Of(retainerClanId);

        if (retainerRank < Dignity.Gentleman)
        {
            return IndentureResult.NotGentle;
        }

        if (_dignityRoll.Of(lordClanId) <= retainerRank)
        {
            return IndentureResult.LordNotGreater;
        }

        if (_affinity.Follows(lordClanId, retainerClanId))
        {
            return IndentureResult.WouldLoop;
        }

        if (_hostilities.AreHostile(retainerClanId, lordClanId))
        {
            return IndentureResult.Hostile;
        }

        return null;
    }
}
