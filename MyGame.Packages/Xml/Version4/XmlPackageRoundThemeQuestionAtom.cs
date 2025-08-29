using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version4;

[XmlRoot(ElementName = "atom")]
public class XmlPackageRoundThemeQuestionAtom
{
    [XmlAttribute(AttributeName = "type")]
    public string Type { get; set; } = string.Empty;

    [XmlText]
    public string Text { get; set; } = string.Empty;
}