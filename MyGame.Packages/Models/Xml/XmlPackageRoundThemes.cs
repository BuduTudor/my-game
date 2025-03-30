using System.Xml.Serialization;

namespace MyGame.Packages.Models.Xml;

[XmlRoot(ElementName = "themes")]
public class XmlPackageRoundThemes
{
    [XmlElement(ElementName = "theme")]
    public List<XmlPackageRoundTheme> Theme { get; set; } = new List<XmlPackageRoundTheme>();
}