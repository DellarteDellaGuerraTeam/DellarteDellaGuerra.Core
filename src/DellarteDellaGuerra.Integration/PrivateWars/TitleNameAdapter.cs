using Bannerlord.PrivateWars.Domain.Port;
using DellarteDellaGuerra.Infrastructure.Titles;

namespace DellarteDellaGuerra.Integration.PrivateWars
{
    /// <summary>
    /// Names the title a private war is fought over for the Kingdom screen's private-war tab: the
    /// campaign's own title first, then the static feudal structure, as the title encyclopedia does.
    /// </summary>
    public class TitleNameAdapter : ITitleNameProvider
    {
        private readonly InMemoryTitleRegistry _inMemoryTitleRegistry;
        private readonly XmlFeudalStructure _xmlFeudalStructure;

        public TitleNameAdapter(InMemoryTitleRegistry inMemoryTitleRegistry, XmlFeudalStructure xmlFeudalStructure)
        {
            _inMemoryTitleRegistry = inMemoryTitleRegistry;
            _xmlFeudalStructure = xmlFeudalStructure;
        }

        public string? GetTitleName(string titleId) =>
            _inMemoryTitleRegistry.GetTitle(titleId)?.Name ?? _xmlFeudalStructure.GetTitleName(titleId);
    }
}
