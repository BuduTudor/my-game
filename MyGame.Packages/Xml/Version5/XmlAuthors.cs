using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "authors")]
public class XmlAuthors
{
    [XmlElement(ElementName = "author")] public string? Author { get; set; }
}