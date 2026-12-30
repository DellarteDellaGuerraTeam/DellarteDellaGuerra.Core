using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.ShaderCache.Ports;

namespace DellarteDellaGuerra.Domain.ShaderCache
{
    /// <summary>
    /// The engine keeps the shaders it compiles at runtime per module, stamped only with the game build, and prefers
    /// them to the caches a module ships. After a mod update a player would keep the old version's shaders: a red and
    /// black campaign map, smeared models. A release asks for the caches to be cleared on its first start.
    /// </summary>
    public sealed class ClearShaderCachesOnFirstRun
    {
        private readonly IShaderCacheClearRequest _shaderCacheClearRequest;
        private readonly IShaderCacheCleaner _shaderCacheCleaner;
        private readonly ILogger _logger;

        public ClearShaderCachesOnFirstRun(IShaderCacheClearRequest shaderCacheClearRequest,
            IShaderCacheCleaner shaderCacheCleaner, ILoggerFactory loggerFactory)
        {
            _shaderCacheClearRequest = shaderCacheClearRequest;
            _shaderCacheCleaner = shaderCacheCleaner;
            _logger = loggerFactory.CreateLogger<ClearShaderCachesOnFirstRun>();
        }

        public void Run()
        {
            if (!_shaderCacheClearRequest.IsRequested())
            {
                return;
            }

            // The request stays, so a cache the engine held is tried again at the next start.
            if (!_shaderCacheCleaner.ClearModShaderCaches())
            {
                _logger.Warn("Some shader caches could not be deleted; trying again at the next start");
                return;
            }

            _shaderCacheClearRequest.MarkDone();
            _logger.Info("Shader caches cleared");
        }
    }
}
