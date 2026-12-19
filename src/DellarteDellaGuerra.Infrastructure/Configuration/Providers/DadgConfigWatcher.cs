using System;
using System.IO;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Utils;

namespace DellarteDellaGuerra.Infrastructure.Configuration.Providers
{
    /**
     * <summary>
     *  Detects changes in the mod's configuration file and updates the in-memory configuration accordingly.
     *  <br/>
     *  <br/>
     * The configuration file is expected to be named "dadg.config.xml" and should be located in the mod's root config folder.
     * </summary>
     */
    public class DadgConfigWatcher : IConfigurationProvider<DadgConfig>
    {
        private const string ConfigFileName = "dadg.config.xml";
        private readonly ILogger _logger;
        private readonly DadgConfigFileReader _dadgConfigFileReader;
        private readonly FileSystemWatcher? _configWatcher;
        private DadgConfig? _config;

        public DadgConfigWatcher(ILoggerFactory loggerFactory, DadgConfigFileReader dadgConfigFileReader)
        {
            _logger = loggerFactory.CreateLogger<DadgConfigWatcher>();
            _dadgConfigFileReader = dadgConfigFileReader;
            _configWatcher = InitialiseConfigWatcher();
        }

        /**
         * <summary>
         * Gets the mod's configuration.
         * </summary>
         * 
         */
        public DadgConfig? Config => _config;

        /**
         * <summary>
         * Disposes of the configuration watcher.
         * </summary>
         */
        public void Destroy()
        {
            _configWatcher?.Dispose();
        }

        private FileSystemWatcher? InitialiseConfigWatcher()
        {
            string? configFolderPath = ResourceLocator.GetConfigurationFolderPath();
            if (configFolderPath == null)
            {
                _logger.Warn("No configuration folder found");
                return null;
            }
            var watcher = new FileSystemWatcher
            {
                Path = configFolderPath,
                Filter = ConfigFileName,
                // FileName too: editors that save by writing a temporary file and renaming it over the
                // config (JetBrains "safe write", sed -i) raise only a rename.
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName,
                EnableRaisingEvents = true
            };
            watcher.Changed += OnConfigChanged;
            watcher.Created += OnConfigChanged;
            watcher.Renamed += OnConfigChanged;
            LoadConfig();
            return watcher;
        }

        private void OnConfigChanged(object sender, FileSystemEventArgs e)
        {
            LoadConfig();
        }

        private void LoadConfig()
        {
            // Config file exists as a change was detected 
            string? configFilePath = ResourceLocator.GetConfigurationFilePath(ConfigFileName)!;

            if (configFilePath is null)
            {
                _logger.Warn($"Could not find config file {configFilePath}");
                return;
            }
            
            try
            {
                _config = _dadgConfigFileReader.Read(configFilePath);
            }
            catch (InvalidOperationException e)
            {
                _logger.Error($"Failed to parse config file: {e.InnerException}");
            }
            catch (IOException e)
            {
                _logger.Error($"Failed to read config file: {e}");
            }
        }
    }    
}

