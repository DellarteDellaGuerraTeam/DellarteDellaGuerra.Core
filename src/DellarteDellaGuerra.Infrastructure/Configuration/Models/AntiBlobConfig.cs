using System.Xml.Serialization;

namespace DellarteDellaGuerra.Infrastructure.Configuration.Models
{
    public class AntiBlobConfig
    {
        [XmlElement(ElementName = "SquareMetresPerMan")]
        public float SquareMetresPerMan { get; set; } = 3.5f;

        [XmlElement(ElementName = "LadderTopRadius")]
        public float LadderTopRadius { get; set; } = 6f;
    }
}
