using System.Xml.Serialization;

namespace MyGame.Packages.Models.Xml;

[XmlRoot(ElementName = "atom")]
public class XmlPackageRoundThemeQuestionAtom
{
    [XmlAttribute(AttributeName = "type")]
    public string Type { get; set; }

    [XmlText]
    public string Text { get; set; }
}