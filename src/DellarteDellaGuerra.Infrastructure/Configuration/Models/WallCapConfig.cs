using System.Xml.Serialization;

namespace DellarteDellaGuerra.Infrastructure.Configuration.Models
{
    public class WallCapConfig
    {
        [XmlElement(ElementName = "SquareMetresPerMan")]
        public float SquareMetresPerMan { get; set; } = 2f;

        [XmlElement(ElementName = "DefenderSquareMetresPerMan")]
        public float DefenderSquareMetresPerMan { get; set; } = 1.1f;

        [XmlElement(ElementName = "LadderTopRadius")]
        public float LadderTopRadius { get; set; } = 6f;
    }
}
