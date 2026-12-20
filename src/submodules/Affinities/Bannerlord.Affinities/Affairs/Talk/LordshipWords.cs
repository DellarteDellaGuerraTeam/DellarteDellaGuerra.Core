using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Talk;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What a lord says of a lord's name for good lordship: Name is that lord's, or null when he speaks
/// of himself. Fee is what that lord gives a man of the player's degree, or null when he retains
/// no man of it. AboutYou is set when the lord spoken of is the player, as when the player's own
/// retainer is asked about his lord.
/// </summary>
public record LordshipFacts(string? Name, Repute Band, bool HasRoom, int? Fee, bool AboutYou = false);

/// <summary>
/// The answer to "What manner of lord is he?": his name for good lordship in words, never the
/// number, whether his livery has room, and the fee he gives a man of the player's degree. It
/// speaks of a lord as "he"; the caller turns it for a lady. Of the player it speaks to the
/// player's face, and says nothing of a fee the player would give the player.
/// </summary>
public sealed class LordshipWords
{
    public string Answer(LordshipFacts facts)
    {
        if (facts.AboutYou)
        {
            return YourName(facts.Band) + " " + (facts.HasRoom ? "Your livery has room for another house." : "Your livery is full.");
        }

        bool himself = facts.Name is null;

        return Name(facts.Band, facts.Name) + " " + Room(facts.HasRoom, himself) + " " + Fee(facts.Fee, himself);
    }

    private static string Name(Repute band, string? name) =>
        name is null ? OwnName(band) :
        band == Repute.Great ? name + " is spoken of as the best of lords: he rewards his men and keeps his word." :
        band == Repute.Good ? name + " is held a good lord to his men." :
        band == Repute.Middling ? name + " is held a fair lord, no better and no worse than most." :
        band == Repute.Poor ? name + " is thought a poor lord to his men." :
        name + " is an ill lord to his men, and they are leaving him.";

    private static string OwnName(Repute band) =>
        band == Repute.Great ? "I am spoken of as the best of lords: I reward my men and keep my word." :
        band == Repute.Good ? "I am held a good lord to my men." :
        band == Repute.Middling ? "I am held a fair lord, no better and no worse than most." :
        band == Repute.Poor ? "I am thought a poor lord to my men, and I know it." :
        "I am called an ill lord, and my men are leaving me.";

    private static string YourName(Repute band) =>
        band == Repute.Great ? "You are spoken of as the best of lords: you reward your men and keep your word." :
        band == Repute.Good ? "You are held a good lord to your men." :
        band == Repute.Middling ? "You are held a fair lord, no better and no worse than most." :
        band == Repute.Poor ? "You are thought a poor lord to your men." :
        "You are called an ill lord, and your men are leaving you.";

    private static string Room(bool hasRoom, bool himself) =>
        hasRoom
            ? (himself ? "My" : "His") + " livery has room for another house."
            : (himself ? "My" : "His") + " livery is full.";

    private static string Fee(int? fee, bool himself) =>
        fee is null
            ? (himself ? "I retain" : "He retains") + " no man of your degree."
            : (himself ? "I give" : "He gives") + " a man of your degree " + fee + " denars a year.";
}
