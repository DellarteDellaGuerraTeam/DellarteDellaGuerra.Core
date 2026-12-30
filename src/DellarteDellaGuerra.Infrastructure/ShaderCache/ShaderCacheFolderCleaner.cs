using System;
using System.IO;
using DellarteDellaGuerra.Domain.Common.Logging.Port;

namespace DellarteDellaGuerra.Infrastructure.ShaderCache
{
    /// <summary>
    /// Clears, in an engine Shaders folder, CoreShaders (shared by every module, so it may hold the mod's material
    /// variants) and the given module's TerrainShaders folder (the engine names terrain caches after the module id,
    /// one subfolder per scene). Other modules' terrain caches stay.
    /// </summary>
    public sealed class ShaderCacheFolderCleaner
    {
        private const string MappingFileName = "shader_mapping.bin";
        private const int RuntimeMappingFormat = 0x784;

        private readonly ILogger _logger;

        public ShaderCacheFolderCleaner(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<ShaderCacheFolderCleaner>();
        }

        /// <returns>False when a cache could not be cleared.</returns>
        public bool ClearShaderCaches(string shadersFolder, string moduleId)
        {
            bool coreCleared = TryClear(Path.Combine(shadersFolder, "CoreShaders"), ClearCoreShaders);
            bool terrainCleared = TryClear(Path.Combine(shadersFolder, "TerrainShaders", moduleId),
                folder => Directory.Delete(folder, true));

            return coreCleared && terrainCleared;
        }

        private bool TryClear(string cache, Action<string> clear)
        {
            if (!Directory.Exists(cache))
            {
                return true;
            }

            try
            {
                clear(cache);
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                _logger.Warn($"Could not clear shader cache {cache}", exception);
                return false;
            }

            _logger.Info($"Shader cache cleared: {cache}");
            return true;
        }

        // The engine has read CoreShaders before any mod code runs. Left as its own clean leaves it, the mapping cut to
        // its header (format, game build, module list) and no compiled shaders, it saves what it compiles this session.
        // A mapping in another format means another engine version: then the folder goes and the engine makes a new one.
        private static void ClearCoreShaders(string coreShaders)
        {
            string[] mappings = Directory.GetFiles(coreShaders, MappingFileName, SearchOption.AllDirectories);

            foreach (string mapping in mappings)
            {
                if (HeaderLength(File.ReadAllBytes(mapping)) is null)
                {
                    Directory.Delete(coreShaders, true);
                    return;
                }
            }

            foreach (string mapping in mappings)
            {
                byte[] bytes = File.ReadAllBytes(mapping);
                byte[] header = new byte[HeaderLength(bytes)!.Value];
                Array.Copy(bytes, header, header.Length);
                File.WriteAllBytes(mapping, header);
            }

            foreach (string shader in Directory.GetFiles(coreShaders, "*.sacx", SearchOption.AllDirectories))
            {
                File.Delete(shader);
            }
        }

        // u32 format, then the game build and the module list, each a u32 length and its bytes.
        private static int? HeaderLength(byte[] mapping)
        {
            if (mapping.Length < 8 || BitConverter.ToInt32(mapping, 0) != RuntimeMappingFormat)
            {
                return null;
            }

            long moduleListAt = 8L + BitConverter.ToUInt32(mapping, 4);

            if (moduleListAt + 4 > mapping.Length)
            {
                return null;
            }

            long length = moduleListAt + 4 + BitConverter.ToUInt32(mapping, (int)moduleListAt);

            return length <= mapping.Length ? (int)length : null;
        }
    }
}
