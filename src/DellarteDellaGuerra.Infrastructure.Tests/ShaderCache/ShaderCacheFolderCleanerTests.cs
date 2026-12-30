using System;
using System.IO;
using System.Text;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Infrastructure.ShaderCache;

namespace DellarteDellaGuerra.Infrastructure.Tests.ShaderCache
{
    public sealed class ShaderCacheFolderCleanerTests : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), "dadg-shader-cache-" + Guid.NewGuid());

        [Fact]
        public void CutsCoreShadersMappingToItsHeaderAndDeletesItsShaders()
        {
            byte[] header = MappingHeader("125802", "Native;DellarteDellaGuerra");
            string mapping = Write("Shaders/CoreShaders/D3D11/shader_mapping.bin", Concat(header, new byte[] { 1, 2, 3 }));
            string shader = Touch("Shaders/CoreShaders/D3D11/1029v.sacx");

            bool cleared = Clear("TheMod");

            Assert.True(cleared);
            Assert.Equal(header, File.ReadAllBytes(mapping));
            Assert.False(File.Exists(shader));
        }

        [Fact]
        public void UnknownMappingFormat_DeletesCoreShadersAndTheModulesTerrainCachesOnly()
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

        private string Touch(string relativePath) => Write(relativePath, new byte[] { (byte)'x' });

        private string Write(string relativePath, byte[] bytes)
        {
            string path = InRoot(relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path, bytes);
            return path;
        }

        private static byte[] MappingHeader(string gameBuild, string modules)
        {
            byte[] build = Encoding.ASCII.GetBytes(gameBuild);
            byte[] moduleList = Encoding.ASCII.GetBytes(modules);

            return Concat(BitConverter.GetBytes(0x784), BitConverter.GetBytes(build.Length), build,
                BitConverter.GetBytes(moduleList.Length), moduleList);
        }

        private static byte[] Concat(params byte[][] parts)
        {
            using MemoryStream stream = new MemoryStream();
            foreach (byte[] part in parts)
            {
                stream.Write(part, 0, part.Length);
            }

            return stream.ToArray();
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
