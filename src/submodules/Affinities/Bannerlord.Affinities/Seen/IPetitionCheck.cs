using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Seen;

/// <summary>Whether the player may petition for an office now, and what it would cost him.</summary>
public interface IPetitionCheck
{
    /// <summary>Why the petition would fail, in the words the Offices page uses, or null when it would succeed.</summary>
    string? WhyNot(Office office);

    int FavourSpentOn(Office office);
}

/// <summary>The player's own petitions, weighed exactly as the Offices page and the petition weigh them.</summary>
public sealed class PlayerPetitions : IPetitionCheck
{
    private readonly OfficeAffairs _officeAffairs;

    public PlayerPetitions(OfficeAffairs officeAffairs)
    {
        _officeAffairs = officeAffairs;
    }

    public string? WhyNot(Office office) => _officeAffairs.WhyNotPetition(office);

    public int FavourSpentOn(Office office) => _officeAffairs.FavourSpentOn(office);
}
