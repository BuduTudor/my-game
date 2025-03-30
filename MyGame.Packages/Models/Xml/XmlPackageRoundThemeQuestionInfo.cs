using System.Xml.Serialization;

namespace MyGame.Packages.Models.Xml;

[XmlRoot(ElementName = "info")]
public class XmlPackageRoundThemeQuestionInfo
{
    [XmlElement(ElementName = "comments")]
    public string Comments { get; set; }
}
