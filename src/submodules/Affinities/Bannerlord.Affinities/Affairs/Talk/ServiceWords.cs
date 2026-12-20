namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What the player's own lord says of how he stands: his favour, the lord's row of the Service
/// page as it says what that favour opens next, the player's fee, and whether the lord is behind
/// with his men's fees.
/// </summary>
public record OwnLordFacts(int Favour, string NextReward, int Fee, bool FeesBehind);

/// <summary>
/// What a retainer says of his house to the player, his lord: its degree, its fee and whether the
/// player is behind with it, and the last battle it won at his side when it is recent.
/// </summary>
public record RetainerFacts(string Degree, int Fee, bool FeesBehind, string? RecentVictoryDate);

/// <summary>
/// The answers of the two men the player is bound to: his lord to "What would you have of me, my
/// lord?" and his retainer to "How does your house fare?". The lord speaks the Service page's
/// row in the first person.
/// </summary>
public sealed class ServiceWords
{
    public string FromYourLord(OwnLordFacts facts) =>
        Favour(facts.Favour) + " " + InTheFirstPerson(facts.NextReward) + " "
        + (facts.FeesBehind
            ? "I own I am behind with my men's fees, your " + facts.Fee + " a year among them."
            : "Your fee of " + facts.Fee + " a year is paid as it falls due.");

    public string FromYourMan(RetainerFacts facts) =>
        "My house is " + facts.Degree + "'s house, and yours to command. "
        + (facts.FeesBehind
            ? "My fee of " + facts.Fee + " a year is slow in coming, and my men grumble."
            : "My fee of " + facts.Fee + " a year is paid, and I thank you for it.")
        + (facts.RecentVictoryDate is null ? "" : " We won a battle at your side on " + facts.RecentVictoryDate + ".");

    private static string Favour(int favour) =>
        favour >= 60 ? "I hold you high in my favour." :
        favour >= 30 ? "You stand well with me." :
        favour > 0 ? "You have earned a little of my favour, no more." :
        "You have yet to earn my favour.";

    /// <summary>"Would hear a petition ... in his feud" becomes "I would hear a petition ... in my feud".</summary>
    private static string InTheFirstPerson(string row)
    {
        string spoken = row.StartsWith("Would ", System.StringComparison.Ordinal) ? "I would " + row.Substring(6) : row;

        return spoken.Replace(" he would ", " I would ").Replace(" his ", " my ");
    }
}
