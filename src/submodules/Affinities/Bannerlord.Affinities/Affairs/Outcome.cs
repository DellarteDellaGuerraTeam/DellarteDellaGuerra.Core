using System;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What came of something the player tried, in words fit to show him, and sometimes what it sets
/// going next: a manor granted may bring the king's officers, who must speak after the grant, so
/// whoever shows the outcome runs what follows once it has shown it.
/// </summary>
public readonly struct Outcome
{
    public Outcome(bool succeeded, string message, Action? then = null)
    {
        Succeeded = succeeded;
        Message = message;
        Then = then;
    }

    public bool Succeeded { get; }
    public string Message { get; }

    /// <summary>What the outcome sets going once it is shown, or null.</summary>
    public Action? Then { get; }

    /// <summary>Runs what follows the outcome. Call it after the outcome has been shown.</summary>
    public void FollowOn()
    {
        Then?.Invoke();
    }
}
