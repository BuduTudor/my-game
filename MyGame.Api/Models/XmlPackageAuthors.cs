using System.Xml.Serialization;

namespace MyGame.Api.Models;

[XmlRoot(ElementName = "authors")]
public class XmlPackageAuthors
{
    [XmlElement(ElementName = "author")]
    public List<string> Author { get; set; } = new List<string>();
}