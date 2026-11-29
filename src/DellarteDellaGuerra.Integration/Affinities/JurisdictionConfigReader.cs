using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Infrastructure.Utils;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// Reads "jurisdictions.config.xml" from the mod's config folder. A missing or broken file leaves
/// every shire royal, which is logged.
/// </summary>
public sealed class JurisdictionConfigReader
{
    private const string ConfigFileName = "jurisdictions.config.xml";

    private readonly ILogger _logger;
    private readonly JurisdictionParser _jurisdictionParser;

    public JurisdictionConfigReader(ILoggerFactory loggerFactory, JurisdictionParser jurisdictionParser)
    {
        _logger = loggerFactory.CreateLogger<JurisdictionConfigReader>();
        _jurisdictionParser = jurisdictionParser;
    }

    public IReadOnlyList<Jurisdiction> Load()
    {
        string? configFilePath = ResourceLocator.GetConfigurationFilePath(ConfigFileName);

        if (configFilePath is null)
        {
            _logger.Warn($"Could not find config file {ConfigFileName}");
            return Array.Empty<Jurisdiction>();
        }

        try
        {
            using var stream = new FileStream(configFilePath, FileMode.Open, FileAccess.Read);
            return _jurisdictionParser.Parse(stream);
        }
        catch (Exception e) when (e is InvalidOperationException || e is XmlException || e is IOException || e is FormatException)
        {
            _logger.Error($"Failed to read config file {ConfigFileName}: {e.Message}", e);
            return Array.Empty<Jurisdiction>();
        }
    }
}
