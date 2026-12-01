namespace Bannerlord.Affinities.Domain.Jurisdiction;

/// <summary>
/// The place a jurisdiction is named for, as it stands after "of": "Gower" for the "Lordship of
/// Gower", "the Cinque Ports" for the "Cinque Ports". A name that ends in a common noun takes
/// "the"; a proper name does not, and neither does a pair of places joined by "and". An article
/// the name already carries is written small. A liberty keeps its whole name, "the Liberty of St
/// Edmund", since it is called after a saint or an abbey and not after a place.
/// </summary>
public sealed class PlaceNames
{
    private readonly string[] _commonNouns = { "March", "Marches", "Riding", "Circuit", "Ports", "Isles", "Estate" };

    public string Of(string jurisdictionName)
    {
        if (jurisdictionName.StartsWith("Liberty of ", System.StringComparison.Ordinal))
        {
            return "the " + jurisdictionName;
        }

        int of = jurisdictionName.LastIndexOf(" of ", System.StringComparison.Ordinal);

        if (of >= 0)
        {
            return WithASmallArticle(jurisdictionName.Substring(of + 4));
        }

        if (jurisdictionName.StartsWith("The ", System.StringComparison.Ordinal))
        {
            return WithASmallArticle(jurisdictionName);
        }

        bool isCompound = jurisdictionName.Contains(" and ");

        return !isCompound && EndsInACommonNoun(jurisdictionName) ? "the " + jurisdictionName : jurisdictionName;
    }

    /// <summary>
    /// The march a warden is named for: "the East March" as it is, "the Marches of Cumberland" for
    /// a border shire that is not called a march.
    /// </summary>
    public string MarchOf(string jurisdictionName)
    {
        string place = Of(jurisdictionName);

        return place.Contains("March") ? place : "the Marches of " + place;
    }

    private string WithASmallArticle(string place) =>
        place.StartsWith("The ", System.StringComparison.Ordinal) ? "the " + place.Substring(4) : place;

    private bool EndsInACommonNoun(string name)
    {
        string lastWord = name.Substring(name.LastIndexOf(' ') + 1);

        foreach (string commonNoun in _commonNouns)
        {
            if (string.Equals(lastWord, commonNoun, System.StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
