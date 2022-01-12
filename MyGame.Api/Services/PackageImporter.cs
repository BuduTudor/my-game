using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyGame.Api.DataAccess;
using MyGame.Api.Entities;
using MyGame.Api.Exceptions;
using MyGame.Api.Models;
using MyGame.Api.Options;
using Newtonsoft.Json;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Xml;
using System.Xml.Serialization;

namespace MyGame.Api.Services
{
    public class PackageImporter : IPackageImporter
    {
        private readonly SHA256 _sha256 = SHA256.Create();
        private readonly MyGameContext _myGameContext;
        private readonly StorageOptions _storageOptions;

        public PackageImporter(MyGameContext myGameContext, IOptions<StorageOptions> options = null)
        {
            _myGameContext = myGameContext;
            _storageOptions = options?.Value ?? new StorageOptions();
        }

        public async Task<PackageEntity> Import(string archivePath, string packageName)
        {
            var existingPackageByName = await _myGameContext.Packages.FirstOrDefaultAsync(x => x.Name == packageName);
            if (existingPackageByName != null) throw new PackageNameAlreadyExistsException();

            var file = new FileInfo(archivePath);
            if (!file.Exists) throw new FileNotFoundException();

            var checksum = GetHashSha256(file.FullName);
            var existingPackage = await _myGameContext.Packages.FirstOrDefaultAsync(x => x.Checksum == checksum);
            if (existingPackage != null) throw new PackageChecksumAlreadyExistsException(existingPackage.Name);

            var id = Guid.NewGuid();
            var folderPath = Path.Combine(_storageOptions.Path, id.ToString());

            ZipFile.ExtractToDirectory(archivePath, folderPath);

            var serializer = new XmlSerializer(typeof(Package));

            var package = (Package)serializer.Deserialize(XmlReader.Create(Path.Combine(folderPath, "content.xml")));

            var entity = new PackageEntity
            {
                Id = id,
                Name = packageName,
                UploadedOn = DateTime.UtcNow,
                Checksum = checksum,
                PackageJson = JsonConvert.SerializeObject(package)
            };

            await _myGameContext.Packages.AddAsync(entity);
            await _myGameContext.SaveChangesAsync();

            return entity;
        }

        private string GetHashSha256(string path)
        {
            using var stream = File.OpenRead(path);

            var hash = new System.Text.StringBuilder();
            foreach (byte hashByte in _sha256.ComputeHash(stream))
            {
                hash.Append(hashByte.ToString("x2"));
            }

            return hash.ToString();
        }
    }
}
