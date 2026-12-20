namespace Bannerlord.Affinities.Domain.Duties;

public enum DutyChoice
{
    /// <summary>Do the duty as it should be done: the rolls kept true.</summary>
    Faithfully,

    /// <summary>Do it, and take pickings for oneself out of the rolls.</summary>
    TakePickings,

    /// <summary>Hand over the food or the men asked for.</summary>
    HandOver,

    /// <summary>Pay for the repair out of one's own purse.</summary>
    Pay,

    /// <summary>Report the cost of the repair to the lord.</summary>
    Report,

    /// <summary>Find for the first party of the case.</summary>
    ForFirst,

    /// <summary>Find for the second party of the case: the other house, or the commons.</summary>
    ForSecond,

    /// <summary>A fight won in the shire, which does a duty of the field.</summary>
    Fight,

    /// <summary>Make good the shortfall the audit found, out of one's own purse.</summary>
    MakeGood,

    /// <summary>Name the clerk or reeve who took the shortfall the audit found.</summary>
    NameTheClerk,

    /// <summary>Remit the rents of the poor at the gathering.</summary>
    RemitRents
}

/// <summary>
/// One way of doing a duty, with what it costs and what it earns, worked out before the player
/// picks it. Needs and Has are the food, men or gold it asks for and what he has; a way he cannot
/// afford is not open. Stakes are given for a judgement. FolkHeroId (a notable) or FolkClanId (the
/// head of a house) is the one of the place whose regard the way moves, by FolkRegard.
/// </summary>
public readonly struct DutyOption
{
    public DutyOption(
        DutyChoice choice, int perquisites, int gain, int cost, int patronFavour, int needs, int has, CaseStakes? stakes = null,
        string? folkHeroId = null, string? folkClanId = null, int folkRegard = 0)
    {
        Choice = choice;
        Perquisites = perquisites;
        Gain = gain;
        Cost = cost;
        PatronFavour = patronFavour;
        Needs = needs;
        Has = has;
        Stakes = stakes;
        FolkHeroId = folkHeroId;
        FolkClanId = folkClanId;
        FolkRegard = folkRegard;
    }

    public string? FolkHeroId { get; }
    public string? FolkClanId { get; }
    public int FolkRegard { get; }

    public DutyChoice Choice { get; }

    /// <summary>What the office pays for the duty done.</summary>
    public int Perquisites { get; }

    /// <summary>Gold over the perquisites: pickings, or a douceur.</summary>
    public int Gain { get; }

    /// <summary>Gold the player pays.</summary>
    public int Cost { get; }

    public int PatronFavour { get; }
    public int Needs { get; }
    public int Has { get; }
    public CaseStakes? Stakes { get; }
    public bool IsOpen => Has >= Needs;
}
