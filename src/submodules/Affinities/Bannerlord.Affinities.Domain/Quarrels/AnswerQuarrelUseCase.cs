using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Quarrels.Port;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// The player's answer to a quarrel that has come to him, by the part he has in it: a lord's
/// three ways with his man's quarrel, a holder's three with his own, a judge's three at court. A
/// choice that does not fit his part is refused; so is a quarrel that is over.
/// </summary>
public sealed class AnswerQuarrelUseCase
{
    private readonly IQuarrelRoll _quarrelRoll;
    private readonly HisMansQuarrelUseCase _hisMansQuarrelUseCase;
    private readonly HisHoldingQuarrelUseCase _hisHoldingQuarrelUseCase;
    private readonly CourtQuarrelUseCase _courtQuarrelUseCase;
    private readonly SettleByWeightUseCase _settleByWeightUseCase;

    public AnswerQuarrelUseCase(
        IQuarrelRoll quarrelRoll,
        HisMansQuarrelUseCase hisMansQuarrelUseCase,
        HisHoldingQuarrelUseCase hisHoldingQuarrelUseCase,
        CourtQuarrelUseCase courtQuarrelUseCase,
        SettleByWeightUseCase settleByWeightUseCase)
    {
        _quarrelRoll = quarrelRoll;
        _hisMansQuarrelUseCase = hisMansQuarrelUseCase;
        _hisHoldingQuarrelUseCase = hisHoldingQuarrelUseCase;
        _courtQuarrelUseCase = courtQuarrelUseCase;
        _settleByWeightUseCase = settleByWeightUseCase;
    }

    /// <summary>The choices the player has in the quarrel, with what each costs and what decides it.</summary>
    public IReadOnlyList<ChoiceStakes> Stakes(Quarrel quarrel, string playerClanId) =>
        quarrel.Part == QuarrelPart.HisMan ? _hisMansQuarrelUseCase.Stakes(quarrel, playerClanId) :
        quarrel.Part == QuarrelPart.HisHolding ? _hisHoldingQuarrelUseCase.Stakes(quarrel, playerClanId) :
        quarrel.Part == QuarrelPart.HisCourt ? _courtQuarrelUseCase.Stakes(quarrel, playerClanId) :
        new ChoiceStakes[0];

    public QuarrelOutcome Execute(int quarrelId, QuarrelChoice choice, string playerClanId, float day)
    {
        Quarrel? quarrel = _quarrelRoll.Find(quarrelId);

        if (quarrel is null)
        {
            return new QuarrelOutcome(null, Refusal: QuarrelRefusal.NotYourQuarrel);
        }

        return quarrel.Part switch
        {
            QuarrelPart.HisMan when choice == QuarrelChoice.Maintain => _hisMansQuarrelUseCase.Maintain(quarrel, playerClanId, day),
            QuarrelPart.HisMan when choice == QuarrelChoice.LoveDay => _hisMansQuarrelUseCase.LoveDay(quarrel, playerClanId, day),
            QuarrelPart.HisMan when choice == QuarrelChoice.LeaveToTheLaw => _hisMansQuarrelUseCase.LeaveToTheLaw(quarrel, playerClanId, day),
            QuarrelPart.HisHolding when choice == QuarrelChoice.AskLord => _hisHoldingQuarrelUseCase.AskLord(quarrel, playerClanId, day),
            QuarrelPart.HisHolding when choice == QuarrelChoice.Sue => _hisHoldingQuarrelUseCase.Sue(quarrel, playerClanId, day),
            QuarrelPart.HisHolding when choice == QuarrelChoice.LetItLie => _hisHoldingQuarrelUseCase.LetItLie(quarrel, playerClanId, day),
            QuarrelPart.HisCourt when choice == QuarrelChoice.ForFirst => _courtQuarrelUseCase.Judge(quarrel, true, playerClanId, day),
            QuarrelPart.HisCourt when choice == QuarrelChoice.ForSecond => _courtQuarrelUseCase.Judge(quarrel, false, playerClanId, day),
            QuarrelPart.HisCourt when choice == QuarrelChoice.LetTheLawRun => _courtQuarrelUseCase.LetTheLawRun(quarrel, playerClanId, day),
            _ => new QuarrelOutcome(null, Refusal: QuarrelRefusal.NotYourQuarrel)
        };
    }

    /// <summary>Settles any open quarrel now by the lords' weight, as its day would; null when there is no such quarrel.</summary>
    public QuarrelOutcome? SettleNow(int quarrelId, string? playerClanId, float day)
    {
        Quarrel? quarrel = _quarrelRoll.Find(quarrelId);

        return quarrel is null ? null : _settleByWeightUseCase.Execute(quarrel, playerClanId, day);
    }
}
