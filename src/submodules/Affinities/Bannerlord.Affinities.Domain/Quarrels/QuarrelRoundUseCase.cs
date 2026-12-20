using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>
/// The daily round of quarrels. A quarrel whose houses could no longer begin one (one is gone,
/// they are at war, no longer of one realm, or now wear one lord's livery or one is the other's
/// lord) is dropped with nobody the winner, and what was withheld from the player's holding is paid
/// back. A quarrel between
/// other houses is settled by the weight of their lords on its day. One before the player's court
/// waits for his judgement, and goes back to the lords' weight when he no longer holds the place.
/// One that touches the player and is still unanswered when its days are out is ended as if he had
/// left it alone: his man goes to law without him, or he lets the matter lie. Last, the seasons
/// another house kept the player's lost holdings for come to an end, and the messengers whose
/// matter has lapsed go.
/// </summary>
public sealed class QuarrelRoundUseCase
{
    private readonly IQuarrelRoll _quarrelRoll;
    private readonly QuarrelBar _quarrelBar;
    private readonly Affinity _affinity;
    private readonly BeginQuarrelUseCase _beginQuarrelUseCase;
    private readonly SettleByWeightUseCase _settleByWeightUseCase;
    private readonly HisMansQuarrelUseCase _hisMansQuarrelUseCase;
    private readonly HisHoldingQuarrelUseCase _hisHoldingQuarrelUseCase;
    private readonly QuarrelEnding _quarrelEnding;
    private readonly MessengerPost _messengerPost;
    private readonly WithheldIncome _withheldIncome;

    public QuarrelRoundUseCase(
        IQuarrelRoll quarrelRoll,
        QuarrelBar quarrelBar,
        Affinity affinity,
        BeginQuarrelUseCase beginQuarrelUseCase,
        SettleByWeightUseCase settleByWeightUseCase,
        HisMansQuarrelUseCase hisMansQuarrelUseCase,
        HisHoldingQuarrelUseCase hisHoldingQuarrelUseCase,
        QuarrelEnding quarrelEnding,
        MessengerPost messengerPost,
        WithheldIncome withheldIncome)
    {
        _quarrelRoll = quarrelRoll;
        _quarrelBar = quarrelBar;
        _affinity = affinity;
        _beginQuarrelUseCase = beginQuarrelUseCase;
        _settleByWeightUseCase = settleByWeightUseCase;
        _hisMansQuarrelUseCase = hisMansQuarrelUseCase;
        _hisHoldingQuarrelUseCase = hisHoldingQuarrelUseCase;
        _quarrelEnding = quarrelEnding;
        _messengerPost = messengerPost;
        _withheldIncome = withheldIncome;
    }

    public IReadOnlyList<QuarrelOutcome> Execute(string? playerClanId, float day)
    {
        var outcomes = new List<QuarrelOutcome>();

        foreach (Quarrel open in _quarrelRoll.All().OrderBy(quarrel => quarrel.Id).ToList())
        {
            Quarrel quarrel = Reconsidered(open, playerClanId);
            QuarrelOutcome? outcome = Settled(quarrel, playerClanId, day);

            if (outcome is not null)
            {
                outcomes.Add(outcome);
            }
        }

        _withheldIncome.EndSeasons(day);
        _messengerPost.LetLapse(day);

        return outcomes;
    }

    private QuarrelOutcome? Settled(Quarrel quarrel, string? playerClanId, float day)
    {
        if (!_quarrelBar.MayQuarrel(quarrel.FirstHouseId, quarrel.SecondHouseId) || HolderLost(quarrel, playerClanId))
        {
            return new QuarrelOutcome(_quarrelEnding.Dropped(quarrel, day));
        }

        if (day >= quarrel.LapseDay && quarrel.Part == QuarrelPart.HisMan)
        {
            return _hisMansQuarrelUseCase.LeaveToTheLaw(quarrel, playerClanId!, day);
        }

        if (day >= quarrel.LapseDay && quarrel.Part == QuarrelPart.HisHolding)
        {
            return _hisHoldingQuarrelUseCase.LetItLie(quarrel, playerClanId!, day);
        }

        bool due = quarrel.Part == QuarrelPart.None ? day >= quarrel.SettleDay : day >= quarrel.LapseDay;

        return due ? _settleByWeightUseCase.Execute(quarrel, playerClanId, day) : null;
    }

    // A quarrel whose part has changed: the player's man left his livery, or the player left the bench.
    private Quarrel Reconsidered(Quarrel quarrel, string? playerClanId)
    {
        bool stillHisMan = playerClanId is not null && _affinity.LordOf(quarrel.FirstHouseId) == playerClanId;
        bool stillJudges = playerClanId is not null && _beginQuarrelUseCase.JudgesIn(quarrel.ShireId, playerClanId);
        bool lapsed = (quarrel.Part == QuarrelPart.HisMan && !stillHisMan) || (quarrel.Part == QuarrelPart.HisCourt && !stillJudges);

        if (!lapsed)
        {
            return quarrel;
        }

        Quarrel plain = quarrel with { Part = QuarrelPart.None };
        _quarrelRoll.Save(plain);
        _messengerPost.DismissAbout(quarrel.Id);

        return plain;
    }

    // A quarrel over the player's holding is over when he no longer holds it.
    private bool HolderLost(Quarrel quarrel, string? playerClanId) =>
        quarrel.Part == QuarrelPart.HisHolding && !_hisHoldingQuarrelUseCase.StillHolds(quarrel, playerClanId);
}
