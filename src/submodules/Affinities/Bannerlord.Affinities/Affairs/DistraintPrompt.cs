namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// The words of the king's officers' popup. Its two buttons are knighthood and a free "Not now",
/// because the game answers Esc with the second one, and that must never cost the player gold. The
/// fine is paid on the Standing page, and the popup says so.
/// </summary>
public sealed class DistraintPrompt
{
    public string Title => "Distraint of knighthood";

    public string TakeKnighthoodLabel => "Take knighthood";

    public string NotNowLabel => "Not now";

    public string Question(int knightingFee, int distraintFine) =>
        "Your manors bring in enough that the king's officers require you to take up knighthood. "
        + "The fees come to " + knightingFee + " denars. Or pay a fine of " + distraintFine
        + " denars and be left in peace for a year: you may pay it from the Standing page. "
        + "If you say not now, they will come again.";
}
