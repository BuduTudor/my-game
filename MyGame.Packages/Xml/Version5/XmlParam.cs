using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "param")]
public class XmlParam
{
    [XmlElement(ElementName = "item")] public List<XmlItem> Item { get; set; } = [];

    [XmlAttribute(AttributeName = "name")] public string? Name { get; set; }

    [XmlAttribute(AttributeName = "type")] public string? Type { get; set; }

    [XmlText] public string? Text { get; set; }

    [XmlElement(ElementName = "param")] public List<XmlParam> Params { get; set; } = [];

    [XmlElement(ElementName = "numberSet")]
    public XmlNumberSet NumberSet { get; set; } = new();
}