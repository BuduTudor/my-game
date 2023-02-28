using System.Xml.Serialization;

namespace MyGame.Api.Models;

[XmlRoot(ElementName = "theme")]
public class PackageRoundTheme
{

    [XmlElement(ElementName = "questions")]
    public PackageRoundThemeQuestions Questions { get; set; }

    [XmlAttribute(AttributeName = "name")]
    public string Name { get; set; }

    [XmlElement(ElementName = "info")]
    public PackageRoundThemeInfo Info { get; set; }
}