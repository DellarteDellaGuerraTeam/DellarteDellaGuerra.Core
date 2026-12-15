using System.Xml.Serialization;

namespace DellarteDellaGuerra.Infrastructure.Configuration.Models
{
    public class SiegeConfig
    {
        [XmlElement(ElementName = "EnableSiegeAi")]
        public bool EnableSiegeAi { get; set; } = true;

        [XmlElement(ElementName = "EnableAntiBlob")]
        public bool EnableAntiBlob { get; set; } = true;

        [XmlElement(ElementName = "EnableSiegeDiagnostics")]
        public bool EnableSiegeDiagnostics { get; set; }

        [XmlElement(ElementName = "AntiBlobConfig")]
        public AntiBlobConfig AntiBlobConfig { get; set; } = new AntiBlobConfig();
    }
}
