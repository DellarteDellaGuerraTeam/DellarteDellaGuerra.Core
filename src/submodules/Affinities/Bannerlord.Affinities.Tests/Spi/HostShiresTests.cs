using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Spi;
using Xunit;

namespace Bannerlord.Affinities.Tests.SpiTests;

public class HostShiresTests
{
    private sealed class KeptDrawing : IShireProvider, IShireDrawing
    {
        public int Forgotten { get; private set; }

        public IReadOnlyList<Shire> GetShires() => Array.Empty<Shire>();

        public void Forget() => Forgotten++;
    }

    private sealed class FreshEveryTime : IShireProvider
    {
        public IReadOnlyList<Shire> GetShires() => Array.Empty<Shire>();
    }

    private sealed class DrawnPlain : IShireProvider, IShireAuthority
    {
        public bool ReadItsConfiguration { get; set; }

        public IReadOnlyList<Shire> GetShires() => Array.Empty<Shire>();

        public bool IsAuthoritative() => ReadItsConfiguration;
    }

    [Fact]
    public void IsAuthoritative_IsTrue_WhenNoHostDrawsTheShires()
    {
        var hostShires = new HostShires(new FiefShireProvider());

        Assert.True(hostShires.IsAuthoritative());
    }

    [Fact]
    public void IsAuthoritative_IsTrue_WhenTheHostDoesNotSay()
    {
        var hostShires = new HostShires(new FiefShireProvider());
        hostShires.Set(new FreshEveryTime());

        Assert.True(hostShires.IsAuthoritative());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IsAuthoritative_IsWhatTheHostSays_WhenItSays(bool readItsConfiguration)
    {
        var hostShires = new HostShires(new FiefShireProvider());
        hostShires.Set(new DrawnPlain { ReadItsConfiguration = readItsConfiguration });

        Assert.Equal(readItsConfiguration, hostShires.IsAuthoritative());
    }

    [Fact]
    public void Forget_TellsTheHostToForgetItsDrawing_WhenTheHostKeepsOne()
    {
        var host = new KeptDrawing();
        var hostShires = new HostShires(new FiefShireProvider());
        hostShires.Set(host);

        hostShires.Forget();

        Assert.Equal(1, host.Forgotten);
    }

    [Fact]
    public void Forget_LeavesAHostAlone_ThatKeepsNoDrawing()
    {
        var hostShires = new HostShires(new FiefShireProvider());
        hostShires.Set(new FreshEveryTime());

        hostShires.Forget();

        Assert.Empty(hostShires.GetShires());
    }

    [Fact]
    public void Forget_IsSafe_WhenNoHostDrawsTheShires()
    {
        var hostShires = new HostShires(new FiefShireProvider());

        hostShires.Forget();

        Assert.Empty(hostShires.GetShires());
    }
}
