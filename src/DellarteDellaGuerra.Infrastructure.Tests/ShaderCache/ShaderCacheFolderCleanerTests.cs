using System;
using System.IO;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Infrastructure.ShaderCache;

namespace DellarteDellaGuerra.Infrastructure.Tests.ShaderCache
{
    public sealed class ShaderCacheFolderCleanerTests : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), "dadg-shader-cache-" + Guid.NewGuid());

        [Fact]
        public void DeletesCoreShadersAndTheModulesTerrainCachesOnly()
        {
            Touch("Shaders/CoreShaders/D3D11/shader_mapping.bin");
            Touch("Shaders/TerrainShaders/TheMod/Main_map/D3D11/shader_mapping.bin");
            Touch("Shaders/TerrainShaders/TheMod/town_a/D3D11/shader_mapping.bin");
            string otherModule = Touch("Shaders/TerrainShaders/SandBox/town_a/D3D11/shader_mapping.bin");

            bool cleared = Clear("TheMod");

            Assert.True(cleared);
            Assert.False(Directory.Exists(InRoot("Shaders/CoreShaders")));
            Assert.False(Directory.Exists(InRoot("Shaders/TerrainShaders/TheMod")));
            Assert.True(File.Exists(otherModule));
        }

        [Fact]
        public void NoCaches_Succeeds()
        {
            Assert.True(Clear("TheMod"));
        }

        [Fact]
        public void FileHeldOpen_ReportsFailure()
        {
            string held = Touch("Shaders/CoreShaders/D3D11/shader_mapping.bin");

            bool cleared;
            using (new FileStream(held, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                cleared = Clear("TheMod");
            }

            Assert.False(cleared);
        }

        public void Dispose()
        {
            if (Directory.Exists(_root))
            {
                Directory.Delete(_root, true);
            }
        }

        private bool Clear(string moduleId) =>
            new ShaderCacheFolderCleaner(new FakeLoggerFactory()).ClearShaderCaches(InRoot("Shaders"), moduleId);

        private string InRoot(string relativePath) => Path.Combine(_root, relativePath);

        private string Touch(string relativePath)
        {
            string path = InRoot(relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, "x");
            return path;
        }

        private sealed class FakeLoggerFactory : ILoggerFactory
        {
            public ILogger CreateLogger<T>() => new FakeLogger();
        }

        private sealed class FakeLogger : ILogger
        {
            public void Debug(string message, Exception? exception = null) { }
            public void Info(string message, Exception? exception = null) { }
            public void Warn(string message, Exception? exception = null) { }
            public void Error(string message, Exception? exception = null) { }
            public void Fatal(string message, Exception? exception = null) { }
        }
    }
}
