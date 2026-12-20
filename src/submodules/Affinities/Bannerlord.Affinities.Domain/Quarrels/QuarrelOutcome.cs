using Bannerlord.Affinities.Domain.Duties;

namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>What the player may do about a quarrel that comes to him.</summary>
public enum QuarrelChoice
{
    /// <summary>As a lord: maintain his man at law, at his own cost.</summary>
    Maintain,

    /// <summary>As a lord: send the two to a love-day, where they make friends and nobody loses.</summary>
    LoveDay,

    /// <summary>As a lord: leave his man to the law.</summary>
    LeaveToTheLaw,

    /// <summary>As the holder: ask his own lord's maintenance, which spends favour.</summary>
    AskLord,

    /// <summary>As the holder: sue at the sessions himself.</summary>
    Sue,

    /// <summary>As the holder: let it lie.</summary>
    LetItLie,

    /// <summary>As sheriff or justice: find for the first house.</summary>
    ForFirst,

    /// <summary>As sheriff or justice: find for the second house.</summary>
    ForSecond,

    /// <summary>As sheriff or justice: give no judgement, and let the lords' weight settle it.</summary>
    LetTheLawRun
}

/// <summary>Why a choice cannot be taken now.</summary>
public enum QuarrelRefusal
{
    CannotPay,
    OtherLordDislikesYou,
    NoLord,
    LordCaptive,
    TooLittleFavour,
    NotYourCourt,
    NotYourQuarrel
}

/// <summary>
/// One choice as the player weighs it before he takes it: what it costs in gold or favour, the
/// chance in hundredths that his side wins (null when nobody is to win), and why it cannot be taken.
/// </summary>
public readonly struct ChoiceStakes
{
    public ChoiceStakes(QuarrelChoice choice, int cost, int favour, int? chance, QuarrelRefusal? refusal, CaseStakes? caseStakes = null)
    {
        Choice = choice;
        Cost = cost;
        Favour = favour;
        Chance = chance;
        Refusal = refusal;
        CaseStakes = caseStakes;
    }

    public QuarrelChoice Choice { get; }
    public int Cost { get; }
    public int Favour { get; }
    public int? Chance { get; }
    public QuarrelRefusal? Refusal { get; }

    /// <summary>What a judgement at the player's court would bring, for the two judgements.</summary>
    public CaseStakes? CaseStakes { get; }

    public bool IsOpen => Refusal is null;
}

/// <summary>
/// What came of a quarrel's end, as far as the player is told: how it ended, his side's chance,
/// the gold he spent, his name for good lordship or his favour after it, the renown he lost, and
/// the court a judgement served as. A refusal means nothing happened.
/// </summary>
public sealed record QuarrelOutcome(
    QuarrelEnd? End,
    int? Chance = null,
    int GoldSpent = 0,
    int? LordshipAfter = null,
    int? FavourAfter = null,
    float RenownLost = 0f,
    CaseStakes? CaseStakes = null,
    QuarrelRefusal? Refusal = null,
    DutyKind? ServedAs = null);
