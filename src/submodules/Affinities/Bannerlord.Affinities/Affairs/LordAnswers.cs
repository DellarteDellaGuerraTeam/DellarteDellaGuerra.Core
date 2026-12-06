namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// What a lord says to the player's face when he grants a request, one line for each request: a
/// place in his company, leave to quit it, his livery, knighthood, a manor, the promise of a
/// barony, or release from the indenture. What the grant brings is told in the log besides.
/// </summary>
public sealed class LordAnswers
{
    public string Enlisted() => "Then ride with my company. You will have your wages.";

    public string Discharged() => "Go, then. You have my leave.";

    public string Retained() => "Then wear my livery. You are my man, and I will be a good lord to you.";

    public string Dubbed() => "Kneel. Rise a knight, and bear it well.";

    public string ManorGranted() => "The land is yours, to hold of my gift.";

    public string Promised() => "So be it. You have my word on it.";

    public string Released() => "Go, then. I release you from your indenture.";
}
