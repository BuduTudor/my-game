using System.Xml.Serialization;

namespace MyGame.Packages.Models.Xml;

[XmlRoot(ElementName = "theme")]
public class XmlPackageRoundTheme
{

    [XmlElement(ElementName = "questions")]
    public XmlPackageRoundThemeQuestions Questions { get; set; }

    [XmlAttribute(AttributeName = "name")]
    public string Name { get; set; }

    [XmlElement(ElementName = "info")]
    public XmlPackageRoundThemeInfo Info { get; set; }
}