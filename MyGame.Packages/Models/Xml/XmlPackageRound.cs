using System.Xml.Serialization;

namespace MyGame.Packages.Models.Xml;

[XmlRoot(ElementName = "round")]
public class XmlPackageRound
{
    [XmlElement(ElementName = "themes")]
    public XmlPackageRoundThemes Themes { get; set; }

    [XmlAttribute(AttributeName = "name")]
    public string Name { get; set; }

    [XmlAttribute(AttributeName = "type")]
    public string Type { get; set; }
}