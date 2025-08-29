using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "info")]
public class XmlInfo
{
    [XmlElement(ElementName = "authors")] public XmlAuthors Authors { get; set; } = new();
}