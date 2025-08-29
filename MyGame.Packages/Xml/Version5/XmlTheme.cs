using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "theme")]
public class XmlTheme
{
    [XmlElement(ElementName = "questions")]
    public XmlQuestions Questions { get; set; } = new();

    [XmlAttribute(AttributeName = "name")] public string Name { get; set; } = string.Empty;

    [XmlText] public string? Text { get; set; }
}