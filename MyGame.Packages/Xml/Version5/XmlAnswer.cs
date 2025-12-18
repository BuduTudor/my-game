using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "answer")]
public class XmlAnswer
{
    [XmlText] public string? Text { get; set; }
}