using System.Xml.Serialization;

namespace DellarteDellaGuerra.Infrastructure.Configuration.Models
{
    public class SiegeConfig
    {
        [XmlElement(ElementName = "EnableSiegeAi")]
        public bool EnableSiegeAi { get; set; } = true;

        [XmlElement(ElementName = "EnableWallCaps")]
        public bool EnableWallCaps { get; set; } = false;

        [XmlElement(ElementName = "EnableSiegeDiagnostics")]
        public bool EnableSiegeDiagnostics { get; set; }

        [XmlElement(ElementName = "WallCapConfig")]
        public WallCapConfig WallCapConfig { get; set; } = new WallCapConfig();
    }
}
