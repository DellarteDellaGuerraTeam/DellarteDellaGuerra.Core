using System.Xml.Serialization;

namespace DellarteDellaGuerra.Infrastructure.Configuration.Models
{
    /**
     * <summary>
     *  The configuration for the mod.
     * </summary>
     */
    [XmlRoot(ElementName="DadgConfiguration")]
    public class DadgConfig
    {
        /**
         * <summary>
         * Gets or sets a value indicating whether the shader compilation notifications are enabled.
         * </summary>
         */
        [XmlElement(ElementName = "EnableShaderCompilationNotifications")]
        public bool EnableShaderCompilationNotifications { get; set; } = true;

        /// <summary>
        /// Gets or sets whether the next start deletes the game's runtime shader caches. A release ships it on, and the
        /// mod turns it off once the caches are cleared.
        /// </summary>
        [XmlElement(ElementName = "ClearShaderCache")]
        public bool ClearShaderCache { get; set; }

        /**
         * <summary>
         * Gets or sets a value indicating whether women can lead parties.
         * </summary>
         */
        [XmlElement(ElementName = "EnableFemaleFighters")]
        public bool EnableFemaleFighters { get; set; }

        /**
         * <summary>
         * Gets or sets the skill minimums required to participate in a jousting tournament.
         * </summary>
         */
        [XmlElement(ElementName = "JoustingConfig")]
        public JoustingConfig JoustingConfig { get; set; } = new JoustingConfig();

        /**
         * <summary>
         * Gets or sets configuration for the private-war feature.
         * </summary>
         */
        [XmlElement(ElementName = "PrivateWarConfig")]
        public PrivateWarConfig PrivateWarConfig { get; set; } = new PrivateWarConfig();

        /**
         * <summary>
         * Gets or sets whether the combat overhaul's damage rules and item tiers are installed.
         * </summary>
         */
        [XmlElement(ElementName = "CombatConfig")]
        public CombatConfig CombatConfig { get; set; } = new CombatConfig();

        /**
         * <summary>
         * Gets or sets whether the new siege AI and its ladder lanes' wall caps are on, and the caps' numbers.
         * </summary>
         */
        [XmlElement(ElementName = "SiegeConfig")]
        public SiegeConfig SiegeConfig { get; set; } = new SiegeConfig();
    }
}
