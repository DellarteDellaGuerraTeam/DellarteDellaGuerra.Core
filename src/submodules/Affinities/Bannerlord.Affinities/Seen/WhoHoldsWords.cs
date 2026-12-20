using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Bannerlord.Affinities.Seen;

/// <summary>
/// The answer to "Ask who holds office here": the officers of the shire and of the place, whose
/// gift each place is, and which vacant places the player may petition for. A vacant place that
/// is his own to give, or nobody's, is told but never offered.
/// </summary>
public sealed class WhoHoldsWords
{
    public string MenuOption => "Ask who holds office here";

    public string PetitionButton => "Petition for a place";

    public string LeaveButton => "Leave";

    public string ChoiceTitle => "Petition for a place";

    public string ChoiceText =>
        "Choose the place to ask for. Its patron weighs your favour, and part of it is spent on the asking.";

    public string Title(WhoHoldsFacts facts) => "Who holds office at " + facts.PlaceName;

    public string Text(WhoHoldsFacts facts)
    {
        if (facts.ShireName is null)
        {
            return facts.PlaceName + " lies in no shire the heralds know, and nobody here holds office.";
        }

        var text = new StringBuilder();
        text.Append(facts.PlaceName + " lies in " + facts.ShireName + " (" + facts.Government + "), "
                    + (facts.GovernorName is null ? "which nobody governs." : "governed by " + facts.GovernorName + "."));

        text.Append("\n\nOf the shire:");
        AppendOffices(text, facts.ShireOffices, "The shire has no officers of its own.");
        text.Append("\n\nOf " + facts.PlaceName + ":");
        AppendOffices(text, facts.PlaceOffices, "No officer serves here.");

        text.Append("\n\n" + Summary(facts));

        return text.ToString();
    }

    /// <summary>The vacant places that may be asked for, open to the player or not: each is in another's gift.</summary>
    public IReadOnlyList<OfficeHeld> Choices(WhoHoldsFacts facts) =>
        facts.ShireOffices.Concat(facts.PlaceOffices)
            .Where(office => office.IsVacant && office.PatronName is not null && !office.InYourGift)
            .ToList();

    public bool MayPetition(OfficeHeld office) => office.Refusal is null;

    public string ChoiceLabel(OfficeHeld office) =>
        MayPetition(office) ? office.OfficeName + " (-" + office.FavourSpent + " favour)" : office.OfficeName;

    /// <summary>The place as one line of the window: its name, then whose gift it is and what the asking spends.</summary>
    public string ChoiceLine(OfficeHeld office) =>
        office.OfficeName + ": in the gift of " + office.PatronName
        + (MayPetition(office) ? "; " + office.FavourSpent + " of your favour is spent on the asking." : ".");

    /// <summary>Why the place is closed to the player, in a few words for brackets: the refusal up to its first pause.</summary>
    public string ChoiceShortReason(OfficeHeld office)
    {
        if (office.Refusal is null)
        {
            return "";
        }

        string reason = office.Refusal.TrimEnd('.');
        int pause = reason.IndexOfAny(new[] { ',', ';' });
        string shortened = pause < 0 ? reason : reason.Substring(0, pause);

        return char.ToLowerInvariant(shortened[0]) + shortened.Substring(1);
    }

    /// <summary>What the player is shown when he points at the place: whose gift it is, or why it is closed to him.</summary>
    public string ChoiceHint(OfficeHeld office) =>
        MayPetition(office) ? "In the gift of " + office.PatronName + "." : office.Refusal!;

    private void AppendOffices(StringBuilder text, IReadOnlyList<OfficeHeld> offices, string none)
    {
        if (offices.Count == 0)
        {
            text.Append("\n" + none);
            return;
        }

        foreach (OfficeHeld office in offices)
        {
            text.Append("\n" + Line(office));
        }
    }

    private string Line(OfficeHeld office)
    {
        if (!office.IsVacant)
        {
            string holder = office.HeldByYou ? "you hold it" : office.HolderName!;

            return office.OfficeName + ": " + holder + Gift(office) + ".";
        }

        string vacant = office.OfficeName + ": vacant, " + (
            office.InYourGift ? "yours to give." :
            office.PatronName is null ? "in nobody's gift." :
            office.PatronName + "'s to give.");

        if (office.InYourGift || office.PatronName is null)
        {
            return vacant;
        }

        return vacant + " " + (MayPetition(office)
            ? "You may petition for it (" + office.FavourSpent + " favour spent)."
            : office.Refusal);
    }

    private static string Gift(OfficeHeld office) =>
        office.InYourGift ? ", of your gift" :
        office.PatronName is null ? "" :
        ", of " + office.PatronName + "'s gift";

    private string Summary(WhoHoldsFacts facts)
    {
        IReadOnlyList<OfficeHeld> choices = Choices(facts);
        int open = choices.Count(MayPetition);

        return choices.Count == 0 ? "No place here stands vacant for the asking." :
            open == 0 ? "No vacant place here is open to you yet." :
            open == 1 ? "One vacant place here is open to your petition." :
            open + " vacant places here are open to your petition.";
    }
}
