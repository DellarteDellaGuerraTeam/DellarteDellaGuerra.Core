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
    /// <exception cref="InvalidOperationException">An entry is missing its title, names an unknown kind, or is a see without an id.</exception>
    public IReadOnlyList<Jurisdiction> Parse(Stream stream)
    {
        XElement root = XDocument.Load(stream).Root
            ?? throw new InvalidOperationException("The jurisdictions configuration has no root element");

        return root.Elements("Jurisdiction").Select(Read).ToList();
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
}
