using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Mustering.Port;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Domain.Service.Port;

namespace Bannerlord.Affinities.Domain.Mustering;

/// <summary>What became of the player's summons this hour, and his favour with the lord after it.</summary>
public sealed record SummonsOutcome(MusterCall Call, SummonsState State, int Favour);

/// <summary>
/// The player summoned by his lord answers by coming within reach of the lord's party in time,
/// as a soldier attends his lord, and earns favour for it. When the time runs out first, he loses
/// favour and the lord remembers it. Time in which nobody could have answered (the lord a
/// prisoner, without a party or shut in a besieged place, or the player held) does not count: the
/// day to answer by moves back by as much, but by 5 days at most in all. A summons whose muster is over is never
/// judged; the round lapses it. A man who has left the lord's livery since owes nothing. He is
/// never made to follow; each answer is judged once.
/// </summary>
public sealed class AnswerSummonsUseCase
{
    private readonly IMusterRoll _musterRoll;
    private readonly IMusterMemory _musterMemory;
    private readonly MusterOver _musterOver;
    private readonly IAttendance _attendance;
    private readonly ISummonsReach _summonsReach;
    private readonly IHouseholds _households;
    private readonly Affinity _affinity;
    private readonly RecordDeedUseCase _recordDeedUseCase;
    private readonly MusterRules _musterRules;

    public AnswerSummonsUseCase(
        IMusterRoll musterRoll,
        IMusterMemory musterMemory,
        MusterOver musterOver,
        IAttendance attendance,
        ISummonsReach summonsReach,
        IHouseholds households,
        Affinity affinity,
        RecordDeedUseCase recordDeedUseCase,
        MusterRules musterRules)
    {
        _musterRules = musterRules;
        _musterRoll = musterRoll;
        _musterMemory = musterMemory;
        _musterOver = musterOver;
        _attendance = attendance;
        _summonsReach = summonsReach;
        _households = households;
        _affinity = affinity;
        _recordDeedUseCase = recordDeedUseCase;
    }

    public IReadOnlyList<SummonsOutcome> Execute(string playerHeroId, string playerClanId, float day)
    {
        var outcomes = new List<SummonsOutcome>();

        foreach (MusterCall musterCall in _musterRoll.All().Where(call => call.PlayerSummons == SummonsState.Awaited).ToList())
        {
            SummonsOutcome? outcome = Weigh(musterCall, playerHeroId, playerClanId, day);

            if (outcome is not null)
            {
                outcomes.Add(outcome);
            }
        }

        return outcomes;
    }

    private SummonsOutcome? Weigh(MusterCall musterCall, string playerHeroId, string playerClanId, float day)
    {
        string lordClanId = musterCall.LordClanId;
        string? lordHeroId = _households.HeadOf(lordClanId);

        // Over between two daily rounds: the round lapses it, with nobody judged.
        if (_musterOver.IsOver(musterCall, day))
        {
            return null;
        }

        if (_affinity.LordOf(playerClanId) != lordClanId)
        {
            _musterRoll.Save(musterCall with { PlayerSummons = SummonsState.NotSummoned });

            return null;
        }

        if (lordHeroId is not null && _attendance.IsAttending(playerHeroId, lordHeroId))
        {
            return Judge(musterCall, SummonsState.Answered, DeedKind.MusterAnswered, playerHeroId, day);
        }

        MusterCall weighed = GiveBackLostTime(musterCall, lordHeroId, playerHeroId, day);

        if (day < weighed.AnswerByDay)
        {
            _musterRoll.Save(weighed);

            return null;
        }

        _musterMemory.NoteShirk(new MusterShirk(lordClanId, day));

        return Judge(weighed, SummonsState.Shirked, DeedKind.MusterShirked, playerHeroId, day);
    }

    /// <summary>
    /// Moves the day to answer by back by the time since the last weighing when nobody could have
    /// come, but never more than <see cref="MusterRules.MaxSummonsDelayDays"/> past the first day
    /// set, so a summons cannot be put off for ever.
    /// </summary>
    private MusterCall GiveBackLostTime(MusterCall musterCall, string? lordHeroId, string playerHeroId, float day)
    {
        float since = Math.Max(musterCall.SummonsWeighedDay, musterCall.StartDay);
        bool couldCome = lordHeroId is not null && _summonsReach.CanBeJoined(lordHeroId) && !_attendance.IsHeld(playerHeroId);
        float lost = couldCome ? 0f : Math.Max(0f, day - since);
        float latest = musterCall.StartDay + _musterRules.AnswerDays + _musterRules.MaxSummonsDelayDays;

        return musterCall with { AnswerByDay = Math.Min(latest, musterCall.AnswerByDay + lost), SummonsWeighedDay = day };
    }

    private SummonsOutcome Judge(MusterCall musterCall, SummonsState state, DeedKind kind, string playerHeroId, float day)
    {
        MusterCall judged = musterCall with { PlayerSummons = state, SummonsWeighedDay = day };
        _musterRoll.Save(judged);
        int favour = _recordDeedUseCase.Execute(playerHeroId, musterCall.LordClanId, kind, day);

        return new SummonsOutcome(judged, state, favour);
    }
}
