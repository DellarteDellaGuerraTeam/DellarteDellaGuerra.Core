using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Bannerlord.Affinities.Domain.Jurisdiction;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>Parses the jurisdictions configuration XML.</summary>
public sealed class JurisdictionParser
{
    /// <exception cref="InvalidOperationException">
    /// An entry is missing its title, names an unknown kind, or is a see without an id. A village
    /// liberty has no id, no see or no village, or shares its id or a village with another.
    /// </exception>
    public JurisdictionConfig Parse(Stream stream)
    {
        XElement root = XDocument.Load(stream).Root
            ?? throw new InvalidOperationException("The jurisdictions configuration has no root element");
        List<VillageLiberty> villageLiberties = root.Elements("VillageLiberty").Select(ReadLiberty).ToList();

        RefuseWhatIsWrittenTwice(villageLiberties);

        return new JurisdictionConfig(root.Elements("Jurisdiction").Select(Read).ToList(), villageLiberties);
    }

    private Jurisdiction Read(XElement element)
    {
        string titleId = (string?)element.Attribute("titleId")
            ?? throw new InvalidOperationException("A jurisdiction has no titleId");
        string kindName = (string?)element.Attribute("kind") ?? nameof(JurisdictionKind.Royal);

        if (!Enum.TryParse(kindName, out JurisdictionKind kind) || !Enum.IsDefined(typeof(JurisdictionKind), kind))
        {
            throw new InvalidOperationException($"Unknown kind '{kindName}' on jurisdiction '{titleId}'");
        }

        string? seeId = (string?)element.Attribute("seeId");

        if (kind == JurisdictionKind.Ecclesiastical && string.IsNullOrEmpty(seeId))
        {
            throw new InvalidOperationException($"Ecclesiastical jurisdiction '{titleId}' has no seeId");
        }

        return new Jurisdiction(
            titleId,
            kind,
            seeId,
            (string?)element.Attribute("seeName"),
            (bool?)element.Attribute("march") ?? false,
            (bool?)element.Attribute("palatinate") ?? false);
    }

    private VillageLiberty ReadLiberty(XElement element)
    {
        string id = Written(element, "id") ?? throw new InvalidOperationException("A village liberty has no id");
        string seeId = Written(element, "seeId")
            ?? throw new InvalidOperationException($"Village liberty '{id}' has no seeId");

        // The villages are written as one list, with commas between their ids.
        List<string> villageIds = (Written(element, "villages") ?? string.Empty)
            .Split(',')
            .Select(villageId => villageId.Trim())
            .Where(villageId => villageId.Length > 0)
            .ToList();

        if (villageIds.Count == 0)
        {
            throw new InvalidOperationException($"Village liberty '{id}' names no village");
        }

        return new VillageLiberty(id, Written(element, "name") ?? id, seeId, Written(element, "seeName"), villageIds);
    }

    private void RefuseWhatIsWrittenTwice(IReadOnlyList<VillageLiberty> villageLiberties)
    {
        string? sharedId = FirstRepeated(villageLiberties.Select(liberty => liberty.Id));

        if (sharedId is not null)
        {
            throw new InvalidOperationException($"Two village liberties have the id '{sharedId}'");
        }

        string? sharedVillageId = FirstRepeated(villageLiberties.SelectMany(liberty => liberty.VillageIds));

        if (sharedVillageId is not null)
        {
            throw new InvalidOperationException(
                $"The village '{sharedVillageId}' is named twice among the village liberties");
        }
    }

    private string? FirstRepeated(IEnumerable<string> ids)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);

        return ids.FirstOrDefault(id => !seen.Add(id));
    }

    /// <summary>What the attribute says, or null when it is absent or blank.</summary>
    private string? Written(XElement element, string attribute)
    {
        string? value = (string?)element.Attribute(attribute);

        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
