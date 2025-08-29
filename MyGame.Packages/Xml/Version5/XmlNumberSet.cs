using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "numberSet")]
public class XmlNumberSet
{
    [XmlAttribute(AttributeName = "minimum")]
    public int Minimum { get; set; }

    [XmlAttribute(AttributeName = "maximum")]
    public int Maximum { get; set; }

    [XmlAttribute(AttributeName = "step")] public int Step { get; set; }
}