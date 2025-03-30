using System.Xml.Serialization;

namespace MyGame.Packages.Models.Xml;

[XmlRoot(ElementName = "scenario")]
public class XmlPackageRoundThemeQuestionScenario
{
    [XmlElement(ElementName = "atom")]
    public List<XmlPackageRoundThemeQuestionAtom> Atom { get; set; } = new List<XmlPackageRoundThemeQuestionAtom>();
}