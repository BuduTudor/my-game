using System.Xml.Serialization;

namespace MyGame.Api.Models;

[XmlRoot(ElementName = "info")]
public class XmlPackageInfo
{

    [XmlElement(ElementName = "authors")]
    public XmlPackageAuthors Authors { get; set; }
}
