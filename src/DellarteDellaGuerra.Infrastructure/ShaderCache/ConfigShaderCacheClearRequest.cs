using DellarteDellaGuerra.Domain.ShaderCache.Ports;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;

namespace DellarteDellaGuerra.Infrastructure.ShaderCache
{
    /// <summary>
    /// The ClearShaderCache value of dadg.config.xml. A release ships it on; once the caches are cleared it
    /// is written back off. The MCM page can turn it on again.
    /// </summary>
    public sealed class ConfigShaderCacheClearRequest : IShaderCacheClearRequest
    {
        private readonly IConfigurationProvider<DadgConfig> _configurationProvider;
        private readonly DadgConfigFileWriter _dadgConfigFileWriter;

        public ConfigShaderCacheClearRequest(IConfigurationProvider<DadgConfig> configurationProvider,
            DadgConfigFileWriter dadgConfigFileWriter)
        {
            _configurationProvider = configurationProvider;
            _dadgConfigFileWriter = dadgConfigFileWriter;
        }

        public bool IsRequested() => _configurationProvider.Config?.ClearShaderCache == true;

        public void MarkDone()
        {
            DadgConfig? config = _configurationProvider.Config;

            if (config is null)
            {
                return;
            }

            config.ClearShaderCache = false;
            _dadgConfigFileWriter.Save(config);
        }
    }
}
