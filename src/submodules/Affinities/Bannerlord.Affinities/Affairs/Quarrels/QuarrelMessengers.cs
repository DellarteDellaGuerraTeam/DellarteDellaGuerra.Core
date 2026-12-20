using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Quarrels.Port;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The messengers about quarrels: a man of the player's livery asking his maintenance, a neighbour
/// disputing his holding, two houses bringing their quarrel before his court. Each says what the
/// quarrel is, who holds the law of the shire and which way the weight lies, and offers his
/// choices with their costs and odds; a choice he cannot take is shown greyed with the reason.
/// Choosing to ask his lord's maintenance leaves the quarrel open until he speaks to his lord: the
/// messenger stays, comes again every few days to ask whether he still waits on his lord, offering
/// to sue or let it lie instead, and comes back at once, the asking given up, when his lord can no
/// longer help him. Every other answer settles it at once.
/// </summary>
public sealed class QuarrelMessengers : IMessengerMatter
{
    private readonly IQuarrelRoll _quarrelRoll;
    private readonly Affinity _affinity;
    private readonly AnswerQuarrelUseCase _answerQuarrelUseCase;
    private readonly HisMansQuarrelUseCase _hisMansQuarrelUseCase;
    private readonly HisHoldingQuarrelUseCase _hisHoldingQuarrelUseCase;
    private readonly CourtQuarrelUseCase _courtQuarrelUseCase;
    private readonly SettleByWeightUseCase _settleByWeightUseCase;
    private readonly WithheldIncome _withheldIncome;
    private readonly QuarrelRules _quarrelRules;
    private readonly QuarrelWords _quarrelWords;
    private readonly QuarrelTidingWords _quarrelTidingWords;
    private readonly Names _names;

    public QuarrelMessengers(
        IQuarrelRoll quarrelRoll,
        Affinity affinity,
        AnswerQuarrelUseCase answerQuarrelUseCase,
        HisMansQuarrelUseCase hisMansQuarrelUseCase,
        HisHoldingQuarrelUseCase hisHoldingQuarrelUseCase,
        CourtQuarrelUseCase courtQuarrelUseCase,
        SettleByWeightUseCase settleByWeightUseCase,
        WithheldIncome withheldIncome,
        QuarrelRules quarrelRules,
        QuarrelWords quarrelWords,
        QuarrelTidingWords quarrelTidingWords,
        Names names)
    {
        _quarrelRoll = quarrelRoll;
        _affinity = affinity;
        _answerQuarrelUseCase = answerQuarrelUseCase;
        _hisMansQuarrelUseCase = hisMansQuarrelUseCase;
        _hisHoldingQuarrelUseCase = hisHoldingQuarrelUseCase;
        _courtQuarrelUseCase = courtQuarrelUseCase;
        _settleByWeightUseCase = settleByWeightUseCase;
        _withheldIncome = withheldIncome;
        _quarrelRules = quarrelRules;
        _quarrelWords = quarrelWords;
        _quarrelTidingWords = quarrelTidingWords;
        _names = names;
    }

    public bool Handles(MessengerKind kind) =>
        kind == MessengerKind.HisManAtLaw || kind == MessengerKind.HisHoldingContested || kind == MessengerKind.QuarrelBeforeHisCourt;

    public MessengerShown? Show(Messenger messenger, string playerClanId, float day)
    {
        Quarrel? quarrel = QuarrelOf(messenger);

        if (quarrel is null)
        {
            return null;
        }

        string lead = "";

        if (quarrel.AskedLord && _hisHoldingQuarrelUseCase.AskLordRefusal(playerClanId) is { } refusal)
        {
            lead = "The messenger comes again, for your lord cannot help you now: " + _quarrelWords.Refusal(quarrel, refusal, playerClanId) + " ";
            quarrel = _hisHoldingQuarrelUseCase.NoLongerAsking(quarrel);
        }

        Office? bench = _courtQuarrelUseCase.BenchOf(quarrel, playerClanId);
        string text = _quarrelWords.Text(
            quarrel, ScalesShown(quarrel, playerClanId), bench is null ? null : _names.Office(bench),
            _withheldIncome.SoFar(quarrel, day), _courtQuarrelUseCase.CourtDueOf(quarrel, playerClanId)?.Kind, playerClanId);
        IEnumerable<ChoiceStakes> stakes = _answerQuarrelUseCase.Stakes(quarrel, playerClanId)
            .Where(each => !quarrel.AskedLord || each.Choice != QuarrelChoice.AskLord);

        return quarrel.AskedLord
            ? new MessengerShown(_quarrelWords.Title(quarrel), StillWaiting(playerClanId) + text, ChoicesOf(quarrel, stakes, playerClanId),
                "I still wait on " + _names.Patron(_affinity.LordOf(playerClanId)), _quarrelRules.AskedLordCheckDays)
            : new MessengerShown(_quarrelWords.Title(quarrel), lead + text, ChoicesOf(quarrel, stakes, playerClanId), "Not yet");
    }

    public MessengerAnswer Answer(Messenger messenger, string choiceId, string playerClanId, float day)
    {
        Quarrel? quarrel = QuarrelOf(messenger);

        if (quarrel is null || !Enum.TryParse(choiceId, out QuarrelChoice choice))
        {
            return new MessengerAnswer(new Outcome(false, "That quarrel is over."), true);
        }

        if (choice == QuarrelChoice.AskLord && quarrel.Part == QuarrelPart.HisHolding)
        {
            return WillAskLord(quarrel, playerClanId);
        }

        if (quarrel.AskedLord)
        {
            _hisHoldingQuarrelUseCase.NoLongerAsking(quarrel);
        }

        QuarrelOutcome outcome = _answerQuarrelUseCase.Execute(quarrel.Id, choice, playerClanId, day);

        if (outcome.Refusal is { } refusal)
        {
            return new MessengerAnswer(new Outcome(false, _quarrelWords.Refusal(quarrel, refusal, playerClanId)), false);
        }

        return new MessengerAnswer(new Outcome(true, _quarrelTidingWords.Of(outcome, playerClanId) ?? "The quarrel is settled."), true);
    }

    private MessengerAnswer WillAskLord(Quarrel quarrel, string playerClanId)
    {
        QuarrelRefusal? refusal = _hisHoldingQuarrelUseCase.AskLordRefusal(playerClanId);

        if (refusal is not null)
        {
            return new MessengerAnswer(new Outcome(false, _quarrelWords.Refusal(quarrel, refusal.Value, playerClanId)), false);
        }

        _hisHoldingQuarrelUseCase.WillAskLord(quarrel);
        string lord = _names.Patron(_affinity.LordOf(playerClanId));

        return new MessengerAnswer(new Outcome(true, "You will ride to " + lord + " and ask the maintenance of " + lord
                                                     + " against " + _names.Patron(quarrel.SecondHouseId) + ". Speak to " + lord
                                                     + " before the quarrel's days are out. The messenger waits, and comes again in "
                                                     + _quarrelRules.AskedLordCheckDays.ToString("0") + " days in case you think better of it."),
            false, _quarrelRules.AskedLordCheckDays);
    }

    private string StillWaiting(string playerClanId) =>
        "The messenger comes again: do you still wait on the maintenance of " + _names.Patron(_affinity.LordOf(playerClanId))
        + ", or will you sue or let it lie? ";

    private List<MessengerChoice> ChoicesOf(Quarrel quarrel, IEnumerable<ChoiceStakes> stakes, string playerClanId) =>
        stakes.Select(each => new MessengerChoice(
                each.Choice.ToString(), _quarrelWords.Choice(quarrel, each, playerClanId), each.IsOpen,
                each.Refusal is { } refusal ? _quarrelWords.Refusal(quarrel, refusal, playerClanId) : "",
                each.Refusal is { } shortRefusal ? _quarrelWords.ShortRefusal(quarrel, shortRefusal) : ""))
            .ToList();

    // The weight the messenger speaks of is that of the player's best course: his own with his man, his lord's with him, the lords' at court.
    private QuarrelScales ScalesShown(Quarrel quarrel, string playerClanId)
    {
        string? lordId = _affinity.LordOf(playerClanId);

        return quarrel.Part == QuarrelPart.HisMan ? _hisMansQuarrelUseCase.Maintained(quarrel, playerClanId) :
            quarrel.Part == QuarrelPart.HisHolding && lordId is not null ? _hisHoldingQuarrelUseCase.WithLord(quarrel, lordId) :
            _settleByWeightUseCase.Scales(quarrel);
    }

    private Quarrel? QuarrelOf(Messenger messenger)
    {
        Quarrel? quarrel = int.TryParse(messenger.SubjectId, NumberStyles.Integer, CultureInfo.InvariantCulture, out int quarrelId)
            ? _quarrelRoll.Find(quarrelId)
            : null;

        return quarrel is not null && quarrel.Part == PartOf(messenger.Kind) ? quarrel : null;
    }

    private static QuarrelPart PartOf(MessengerKind kind) =>
        kind == MessengerKind.HisManAtLaw ? QuarrelPart.HisMan :
        kind == MessengerKind.HisHoldingContested ? QuarrelPart.HisHolding :
        QuarrelPart.HisCourt;
}
