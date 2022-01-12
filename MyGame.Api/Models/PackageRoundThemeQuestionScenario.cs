using System.Xml.Serialization;

namespace MyGame.Api.Models
{

	[XmlRoot(ElementName = "scenario")]
	public class PackageRoundThemeQuestionScenario
	{
		[XmlElement(ElementName = "atom")]
		public List<PackageRoundThemeQuestionAtom> Atom { get; set; } = new List<PackageRoundThemeQuestionAtom>();
	}
}