using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "questions")]
public class XmlQuestions
{
    [XmlElement(ElementName = "question")] public List<XmlQuestion> Question { get; set; } = [];
}