namespace MyGame.Api.Models
{
    public class PackageListInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime UploadedOn { get; set; }
        public string UploadedBy { get; set; } = string.Empty;
        public ICollection<string> Rounds { get; set; } = new List<string>();
    }
}
