using System.Xml.Serialization;

namespace MyGame.Packages.Xml.Version4;

[XmlRoot(Namespace = "", ElementName = "package")]
public class XmlPackage
{
    [XmlElement(ElementName = "info")]
    public XmlPackageInfo Info { get; set; } = new();

    [XmlElement(ElementName = "rounds")]
    public XmlPackageRounds Rounds { get; set; } = new();

    [XmlAttribute(AttributeName = "xmlns")]
    public string Xmlns { get; set; } = string.Empty;

    [XmlAttribute(AttributeName = "name")]
    public string? Name { get; set; }

    [XmlAttribute(AttributeName = "version")]
    public int Version { get; set; }

    [XmlAttribute(AttributeName = "id")]
    public string? Id { get; set; }

    [XmlAttribute(AttributeName = "date")]
    public string? Date { get; set; }

    [XmlAttribute(AttributeName = "publisher")]
    public string? Publisher { get; set; }

    [XmlAttribute(AttributeName = "difficulty")]
    public int Difficulty { get; set; }
}
