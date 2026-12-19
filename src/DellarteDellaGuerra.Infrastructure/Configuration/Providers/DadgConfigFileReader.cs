using System.IO;
using System.Threading;
using System.Xml.Serialization;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;

namespace DellarteDellaGuerra.Infrastructure.Configuration.Providers
{
    /// <summary>
    /// Reads dadg.config.xml once whoever is writing it has finished. A change notification arrives
    /// while the writer still holds the file, so a failed open is retried for a short while; the file is
    /// opened without sharing write access, so a half-written file is never read.
    /// </summary>
    public sealed class DadgConfigFileReader
    {
        private const int Attempts = 10;
        private const int RetryDelayMilliseconds = 50;
        private static readonly XmlSerializer Serialiser = new XmlSerializer(typeof(DadgConfig));

        /// <exception cref="IOException">The file stayed locked, or could not be read.</exception>
        /// <exception cref="System.InvalidOperationException">The file is not a valid configuration.</exception>
        public DadgConfig Read(string configFilePath)
        {
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    using var stream = new FileStream(configFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);

                    return (DadgConfig)Serialiser.Deserialize(stream);
                }
                catch (IOException) when (attempt < Attempts && File.Exists(configFilePath))
                {
                    Thread.Sleep(RetryDelayMilliseconds);
                }
            }
        }
    }
}
