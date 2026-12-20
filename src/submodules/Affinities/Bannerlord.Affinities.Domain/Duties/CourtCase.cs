namespace Bannerlord.Affinities.Domain.Duties;

/// <summary>
/// A case at court: two houses at law over a thing, or a house against the commons of the place
/// when SecondHouseId is null. RightWithFirst says with whom the right seems to lie. LordsManId is
/// the party who wears the livery of the player's own lord, LordId; both are null when neither
/// party does, or both do. A case is made from plain ids, so a case may come from anywhere: a
/// drawn one, or a quarrel the houses brought to court.
/// </summary>
public record CourtCase(
    string FirstHouseId,
    string? SecondHouseId,
    string ThingId,
    string PlaceId,
    bool RightWithFirst,
    string? LordsManId = null,
    string? LordId = null)
{
    /// <summary>The house a judgement for the first or the second party favours, or null for the commons.</summary>
    public string? Party(bool first) => first ? FirstHouseId : SecondHouseId;
}
