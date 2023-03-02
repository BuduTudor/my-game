using System.Xml.Serialization;

namespace MyGame.Api.Models;

[XmlRoot(ElementName = "type")]
public class XmlPackageRoundThemeQuestionType
{
    [XmlAttribute(AttributeName = "name")]
    public string Name { get; set; }

    [XmlElement(ElementName = "param")]
    public List<XmlPackageRoundThemeQuestionTypeParam> Param { get; set; } = new List<XmlPackageRoundThemeQuestionTypeParam>();
}