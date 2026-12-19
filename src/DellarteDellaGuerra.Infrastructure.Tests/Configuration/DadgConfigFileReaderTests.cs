using System.Text;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;

namespace DellarteDellaGuerra.Infrastructure.Tests.Configuration;

public sealed class DadgConfigFileReaderTests : IDisposable
{
    private const string Config =
        "<DadgConfiguration><EnableFemaleFighters>true</EnableFemaleFighters></DadgConfiguration>";

    private readonly DadgConfigFileReader _dadgConfigFileReader = new();
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"dadg.config.{Guid.NewGuid():N}.xml");

    public void Dispose() => File.Delete(_path);

    [Fact]
    public void Read_ReturnsTheFilesConfiguration()
    {
        File.WriteAllText(_path, Config);

        DadgConfig config = _dadgConfigFileReader.Read(_path);

        Assert.True(config.EnableFemaleFighters);
    }

    [Fact]
    public async Task Read_WaitsForAWriterThatStillHoldsTheFile()
    {
        FileStream writer = HoldForWriting(Config);
        Task release = Task.Delay(150).ContinueWith(_ => writer.Dispose());

        DadgConfig config = _dadgConfigFileReader.Read(_path);

        await release;
        Assert.True(config.EnableFemaleFighters);
    }

    [Fact]
    public void Read_GivesUpWhenTheFileStaysLocked()
    {
        using FileStream writer = HoldForWriting(Config);

        Assert.ThrowsAny<IOException>(() => _dadgConfigFileReader.Read(_path));
    }

    [Fact]
    public void Read_FailsAtOnceWhenThereIsNoFile()
    {
        Assert.Throws<FileNotFoundException>(() => _dadgConfigFileReader.Read(_path));
    }

    // Opens the file the way File.WriteAllText does: write access, others may only read.
    private FileStream HoldForWriting(string text)
    {
        var stream = new FileStream(_path, FileMode.Create, FileAccess.Write, FileShare.Read);
        byte[] bytes = Encoding.UTF8.GetBytes(text);
        stream.Write(bytes, 0, bytes.Length);
        stream.Flush();

        return stream;
    }
}
