using System;
using System.Collections.Generic;
using System.IO;
using DellarteDellaGuerra.Domain.Common.Logging.Port;

namespace DellarteDellaGuerra.Infrastructure.ShaderCache
{
    /// <summary>
    /// Deletes, from an engine Shaders folder, CoreShaders (shared by every module, so it may hold the mod's material
    /// variants) and the given module's TerrainShaders folder (the engine names terrain caches after the module id,
    /// one subfolder per scene). Other modules' terrain caches stay.
    /// </summary>
    public sealed class ShaderCacheFolderCleaner
    {
        private readonly ILogger _logger;

        public ShaderCacheFolderCleaner(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<ShaderCacheFolderCleaner>();
        }

        /// <returns>False when a cache could not be deleted.</returns>
        public bool ClearShaderCaches(string shadersFolder, string moduleId)
        {
            bool allDeleted = true;

            foreach (string cache in FindCaches(shadersFolder, moduleId))
            {
                allDeleted &= TryDelete(cache);
            }

            return allDeleted;
        }

        private static List<string> FindCaches(string shadersFolder, string moduleId)
        {
            List<string> caches = new List<string>
            {
                Path.Combine(shadersFolder, "CoreShaders"),
                Path.Combine(shadersFolder, "TerrainShaders", moduleId)
            };

            return caches.FindAll(Directory.Exists);
        }

        private bool TryDelete(string cache)
        {
            try
            {
                Directory.Delete(cache, true);
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                _logger.Warn($"Could not delete shader cache {cache}", exception);
                return false;
            }

            _logger.Info($"Shader cache deleted: {cache}");
            return true;
        }
    }
}
