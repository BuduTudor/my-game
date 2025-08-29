using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "question")]
public class XmlQuestion
{
    [XmlElement(ElementName = "params")] public XmlParams Params { get; set; } = new();

    [XmlElement(ElementName = "right")] public XmlRight Right { get; set; } = new();

    [XmlAttribute(AttributeName = "price")]
    public int Price { get; set; }

    [XmlText] public string? Text { get; set; }

    [XmlAttribute(AttributeName = "type")] public string? Type { get; set; }

    [XmlElement(ElementName = "wrong")] public XmlWrong Wrong { get; set; } = new();
}