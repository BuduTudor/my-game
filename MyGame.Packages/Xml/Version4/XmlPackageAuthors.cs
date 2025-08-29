using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version4;

[XmlRoot(ElementName = "authors")]
public class XmlPackageAuthors
{
    [XmlElement(ElementName = "author")]
    public List<string> Author { get; set; } = [];
}