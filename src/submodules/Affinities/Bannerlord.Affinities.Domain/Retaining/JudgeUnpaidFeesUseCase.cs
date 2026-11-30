using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Retainers look to be paid. Once a week every lord who retains a house is asked for a week of
/// all his fees, and one who cannot show it is thought the worse of. No gold moves here: the fees
/// are drawn in the daily accounts. A name that sinks low enough loses him his retainers at the
/// review.
/// </summary>
public sealed class JudgeUnpaidFeesUseCase
{
    private readonly IIndentureRepository _indentureRepository;
    private readonly FeesDue _feesDue;
    private readonly GoodLordship _goodLordship;

    public JudgeUnpaidFeesUseCase(IIndentureRepository indentureRepository, FeesDue feesDue, GoodLordship goodLordship)
    {
        _indentureRepository = indentureRepository;
        _feesDue = feesDue;
        _goodLordship = goodLordship;
    }

    /// <summary>Returns the lords judged for fees unpaid.</summary>
    public IReadOnlyList<string> Execute()
    {
        var judged = new List<string>();

        foreach (string lordClanId in _indentureRepository.GetAll().Select(indenture => indenture.LordClanId).Distinct())
        {
            if (_feesDue.CanShow(lordClanId, _feesDue.ForAWeek(lordClanId)))
            {
                continue;
            }

            _goodLordship.Judge(lordClanId, LordshipEvent.FeesUnpaid);
            judged.Add(lordClanId);
        }

        return judged;
    }
}
