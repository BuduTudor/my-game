using System.Xml.Serialization;

namespace MyGame.Packages.Models.Xml;

[XmlRoot(ElementName = "authors")]
public class XmlPackageAuthors
{
    [XmlElement(ElementName = "author")]
    public List<string> Author { get; set; } = new List<string>();
}