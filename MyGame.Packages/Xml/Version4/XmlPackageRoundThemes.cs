using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version4;

[XmlRoot(ElementName = "themes")]
public class XmlPackageRoundThemes
{
    [XmlElement(ElementName = "theme")]
    public List<XmlPackageRoundTheme> Theme { get; set; } = [];
}