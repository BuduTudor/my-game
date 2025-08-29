using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "round")]
public class XmlRound
{
    [XmlElement(ElementName = "themes")] public XmlThemes Themes { get; set; } = new();

    [XmlAttribute(AttributeName = "name")] public string Name { get; set; } = string.Empty;

    [XmlText] public string? Text { get; set; }

    [XmlAttribute(AttributeName = "type")] public string? Type { get; set; }
}