using System.Collections.Generic;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// What the jurisdictions file says: how the groups of titles are governed, and the church
/// liberties that are made of villages. It is as written when the file was read; it is not when
/// the file could not be read and nothing stands in its place.
/// </summary>
public record JurisdictionConfig(
    IReadOnlyList<Jurisdiction> Jurisdictions, IReadOnlyList<VillageLiberty> VillageLiberties, bool IsAsWritten = true);
