using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version5;

[XmlRoot(ElementName = "package")]
public class XmlPackage
{
    [XmlElement(ElementName = "tags")] public XmlTags Tags { get; set; } = new();

    [XmlElement(ElementName = "info")] public XmlInfo Info { get; set; } = new();

    [XmlElement(ElementName = "rounds")] public XmlRounds Rounds { get; set; } = new();

    [XmlAttribute(AttributeName = "name")] public string? Name { get; set; }

    [XmlAttribute(AttributeName = "version")]
    public int Version { get; set; }

    [XmlAttribute(AttributeName = "id")] public string? Id { get; set; }

    [XmlAttribute(AttributeName = "restriction")]
    public string? Restriction { get; set; }

    [XmlAttribute(AttributeName = "date")] public string? Date { get; set; }

    [XmlAttribute(AttributeName = "contactUri")]
    public string? ContactUri { get; set; }

    [XmlAttribute(AttributeName = "difficulty")]
    public int Difficulty { get; set; }

    [XmlAttribute(AttributeName = "logo")] public string? Logo { get; set; }

    [XmlAttribute(AttributeName = "xmlns")]
    public string? Xmlns { get; set; }

    [XmlText] public string? Text { get; set; }
}