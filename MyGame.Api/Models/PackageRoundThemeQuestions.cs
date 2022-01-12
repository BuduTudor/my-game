using System.Xml.Serialization;

namespace MyGame.Api.Models
{
	[XmlRoot(ElementName = "questions")]
	public class PackageRoundThemeQuestions
	{

		[XmlElement(ElementName = "question")]
		public List<PackageRoundThemeQuestion> Question { get; set; } = new List<PackageRoundThemeQuestion>();
	}
}