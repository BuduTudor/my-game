namespace MyGame.Api.Exceptions
{
    public class PackageChecksumAlreadyExistsException : Exception
    {
        public string Name { get; set; }

        public PackageChecksumAlreadyExistsException(string name)
        {
            Name = name;
        }
    }
}
