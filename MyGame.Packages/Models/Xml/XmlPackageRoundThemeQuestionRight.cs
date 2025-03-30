using System.Xml.Serialization;

namespace MyGame.Packages.Models.Xml;

[XmlRoot(ElementName = "right")]
public class XmlPackageRoundThemeQuestionRight
{
    [XmlElement(ElementName = "answer")]
    public List<string> Answer { get; set; }
}