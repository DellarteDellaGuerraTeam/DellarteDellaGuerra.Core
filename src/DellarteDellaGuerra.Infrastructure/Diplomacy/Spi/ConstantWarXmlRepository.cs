using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.Diplomacy;
using DellarteDellaGuerra.Domain.Diplomacy.Port;
using DellarteDellaGuerra.Infrastructure.Utils;

namespace DellarteDellaGuerra.Infrastructure.Diplomacy.Spi
{
    /// <summary>
    /// Loads the kingdom pairs held at constant war from the first
    /// ModuleData/CustomXml/dadg_constant_wars.xml found among DADG's own modules. Without the file, or
    /// with no pair in it, no kingdoms are held at war.
    /// </summary>
    public class ConstantWarXmlRepository : IConstantWarRepository
    {
        private readonly ILogger _logger;

        public ConstantWarXmlRepository(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<ConstantWarXmlRepository>();
        }

        public IReadOnlyList<ConstantWar> LoadConstantWars()
        {
            var path = ResourceLocator.GetConstantWarsXmlFilePath();

            if (path == null)
            {
                _logger.Warn("dadg_constant_wars.xml not found in any module's ModuleData/CustomXml folder");
                return new List<ConstantWar>();
            }

            try
            {
                return XDocument.Load(path)
                    .Descendants("ConstantWar")
                    .Select(CreateConstantWar)
                    .ToList();
            }
            catch (Exception e)
            {
                _logger.Error($"Failed to load constant wars from '{path}': {e.Message}");
                return new List<ConstantWar>();
            }
        }

        private static ConstantWar CreateConstantWar(XElement element)
        {
            var kingdomId = element.Attribute("Kingdom")?.Value
                            ?? throw new InvalidOperationException("constant war is missing the 'Kingdom' attribute");
            var otherKingdomId = element.Attribute("OtherKingdom")?.Value
                                 ?? throw new InvalidOperationException(
                                     $"constant war of '{kingdomId}' is missing the 'OtherKingdom' attribute");

            return new ConstantWar(kingdomId, otherKingdomId);
        }
    }
}
