using System.Xml.Serialization;

namespace DellarteDellaGuerra.Infrastructure.Configuration.Models
{
    public class PrivateWarConfig
    {
        // Whether the private-war mechanism is wired at all. Off, a save's ongoing wars are dropped.
        [XmlElement(ElementName = "EnablePrivateWars")]
        public bool EnablePrivateWars { get; set; } = true;

        // Whether claim pressure declares new private wars. Off unless dadg.config.xml turns it on:
        // wars already running still conclude and award their claims.
        [XmlElement(ElementName = "EnableClaimWarDeclarations")]
        public bool EnableClaimWarDeclarations { get; set; }

        // ARGB hex string for nameplates belonging to a private-war enemy of the player.
        // Null when absent from dadg.config.xml; the domain use case then applies the default
        // (vivid orange) and all validation. Override for colorblind accessibility.
        [XmlElement(ElementName = "PrivateWarEnemyNameplateColorArgb")]
        public string? PrivateWarEnemyNameplateColorArgb { get; set; }

        // ARGB hex string for nameplates belonging to a private-war ally of the player.
        // Null when absent from dadg.config.xml; the domain use case then applies the default
        // (BlueViolet) and all validation. Override for colorblind accessibility.
        [XmlElement(ElementName = "PrivateWarAllyNameplateColorArgb")]
        public string? PrivateWarAllyNameplateColorArgb { get; set; }
    }
}
