using System.Xml.Serialization;

namespace MyGame.Api.Models
{
	[XmlRoot(Namespace = "http://vladimirkhil.com/ygpackage3.0.xsd", ElementName = "package")]
	public class Package
	{
		[XmlElement(ElementName = "info")]
		public PackageInfo Info { get; set; }

		[XmlElement(ElementName = "rounds")]
		public PackageRounds Rounds { get; set; }

		[XmlAttribute(AttributeName = "xmlns")]
		public string Xmlns { get; set; }

		[XmlAttribute(AttributeName = "name")]
		public string Name { get; set; }

		[XmlAttribute(AttributeName = "version")]
		public int Version { get; set; }

		[XmlAttribute(AttributeName = "id")]
		public string Id { get; set; }

		[XmlAttribute(AttributeName = "date")]
		public string Date { get; set; }

		[XmlAttribute(AttributeName = "publisher")]
		public string Publisher { get; set; }

		[XmlAttribute(AttributeName = "difficulty")]
		public int Difficulty { get; set; }
	}
}
