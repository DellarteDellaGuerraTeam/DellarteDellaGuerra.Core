using System;
using System.IO;
using System.Xml;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Infrastructure.Utils;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// Reads "jurisdictions.config.xml" from the mod's config folder. A missing or broken file leaves
/// every shire royal and draws no village liberty, which is logged, and what is handed back says
/// that it is not the file as written.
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

    public JurisdictionConfig Load()
    {
        string? configFilePath = ResourceLocator.GetConfigurationFilePath(ConfigFileName);

        if (configFilePath is null)
        {
            _logger.Warn($"Could not find config file {ConfigFileName}");
            return NothingConfigured();
        }

        try
        {
            using var stream = new FileStream(configFilePath, FileMode.Open, FileAccess.Read);
            return _jurisdictionParser.Parse(stream);
        }
        catch (Exception e) when (e is InvalidOperationException || e is XmlException || e is IOException || e is FormatException)
        {
            _logger.Error($"Failed to read config file {ConfigFileName}: {e.Message}", e);
            return NothingConfigured();
        }
    }

    private JurisdictionConfig NothingConfigured() =>
        new(Array.Empty<Jurisdiction>(), Array.Empty<VillageLiberty>(), IsAsWritten: false);
}
