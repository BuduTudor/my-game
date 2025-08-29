using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "themes")]
public class XmlThemes
{
    [XmlElement(ElementName = "theme")] public List<XmlTheme> Theme { get; set; } = [];
}