using Bannerlord.Affinities.Domain.Duties;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// A case at court in words: who is at law with whom over what, with whom the right seems to lie,
/// and what the player's lord would have of it; and each judgement with what it costs and earns.
/// A lord is spoken of as "he"; whoever shows the words turns it for a lady.
/// </summary>
public sealed class CaseWords
{
    private readonly Names _names;

    public CaseWords(Names names)
    {
        _names = names;
    }

    public string Party(CourtCase courtCase, string? houseId) =>
        houseId is null ? "the commons of " + _names.Settlement(courtCase.PlaceId) : _names.Patron(houseId);

    public string Thing(CourtCase courtCase)
    {
        string place = _names.Settlement(courtCase.PlaceId);

        return courtCase.ThingId switch
        {
            "mill" => "the mill at " + place,
            "wood" => "the wood at " + place,
            "boundary" => "the bounds of their lands at " + place,
            "wardship" => "a wardship",
            "fishery" => "the fishery at " + place,
            "common" => "the common at " + place,
            "rents" => "the rents owed at " + place,
            _ => "a matter of right at " + place
        };
    }

    /// <summary>The case; the lord's wish is said only while he still leans in it.</summary>
    public string Describe(CourtCase courtCase, bool lordLeans = true)
    {
        string first = Party(courtCase, courtCase.FirstHouseId);
        string second = Party(courtCase, courtCase.SecondHouseId);
        string right = Party(courtCase, courtCase.Party(courtCase.RightWithFirst));
        string text = Capitalised(first) + " and " + second + " are at law over " + Thing(courtCase)
                      + ". The right seems to lie with " + right + ".";

        return courtCase.LordsManId is null || !lordLeans ? text : text + " " + LordLeans(courtCase);
    }

    /// <summary>"Beauchamp would see his man Beaumont win.", or "his own cause win" when his house is a party.</summary>
    public string LordLeans(CourtCase courtCase) =>
        _names.Patron(courtCase.LordId) + " would see " + Side(courtCase) + " win.";

    /// <summary>"his man Beaumont", or "his own cause" when the lord's own house is the party.</summary>
    public string Side(CourtCase courtCase) =>
        courtCase.LordsManId == courtCase.LordId ? "his own cause" : "his man " + _names.Patron(courtCase.LordsManId);

    public string Judgement(CourtCase courtCase, CaseStakes stakes, string? patronId, int perquisites)
    {
        string winner = Party(courtCase, stakes.WinnerId);
        string loser = Party(courtCase, stakes.LoserId);
        string opening = "Find for " + winner + (stakes.IsJust ? ", with whom the right lies" : ", against the right") + ": ";
        string patron = _names.Patron(patronId);
        string earns =
            stakes.IsJust ? (patronId is null ? "" : "+" + stakes.PatronFavour + " favour with " + patron + ", ") :
            stakes.IsSold && stakes.Douceur == 0 ? winner + " offers you nothing for it, but thinks the better of you, " :
            stakes.IsSold ? winner + " pays you " + stakes.Douceur + " denars and thinks the better of you, " :
            patronId is null ? "" : "no favour with " + patron + ", ";
        string sold = !stakes.IsSold ? "" :
            stakes.MakesAHabit && patronId is not null
                ? "; the shire will talk of it, and you are known to be corrupt in this office: " + stakes.PatronFavour + " favour with " + patron
                : "; the shire will talk of it";
        string lost = stakes.LoserId is null ? "" : "; " + loser + " thinks the less of you";

        return opening + earns + perquisites + " denars from the office" + lost + sold + Lord(courtCase, stakes) + ".";
    }

    private string Lord(CourtCase courtCase, CaseStakes stakes)
    {
        string side = courtCase.LordsManId == courtCase.LordId ? "his own cause" : "his man";

        return stakes.LordFavour > 0 ? "; " + _names.Patron(courtCase.LordId) + " sees " + side + " win: +" + stakes.LordFavour + " favour with him" :
            stakes.LordFavour < 0 ? "; " + _names.Patron(courtCase.LordId) + " sees " + side + " lose: " + stakes.LordFavour + " favour with him" :
            "";
    }

    private static string Capitalised(string text) => char.ToUpperInvariant(text[0]) + text.Substring(1);
}
