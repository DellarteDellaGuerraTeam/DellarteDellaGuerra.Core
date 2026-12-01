using System.Collections.Generic;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// What the jurisdictions file says: how the groups of titles are governed, and the church
/// liberties that are made of villages.
/// </summary>
public record JurisdictionConfig(
    IReadOnlyList<Jurisdiction> Jurisdictions, IReadOnlyList<VillageLiberty> VillageLiberties);
