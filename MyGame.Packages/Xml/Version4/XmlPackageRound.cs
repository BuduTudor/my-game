using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version4;

[XmlRoot(ElementName = "round")]
public class XmlPackageRound
{
    [XmlElement(ElementName = "themes")]
    public XmlPackageRoundThemes Themes { get; set; } = new();

    [XmlAttribute(AttributeName = "name")]
    public string Name { get; set; } = string.Empty;

    [XmlAttribute(AttributeName = "type")]
    public string Type { get; set; } = string.Empty;
}