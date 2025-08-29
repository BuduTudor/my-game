using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "item")]
public class XmlItem
{
    [XmlAttribute(AttributeName = "waitForFinish")]
    public bool WaitForFinish { get; set; }

    [XmlText] public string? Text { get; set; }

    [XmlAttribute(AttributeName = "type")] public string? Type { get; set; }

    [XmlAttribute(AttributeName = "isRef")]
    public bool IsRef { get; set; }

    [XmlAttribute(AttributeName = "placement")]
    public string? Placement { get; set; }
}