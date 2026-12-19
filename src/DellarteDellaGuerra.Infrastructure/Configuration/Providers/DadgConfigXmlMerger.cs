using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using DellarteDellaGuerra.Infrastructure.Configuration.Models;

namespace DellarteDellaGuerra.Infrastructure.Configuration.Providers
{
    /// <summary>
    /// Copies a configuration's values into the text of dadg.config.xml, element by element. Only values
    /// that differ are touched and missing elements are added, so the file keeps its comments, order,
    /// layout, line endings and any element this version does not know.
    /// </summary>
    public sealed class DadgConfigXmlMerger
    {
        private static readonly XmlSerializer Serialiser = new XmlSerializer(typeof(DadgConfig));

        /// <returns>The file's new text, or null when the file already holds these values.</returns>
        public string? Merge(string fileText, DadgConfig config)
        {
            XDocument file = XDocument.Parse(fileText, LoadOptions.PreserveWhitespace);
            XElement values = Serialise(config);

            if (file.Root is null || file.Root.Name != values.Name || !MergeChildren(values, file.Root))
            {
                return null;
            }

            return Render(file, fileText.Contains("\r\n") ? "\r\n" : "\n");
        }

        private static XElement Serialise(DadgConfig config)
        {
            var namespaces = new XmlSerializerNamespaces();
            namespaces.Add(string.Empty, string.Empty);

            using var writer = new StringWriter();
            Serialiser.Serialize(writer, config, namespaces);

            return XElement.Parse(writer.ToString());
        }

        private static bool MergeChildren(XElement source, XElement target)
        {
            bool changed = false;

            foreach (XElement sourceChild in source.Elements())
            {
                XElement? targetChild = target.Element(sourceChild.Name);

                if (targetChild is null)
                {
                    target.Add(new XElement(sourceChild));
                    changed = true;
                    continue;
                }

                changed |= sourceChild.HasElements
                    ? MergeChildren(sourceChild, targetChild)
                    : MergeValue(sourceChild, targetChild);
            }

            return changed;
        }

        private static bool MergeValue(XElement source, XElement target)
        {
            if (target.HasElements || target.Value == source.Value)
            {
                return false;
            }

            target.Value = source.Value;

            return true;
        }

        // Parsing turns every line break into "\n", so the file's own line ending is written back.
        private static string Render(XDocument file, string newLine)
        {
            var settings = new XmlWriterSettings
            {
                OmitXmlDeclaration = file.Declaration is null,
                NewLineHandling = NewLineHandling.Replace,
                NewLineChars = newLine
            };
            var text = new StringBuilder();

            using (XmlWriter writer = XmlWriter.Create(text, settings))
            {
                file.Save(writer);
            }

            return text.ToString();
        }
    }
}
