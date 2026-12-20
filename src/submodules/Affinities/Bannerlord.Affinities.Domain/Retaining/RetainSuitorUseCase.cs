using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

public enum RetainSuitorResult
{
    Retained,
    AlreadyYours,
    OtherRealm,
    Unfit,
    LiveryFull,
    Unwilling,
    CannotPay
}

/// <summary>
/// A lord retains a house that would take his fee. The house must be his suitor at that moment,
/// and he must be able to show it a season of its fee in gold. A house that serves another lord
/// leaves him first and gives back the offices that lord gave it, as it does when it changes
/// lords in the weekly round.
/// </summary>
public sealed class RetainSuitorUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly Suitors _suitors;
    private readonly SealIndentureUseCase _sealIndentureUseCase;
    private readonly OfficeRegister _officeRegister;
    private readonly FeesDue _feesDue;

    public RetainSuitorUseCase(
        IIndentureRepository indentureRepository,
        Suitors suitors,
        SealIndentureUseCase sealIndentureUseCase,
        OfficeRegister officeRegister,
        FeesDue feesDue)
    {
        _indentureRepository = indentureRepository;
        _suitors = suitors;
        _sealIndentureUseCase = sealIndentureUseCase;
        _officeRegister = officeRegister;
        _feesDue = feesDue;
    }

    public RetainSuitorResult Execute(string retainerClanId, string lordClanId, float day)
    {
        RetainSuitorResult? refusal = Refusal(retainerClanId, lordClanId);

        if (refusal is not null)
        {
            return refusal.Value;
        }

        Indenture? current = _indentureRepository.FindByRetainer(retainerClanId);

        if (current is not null)
        {
            _indentureRepository.Remove(retainerClanId);
            _officeRegister.VacateGiftsOf(retainerClanId, current.LordClanId);
        }

        _sealIndentureUseCase.Execute(retainerClanId, lordClanId, day);

        return RetainSuitorResult.Retained;
    }

    /// <summary>Why the lord could not retain the house now, or null when he could: the very checks of <see cref="Execute"/>.</summary>
    public RetainSuitorResult? Refusal(string retainerClanId, string lordClanId)
    {
        if (_indentureRepository.FindByRetainer(retainerClanId)?.LordClanId == lordClanId)
        {
            return RetainSuitorResult.AlreadyYours;
        }

        RetainSuitorResult? refusal = _suitors.Refusal(retainerClanId, lordClanId);

        if (refusal is not null)
        {
            return refusal.Value;
        }

        return _feesDue.CanShow(lordClanId, SeasonFeeOf(retainerClanId)) ? null : RetainSuitorResult.CannotPay;
    }

    /// <summary>The gold a lord must show before the house takes his fee: one season of it.</summary>
    public int SeasonFeeOf(string retainerClanId) =>
        _feesDue.ForASeason(_sealIndentureUseCase.AnnualFeeOf(retainerClanId));
}
