using System;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.ShaderCache;
using DellarteDellaGuerra.Domain.ShaderCache.Ports;

namespace DellarteDellaGuerra.Domain.Tests.ShaderCache
{
    public class ClearShaderCachesOnFirstRunTests
    {
        [Fact]
        public void Run_NotRequested_LeavesCachesAlone()
        {
            FakeRequest request = new FakeRequest(isRequested: false);
            FakeCleaner cleaner = new FakeCleaner(succeeds: true);

            CreateUseCase(request, cleaner).Run();

            Assert.Equal(0, cleaner.Calls);
        }

        [Fact]
        public void Run_Requested_ClearsCachesAndWithdrawsRequest()
        {
            FakeRequest request = new FakeRequest(isRequested: true);
            FakeCleaner cleaner = new FakeCleaner(succeeds: true);

            CreateUseCase(request, cleaner).Run();

            Assert.Equal(1, cleaner.Calls);
            Assert.False(request.IsRequested());
        }

        [Fact]
        public void Run_CacheCouldNotBeDeleted_KeepsRequestForNextStart()
        {
            FakeRequest request = new FakeRequest(isRequested: true);
            FakeCleaner cleaner = new FakeCleaner(succeeds: false);

            CreateUseCase(request, cleaner).Run();

            Assert.True(request.IsRequested());
        }

        [Fact]
        public void Run_SecondStart_ClearsOnlyOnce()
        {
            FakeRequest request = new FakeRequest(isRequested: true);
            FakeCleaner cleaner = new FakeCleaner(succeeds: true);
            ClearShaderCachesOnFirstRun useCase = CreateUseCase(request, cleaner);

            useCase.Run();
            useCase.Run();

            Assert.Equal(1, cleaner.Calls);
        }

        private static ClearShaderCachesOnFirstRun CreateUseCase(FakeRequest request, FakeCleaner cleaner) =>
            new ClearShaderCachesOnFirstRun(request, cleaner, new FakeLoggerFactory());

        private sealed class FakeRequest : IShaderCacheClearRequest
        {
            private bool _isRequested;

            public FakeRequest(bool isRequested)
            {
                _isRequested = isRequested;
            }

            public bool IsRequested() => _isRequested;

            public void MarkDone()
            {
                _isRequested = false;
            }
        }

        private sealed class FakeCleaner : IShaderCacheCleaner
        {
            private readonly bool _succeeds;

            public FakeCleaner(bool succeeds)
            {
                _succeeds = succeeds;
            }

            public int Calls { get; private set; }

            public bool ClearModShaderCaches()
            {
                Calls++;
                return _succeeds;
            }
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
