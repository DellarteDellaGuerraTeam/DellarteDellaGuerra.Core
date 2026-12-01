using System.Collections.Generic;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// A church liberty made of villages alone, as configured. The map gives it no title of its own:
/// its villages are bound to a lay lord's town or castle. The liberty takes them out of that
/// seat's shire and is a shire by itself. SeeId is the patron id of the see that governs it and
/// SeeName the name the player reads.
/// </summary>
public record VillageLiberty(string Id, string Name, string SeeId, string? SeeName, IReadOnlyList<string> VillageIds);
