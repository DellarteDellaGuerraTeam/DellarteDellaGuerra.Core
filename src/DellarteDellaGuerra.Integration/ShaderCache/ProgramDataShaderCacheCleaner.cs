using System;
using System.IO;
using System.Linq;
using DellarteDellaGuerra.Domain.ShaderCache.Ports;
using DellarteDellaGuerra.Infrastructure.ShaderCache;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;

namespace DellarteDellaGuerra.Integration.ShaderCache
{
    /// <summary>
    /// Clears the runtime shader caches the game keeps in its ProgramData folder for this mod: CoreShaders, and the
    /// terrain caches of the module this assembly was loaded from. A release is one module, scenes included.
    /// </summary>
    public sealed class ProgramDataShaderCacheCleaner : IShaderCacheCleaner
    {
        private const string ShadersFolderName = "Shaders";

        private readonly ShaderCacheFolderCleaner _shaderCacheFolderCleaner;

        public ProgramDataShaderCacheCleaner(ShaderCacheFolderCleaner shaderCacheFolderCleaner)
        {
            _shaderCacheFolderCleaner = shaderCacheFolderCleaner;
        }

        public bool ClearModShaderCaches() =>
            _shaderCacheFolderCleaner.ClearShaderCaches(ShadersFolder(), OwnModule().Id);

        // The platform helper resolves files only, so the folder is the parent of a file in it.
        private static string ShadersFolder()
        {
            PlatformFilePath anyFile = new PlatformFilePath(
                new PlatformDirectoryPath(PlatformFileType.Application, ShadersFolderName), "_");

            return Path.GetDirectoryName(Common.PlatformFileHelper.GetFileFullPath(anyFile))!;
        }

        private static ModuleInfo OwnModule()
        {
            string assemblyPath = Path.GetFullPath(typeof(ProgramDataShaderCacheCleaner).Assembly.Location);

            return ModuleHelper.GetModules().First(module => assemblyPath.StartsWith(
                Path.GetFullPath(module.FolderPath) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));
        }
    }
}
