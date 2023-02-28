using System.Xml.Serialization;

namespace MyGame.Api.Models;

[XmlRoot(ElementName = "type")]
public class PackageRoundThemeQuestionType
{
    [XmlAttribute(AttributeName = "name")]
    public string Name { get; set; }

    [XmlElement(ElementName = "param")]
    public List<PackageRoundThemeQuestionTypeParam> Param { get; set; } = new List<PackageRoundThemeQuestionTypeParam>();
}