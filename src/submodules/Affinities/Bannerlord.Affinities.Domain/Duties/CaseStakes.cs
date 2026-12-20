namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// What one judgement in a case would bring, worked out before the player gives it, so the choice
/// can say what it costs and what it earns. WinnerId and LoserId are null for the commons.
/// PatronFavour is what the office's patron's favour moves by (a duty done when the judgement is
/// just, nothing when it is not, a fall when selling judgements has become a habit). LordFavour is
/// what the player's own lord's favour moves by over his man.
/// </summary>
public readonly struct CaseStakes
{
    public CaseStakes(
        bool forFirst,
        string? winnerId,
        string? loserId,
        bool isJust,
        bool isSold,
        int douceur,
        bool makesAHabit,
        int patronFavour,
        int lordFavour)
    {
        ForFirst = forFirst;
        WinnerId = winnerId;
        LoserId = loserId;
        IsJust = isJust;
        IsSold = isSold;
        Douceur = douceur;
        MakesAHabit = makesAHabit;
        PatronFavour = patronFavour;
        LordFavour = lordFavour;
    }

    public bool ForFirst { get; }
    public string? WinnerId { get; }
    public string? LoserId { get; }
    public bool IsJust { get; }
    public bool IsSold { get; }
    public int Douceur { get; }
    public bool MakesAHabit { get; }
    public int PatronFavour { get; }
    public int LordFavour { get; }
}
