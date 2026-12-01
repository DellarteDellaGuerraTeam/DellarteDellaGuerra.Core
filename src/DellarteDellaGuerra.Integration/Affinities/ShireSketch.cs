using System;
using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Jurisdiction;
using DellarteDellaGuerra.Domain.Titles.Model;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// A shire as the title tree draws it: the group it is named after and the seated titles in it.
/// A village liberty has no seated title: it is drawn from the villages it names. A shire that a
/// carved liberty gives villages back to names those villages beside its titles.
/// </summary>
public record ShireSketch(
    string Id,
    string Name,
    IReadOnlyList<Title> SeatedTitles,
    JurisdictionKind Kind,
    string? SeeId,
    string? SeeName,
    bool IsMarch,
    bool IsPalatinate = false)
{
    /// <summary>
    /// The villages the shire takes by name, whatever seat they are bound to: those a village
    /// liberty is made of, or those a carved liberty gives back to the shire around it.
    /// </summary>
    public IReadOnlyList<string> VillageIds { get; init; } = Array.Empty<string>();
}
