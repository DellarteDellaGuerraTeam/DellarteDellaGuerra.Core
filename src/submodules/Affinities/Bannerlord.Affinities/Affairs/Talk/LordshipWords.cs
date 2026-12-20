using Bannerlord.Affinities.Domain.Talk;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What a lord says of a lord's name for good lordship: Name is that lord's, or null when he speaks
/// of himself. Fee is what that lord gives a man of the player's degree, or null when he retains
/// no man of it.
/// </summary>
public record LordshipFacts(string? Name, LordshipName Band, bool HasRoom, int? Fee);

/// <summary>
/// The answer to "What manner of lord is he?": his name for good lordship in words, never the
/// number, whether his livery has room, and the fee he gives a man of the player's degree. It
/// speaks of a lord as "he"; the caller turns it for a lady.
/// </summary>
public sealed class LordshipWords
{
    public string Answer(LordshipFacts facts)
    {
        bool himself = facts.Name is null;

        return Name(facts.Band, facts.Name) + " " + Room(facts.HasRoom, himself) + " " + Fee(facts.Fee, himself);
    }

    private static string Name(LordshipName band, string? name) =>
        name is null ? OwnName(band) :
        band == LordshipName.Excellent ? name + " is spoken of as the best of lords: he rewards his men and keeps his word." :
        band == LordshipName.Good ? name + " is held a good lord to his men." :
        band == LordshipName.Fair ? name + " is held a fair lord, no better and no worse than most." :
        band == LordshipName.Poor ? name + " is thought a poor lord to his men." :
        name + " is an ill lord to his men, and they are leaving him.";

    private static string OwnName(LordshipName band) =>
        band == LordshipName.Excellent ? "I am spoken of as the best of lords: I reward my men and keep my word." :
        band == LordshipName.Good ? "I am held a good lord to my men." :
        band == LordshipName.Fair ? "I am held a fair lord, no better and no worse than most." :
        band == LordshipName.Poor ? "I am thought a poor lord to my men, and I know it." :
        "I am called an ill lord, and my men are leaving me.";

    private static string Room(bool hasRoom, bool himself) =>
        hasRoom
            ? (himself ? "My" : "His") + " livery has room for another house."
            : (himself ? "My" : "His") + " livery is full.";

    private static string Fee(int? fee, bool himself) =>
        fee is null
            ? (himself ? "I retain" : "He retains") + " no man of your degree."
            : (himself ? "I give" : "He gives") + " a man of your degree " + fee + " denars a year.";
}
