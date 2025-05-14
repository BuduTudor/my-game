using System.Xml.Serialization;

namespace MyGame.Packages.Xml;

[XmlRoot(ElementName = "authors")]
public class XmlPackageAuthors
{
    [XmlElement(ElementName = "author")]
    public List<string> Author { get; set; } = [];
}