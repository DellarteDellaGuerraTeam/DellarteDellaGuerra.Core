using System;
using System.IO;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;
using DellarteDellaGuerra.Infrastructure.ShaderCache;
using DellarteDellaGuerra.Infrastructure.Tests.Configuration;

namespace DellarteDellaGuerra.Infrastructure.Tests.ShaderCache
{
    public sealed class ConfigShaderCacheClearRequestTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void IsRequested_FollowsTheConfigValue(bool value)
        {
            DadgConfig config = new DadgConfig { ClearShaderCache = value };

            Assert.Equal(value, CreateRequest(config).IsRequested());
        }

        [Fact]
        public void IsRequested_NoConfigLoaded_IsFalse()
        {
            Assert.False(CreateRequest(null).IsRequested());
        }

        [Fact]
        public void ConfigWithoutTheElement_DoesNotRequest()
        {
            string file = Path.Combine(Path.GetTempPath(), "dadg-config-" + Guid.NewGuid() + ".xml");
            File.WriteAllText(file, "<DadgConfiguration><EnableFemaleFighters>false</EnableFemaleFighters></DadgConfiguration>");

            try
            {
                Assert.False(new DadgConfigFileReader().Read(file).ClearShaderCache);
            }
            finally
            {
                File.Delete(file);
            }
        }

        private static ConfigShaderCacheClearRequest CreateRequest(DadgConfig? config) =>
            new ConfigShaderCacheClearRequest(new FixedConfiguration(config),
                new DadgConfigFileWriter(new DadgConfigXmlMerger(), new FakeLoggerFactory()));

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
