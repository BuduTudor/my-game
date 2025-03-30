using System.Xml.Serialization;

namespace MyGame.Packages.Models.Xml;

[XmlRoot(ElementName = "info")]
public class XmlPackageInfo
{

    [XmlElement(ElementName = "authors")]
    public XmlPackageAuthors Authors { get; set; }
}
