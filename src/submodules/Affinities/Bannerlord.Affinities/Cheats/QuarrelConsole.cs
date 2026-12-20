using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Quarrels;
using Bannerlord.Affinities.Domain.Quarrels.Port;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// Stages and reads the quarrels from the console: begins one between two houses, runs the weekly
/// draw, lists the open ones with the window each would show the player, and settles one by the
/// lords' weight or by one of the player's choices, printing what the map would say.
/// </summary>
public sealed class QuarrelConsole
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IQuarrelRoll _quarrelRoll;
    private readonly StageQuarrelUseCase _stageQuarrelUseCase;
    private readonly DrawQuarrelsUseCase _drawQuarrelsUseCase;
    private readonly AnswerQuarrelUseCase _answerQuarrelUseCase;
    private readonly SettleByWeightUseCase _settleByWeightUseCase;
    private readonly QuarrelWords _quarrelWords;
    private readonly QuarrelTidingWords _quarrelTidingWords;
    private readonly KnownIds _knownIds;

    public QuarrelConsole(
        CampaignLookup campaignLookup,
        IQuarrelRoll quarrelRoll,
        StageQuarrelUseCase stageQuarrelUseCase,
        DrawQuarrelsUseCase drawQuarrelsUseCase,
        AnswerQuarrelUseCase answerQuarrelUseCase,
        SettleByWeightUseCase settleByWeightUseCase,
        QuarrelWords quarrelWords,
        QuarrelTidingWords quarrelTidingWords,
        KnownIds knownIds)
    {
        _campaignLookup = campaignLookup;
        _quarrelRoll = quarrelRoll;
        _stageQuarrelUseCase = stageQuarrelUseCase;
        _drawQuarrelsUseCase = drawQuarrelsUseCase;
        _answerQuarrelUseCase = answerQuarrelUseCase;
        _settleByWeightUseCase = settleByWeightUseCase;
        _quarrelWords = quarrelWords;
        _quarrelTidingWords = quarrelTidingWords;
        _knownIds = knownIds;
    }

    public string Start(List<string> args)
    {
        if (args.Count < 2)
        {
            return "Usage: affinities.quarrel_start <clanA> <clanB> [settlementId]";
        }

        string? unknown = args.Take(2).FirstOrDefault(id => !_knownIds.IsHouse(id));

        if (unknown is not null)
        {
            return _knownIds.NoHouse(unknown);
        }

        if (args.Count > 2 && _campaignLookup.Settlement(args[2]) is null)
        {
            return "No settlement called '" + args[2] + "'.";
        }

        (Quarrel? quarrel, StageRefusal? refusal) = _stageQuarrelUseCase.Execute(
            args[0], args[1], args.Count > 2 ? args[2] : null, _campaignLookup.PlayerClanId, _campaignLookup.Today);

        return quarrel is null ? Refusal(refusal!.Value) : "Begun: " + Describe(quarrel);
    }

    public string Draw()
    {
        IReadOnlyList<Quarrel> begun = _drawQuarrelsUseCase.Execute(_campaignLookup.PlayerClanId, _campaignLookup.Today);

        return begun.Count == 0
            ? "No quarrel begins this time."
            : string.Join("\n", begun.Select(quarrel => "Begun: " + Describe(quarrel)));
    }

    public string Quarrels()
    {
        IReadOnlyList<Quarrel> quarrels = _quarrelRoll.All();
        float? last = _quarrelRoll.LastTouchingThePlayer();
        string footer = last is null
            ? "No quarrel has touched you yet."
            : "The last quarrel to touch you began on day " + last.Value.ToString("0.0", CultureInfo.InvariantCulture) + ".";

        return quarrels.Count == 0 ? "No quarrel is open.\n" + footer : string.Join("\n", quarrels.Select(Describe)) + "\n" + footer;
    }

    public string Settle(List<string> args)
    {
        if (args.Count < 1 || !int.TryParse(args[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int quarrelId))
        {
            return "Usage: affinities.quarrel_settle <quarrelId> [Maintain|LoveDay|LeaveToTheLaw|AskLord|Sue|LetItLie|ForFirst|ForSecond|LetTheLawRun]";
        }

        if (_quarrelRoll.Find(quarrelId) is null)
        {
            return "No open quarrel numbered " + quarrelId + ".";
        }

        string playerClanId = _campaignLookup.PlayerClanId!;

        if (args.Count < 2)
        {
            return Told(_answerQuarrelUseCase.SettleNow(quarrelId, playerClanId, _campaignLookup.Today)!, playerClanId);
        }

        if (!Enum.TryParse(args[1], out QuarrelChoice choice))
        {
            return "No choice called '" + args[1] + "'.";
        }

        Quarrel quarrel = _quarrelRoll.Find(quarrelId)!;
        QuarrelOutcome outcome = _answerQuarrelUseCase.Execute(quarrelId, choice, playerClanId, _campaignLookup.Today);

        return outcome.Refusal is { } refusal ? "Refused: " + _quarrelWords.Refusal(quarrel, refusal, playerClanId) : Told(outcome, playerClanId);
    }

    private string Told(QuarrelOutcome outcome, string playerClanId)
    {
        QuarrelEnd end = outcome.End!;

        return "Ended: " + end.Kind + ", won by " + (end.WinnerId ?? "nobody")
               + (outcome.Chance is null ? "" : " (first side's chance " + outcome.Chance + " in 100)")
               + " | " + (_quarrelTidingWords.Of(outcome, playerClanId) ?? "(the map says nothing; the talk of the shire hears of it)");
    }

    private string Describe(Quarrel quarrel)
    {
        string playerClanId = _campaignLookup.PlayerClanId!;
        QuarrelScales scales = _settleByWeightUseCase.Scales(quarrel);
        var text = new StringBuilder(
            "#" + quarrel.Id + " " + quarrel.FirstHouseId + " v " + quarrel.SecondHouseId + " over " + quarrel.ThingId
            + " at " + quarrel.PlaceId + " (" + quarrel.ShireId + ") | " + quarrel.Part
            + (quarrel.AskedLord ? " (will ask his lord)" : "")
            + " | day " + Day(quarrel.StartDay) + ", settles " + Day(quarrel.SettleDay) + ", over " + Day(quarrel.LapseDay)
            + " | right with " + (quarrel.RightWithFirst ? quarrel.FirstHouseId : quarrel.SecondHouseId)
            + " | by the lords' weight " + scales.FirstChance + " in 100 for " + quarrel.FirstHouseId
            + "\n  " + _quarrelWords.Thing(quarrel) + ". " + _quarrelWords.Law(quarrel, scales, playerClanId));

        foreach (ChoiceStakes stakes in _answerQuarrelUseCase.Stakes(quarrel, playerClanId))
        {
            text.Append("\n  Choice ").Append(stakes.Choice).Append(" | ").Append(_quarrelWords.Choice(quarrel, stakes, playerClanId))
                .Append(" | ").Append(stakes.Refusal is { } refusal ? "closed: " + _quarrelWords.Refusal(quarrel, refusal, playerClanId) : "open");
        }

        return text.ToString();
    }

    private static string Refusal(StageRefusal refusal) =>
        refusal == StageRefusal.MayNotQuarrel ? "Those two cannot be at law: they must be two houses of one realm at peace, neither a see, wearing different lords' liveries (not both none), and neither the other's lord." :
        refusal == StageRefusal.NoShire ? "That place lies in no shire, or the two hold nothing in one shire together." :
        refusal == StageRefusal.NothingHeld ? "Your house holds no manor or office there to quarrel over." :
        "A quarrel already touches you. Settle it first.";

    private static string Day(float day) => day.ToString("0.0", CultureInfo.InvariantCulture);
}
