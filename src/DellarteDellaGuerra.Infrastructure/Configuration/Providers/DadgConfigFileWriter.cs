using System.IO;
using System.Text;
using System.Xml;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Utils;

namespace DellarteDellaGuerra.Infrastructure.Configuration.Providers
{
    /// <summary>
    /// Writes a configuration back to dadg.config.xml, changing only the values that differ. The file
    /// watcher then reloads it, as it does after a hand edit.
    /// </summary>
    public sealed class DadgConfigFileWriter
    {
        private const string ConfigFileName = "dadg.config.xml";
        private readonly DadgConfigXmlMerger _dadgConfigXmlMerger;
        private readonly ILogger _logger;

        public DadgConfigFileWriter(DadgConfigXmlMerger dadgConfigXmlMerger, ILoggerFactory loggerFactory)
        {
            _dadgConfigXmlMerger = dadgConfigXmlMerger;
            _logger = loggerFactory.CreateLogger<DadgConfigFileWriter>();
        }

        public void Save(DadgConfig config)
        {
            string? configFilePath = ResourceLocator.GetConfigurationFilePath(ConfigFileName);

            if (configFilePath is null)
            {
                _logger.Warn($"Could not find {ConfigFileName}; the settings were not saved");
                return;
            }

            try
            {
                string? merged = _dadgConfigXmlMerger.Merge(File.ReadAllText(configFilePath), config);

                if (merged is not null)
                {
                    File.WriteAllText(configFilePath, merged, new UTF8Encoding(false));
                }
            }
            catch (IOException e)
            {
                _logger.Error($"Failed to write {configFilePath}: {e}");
            }
            catch (XmlException e)
            {
                _logger.Error($"Failed to parse {configFilePath}; the settings were not saved: {e.Message}");
            }
        }
    }
}
