using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;

namespace Bannerlord.Affinities.Seen;

/// <summary>One line the map shows: a short label and what it says, such as "Office" and "Sheriff of Kent".</summary>
public sealed record MapLine(string Label, string Text);

/// <summary>How a house stands to the player's own: his lord, his man, or a fellow of the same livery.</summary>
public enum Circle
{
    None,
    Yourself,
    YourLord,
    YourRetainer,
    OfYourAffinity
}

/// <summary>
/// What the world can see of a house, with every id already turned into a name: its degree,
/// whose livery it wears, the houses it retains, the offices it holds (greatest first), how its
/// name for good lordship is spoken of, and how it stands to the player.
/// </summary>
public sealed record HouseFacts(
    string HouseName,
    Dignity Degree,
    bool RulesARealm,
    string? LordName,
    IReadOnlyList<string> RetainerNames,
    IReadOnlyList<string> OfficeNames,
    Repute Repute,
    Circle Circle);

/// <summary>
/// An office as the map tells of it: who holds it and whose gift it is. Refusal is filled only
/// where the player was weighed for it: null then means he may petition for it now.
/// </summary>
public sealed record OfficeHeld(
    string OfficeId,
    OfficeKind Kind,
    string OfficeName,
    string? HolderName,
    bool HeldByYou,
    string? PatronName,
    bool InYourGift,
    string? Refusal = null,
    int FavourSpent = 0)
{
    public bool IsVacant => HolderName is null;
}

/// <summary>The manors of a village: how many, how many are held of the lord by other houses, and who holds most.</summary>
public sealed record ManorsHeld(int Count, int HeldOfTheLord, string? MostHeldBy, bool IsChurchLand);

/// <summary>
/// A town, castle or village as the map tells of it: its shire and who governs it, the sheriff of
/// the shire, the officer of the place itself, and for a village its manors.
/// </summary>
public sealed record SeatFacts(
    string PlaceName,
    string ShireName,
    string Government,
    string? GovernorName,
    OfficeHeld? Sheriff,
    OfficeHeld? PlaceOfficer,
    ManorsHeld? Manors);

/// <summary>Every office of a place and of its shire, for the answer to "Ask who holds office here".</summary>
public sealed record WhoHoldsFacts(
    string PlaceName,
    string? ShireName,
    string? Government,
    string? GovernorName,
    IReadOnlyList<OfficeHeld> ShireOffices,
    IReadOnlyList<OfficeHeld> PlaceOffices);
