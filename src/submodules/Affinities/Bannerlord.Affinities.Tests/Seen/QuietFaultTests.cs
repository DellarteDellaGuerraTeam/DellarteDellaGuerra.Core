using Bannerlord.Affinities.Seen;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Bannerlord.Affinities.Tests.SeenTests;

public class QuietFaultTests
{
    private readonly CountingLogger _logger = new();
    private readonly QuietFault _quietFault;

    public QuietFaultTests()
    {
        _quietFault = new QuietFault(_logger);
    }

    [Fact]
    public void Run_ShowsNothing_WhenTheWorkFails()
    {
        string shown = _quietFault.Run<string>("the party hover", () => throw new InvalidOperationException(), "nothing");

        Assert.Equal("nothing", shown);
    }

    [Fact]
    public void Run_LogsAFaultOncePerHook_HoweverOftenItFails()
    {
        for (int hover = 0; hover < 3; hover++)
        {
            _quietFault.Run<string>("the party hover", () => throw new InvalidOperationException(), "");
        }

        _quietFault.Run<string>("the settlement hover", () => throw new InvalidOperationException(), "");

        Assert.Equal(2, _logger.Errors);
    }

    [Fact]
    public void Run_ShowsWhatTheWorkGives_WhenItWorks()
    {
        Assert.Equal("lines", _quietFault.Run("the party hover", () => "lines", "nothing"));
    }

    private sealed class CountingLogger : ILogger<QuietFault>
    {
        public int Errors { get; private set; }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel == LogLevel.Error)
            {
                Errors++;
            }
        }
    }
}
