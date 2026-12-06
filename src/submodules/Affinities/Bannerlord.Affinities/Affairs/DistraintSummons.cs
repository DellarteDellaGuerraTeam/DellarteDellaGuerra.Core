using System;
using System.Collections.Generic;
using System.Globalization;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Registry;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// When the king's officers last pressed knighthood on the player, kept with the campaign so that
/// a load brings them back on the day they would have come and a new campaign starts without
/// them. They call at most once in the rules' interval, counted from the day they called, and they
/// tell him when they will come again and what a fine buys.
/// </summary>
public sealed class DistraintSummons : ISavedState
{
    // A daily round falls a hair either side of midnight, which must still count as the day.
    private const float DayTolerance = 0.01f;

    private readonly StandingRules _standingRules;

    private float? _calledOnDay;

    public DistraintSummons(StandingRules standingRules)
    {
        _standingRules = standingRules;
    }

    public string Key => "AffinitiesDistraintSummons";

    /// <summary>Whether the officers may call today: they never have, or their interval has run since.</summary>
    public bool MayCall(float today) =>
        _calledOnDay is null || today >= _calledOnDay.Value + _standingRules.DistraintSummonsIntervalDays - DayTolerance;

    public void Called(float today)
    {
        _calledOnDay = (float)Math.Floor(today + DayTolerance);
    }

    /// <summary>The days until the officers may call again; none when they may call at the next round.</summary>
    public int DaysUntilReturn(float today) =>
        _calledOnDay is null
            ? 0
            : Math.Max(0, (int)Math.Ceiling(_calledOnDay.Value + _standingRules.DistraintSummonsIntervalDays - today - DayTolerance));

    /// <summary>When the officers come again and what a fine buys, in two short sentences.</summary>
    public string WhenTheyReturn(float today)
    {
        int days = DaysUntilReturn(today);
        string when = days <= 1 ? "tomorrow" : "in " + days + " days";

        return "The king's officers come again " + when + ". A fine keeps them away for a year.";
    }

    public List<string> Write() =>
        _calledOnDay is null
            ? new List<string>()
            : new List<string> { _calledOnDay.Value.ToString(CultureInfo.InvariantCulture) };

    public void Read(List<string> lines)
    {
        _calledOnDay = lines.Count > 0 && float.TryParse(lines[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float day)
            ? day
            : null;
    }
}
