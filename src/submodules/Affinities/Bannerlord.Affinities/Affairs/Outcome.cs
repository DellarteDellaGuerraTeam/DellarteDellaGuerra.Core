namespace Bannerlord.Affinities.Affairs;

/// <summary>What came of something the player tried, in words fit to show him.</summary>
public readonly struct Outcome
{
    public Outcome(bool succeeded, string message)
    {
        Succeeded = succeeded;
        Message = message;
    }

    public bool Succeeded { get; }
    public string Message { get; }
}
