using System.Xml.Serialization;

namespace MyGame.Packages.Xml;

[XmlRoot(ElementName = "scenario")]
public class XmlPackageRoundThemeQuestionScenario
{
    [XmlElement(ElementName = "atom")]
    public List<XmlPackageRoundThemeQuestionAtom> Atom { get; set; } = [];
}