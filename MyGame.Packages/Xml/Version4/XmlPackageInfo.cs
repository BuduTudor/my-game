using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version4;

[XmlRoot(ElementName = "info")]
public class XmlPackageInfo
{
    [XmlElement(ElementName = "authors")] 
    public XmlPackageAuthors Authors { get; set; } = new();
}
