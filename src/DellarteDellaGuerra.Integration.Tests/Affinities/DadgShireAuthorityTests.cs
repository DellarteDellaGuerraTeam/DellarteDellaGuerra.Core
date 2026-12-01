using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Integration.Affinities;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

public sealed class DadgShireAuthorityTests
{
    private sealed class SilentLoggerFactory : ILoggerFactory
    {
        public ILogger CreateLogger<T>() => new SilentLogger();
    }

    private sealed class SilentLogger : ILogger
    {
        public void Debug(string message, Exception? exception = null)
        {
        }

        public void Info(string message, Exception? exception = null)
        {
        }

        public void Warn(string message, Exception? exception = null)
        {
        }

        public void Error(string message, Exception? exception = null)
        {
        }

        public void Fatal(string message, Exception? exception = null)
        {
        }
    }

    private readonly JurisdictionParser _jurisdictionParser = new();

    [Fact]
    public void IsAuthoritative_IsTrue_WhenTheJurisdictionsAreAsTheFileHasThem()
    {
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("<Jurisdictions />"));

        DadgShireProvider dadgShireProvider = ProviderOf(_jurisdictionParser.Parse(stream));

        Assert.True(dadgShireProvider.IsAuthoritative());
    }

    [Fact]
    public void IsAuthoritative_IsFalse_WhenNothingStandsInForAFileThatCouldNotBeRead()
    {
        var nothingConfigured = new JurisdictionConfig(
            Array.Empty<Jurisdiction>(), Array.Empty<VillageLiberty>(), IsAsWritten: false);

        DadgShireProvider dadgShireProvider = ProviderOf(nothingConfigured);

        Assert.False(dadgShireProvider.IsAuthoritative());
    }

    private static DadgShireProvider ProviderOf(JurisdictionConfig jurisdictionConfig) =>
        new(
            new ShireLayout(new FakeFeudalStructure(), new FakeTitleRepository(), jurisdictionConfig),
            new FakeGenealogy(),
            new SilentLoggerFactory());
}
