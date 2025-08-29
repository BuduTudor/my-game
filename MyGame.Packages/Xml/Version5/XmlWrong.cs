using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "wrong")]
public class XmlWrong
{
    [XmlElement(ElementName = "answer")] public string? Answer { get; set; }
}