using System.Xml.Serialization;

namespace MyGame.Packages.Xml;

[XmlRoot(ElementName = "right")]
public class XmlPackageRoundThemeQuestionRight
{
    [XmlElement(ElementName = "answer")]
    public List<string> Answer { get; set; } = [];
}