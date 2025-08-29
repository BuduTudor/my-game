using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version4;

[XmlRoot(ElementName = "theme")]
public class XmlPackageRoundTheme
{
    [XmlElement(ElementName = "questions")]
    public XmlPackageRoundThemeQuestions Questions { get; set; } = new();

    [XmlAttribute(AttributeName = "name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement(ElementName = "info")]
    public XmlPackageRoundThemeInfo Info { get; set; } = new();
}