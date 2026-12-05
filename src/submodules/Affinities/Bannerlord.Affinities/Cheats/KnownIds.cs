using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common.Port;
using Bannerlord.Affinities.Domain.Jurisdiction;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// Tells a console command whether an id names anything: a house of the map, which is a clan
/// with a head, or a see that governs a shire. A command that would write or read under an id
/// that names nothing refuses instead, and its refusal gives the player's own clan id, the one
/// most easily mistaken.
/// </summary>
public sealed class KnownIds
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IHouseholds _households;
    private readonly ShireMap _shireMap;

    public KnownIds(CampaignLookup campaignLookup, IHouseholds households, ShireMap shireMap)
    {
        _campaignLookup = campaignLookup;
        _households = households;
        _shireMap = shireMap;
    }

    public bool IsHouse(string id) => _households.HeadOf(id) is not null;

    public bool IsHouseOrSee(string id) => IsHouse(id) || _shireMap.IsSee(id);

    /// <summary>What a command answers to an id that names no house.</summary>
    public string NoHouse(string id) => "No house called '" + id + "'." + OwnHouse();

    /// <summary>What a command answers to an id that names neither a house nor a see.</summary>
    public string NoHouseOrSee(string id) => "No house or see called '" + id + "'." + OwnHouse();

    private string OwnHouse() =>
        _campaignLookup.PlayerClanId is { } playerClanId ? " Your own house is '" + playerClanId + "'." : "";
}
