using Ionic.Zip;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyGame.Api.DataAccess;
using MyGame.Api.Entities;
using MyGame.Api.Exceptions;
using MyGame.Api.Models;
using MyGame.Api.Options;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace MyGame.Api.Services
{
    public class PackageImporter : IPackageImporter
    {
        private readonly SHA256 _sha256 = SHA256.Create();
        private readonly MyGameContext _myGameContext;
        private readonly ILogger<PackageImporter> _logger;
        private readonly StorageOptions _storageOptions;

        public PackageImporter(MyGameContext myGameContext, ILogger<PackageImporter> logger, IOptions<StorageOptions> options = null)
        {
            _myGameContext = myGameContext;
            _logger = logger;
            _storageOptions = options?.Value ?? new StorageOptions();
        }

        public async Task<PackageEntity> Import(string archivePath, string packageName, Guid userId)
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

            using var zipFile = ZipFile.Read(archivePath);
            var files = zipFile.ToList();

            var contentFile = files.First(x => x.FileName == "content.xml");
            contentFile.Extract(folderPath);

            var contentXmlPath = Path.Combine(folderPath, "content.xml");
            var content = new StringBuilder(File.ReadAllText(contentXmlPath));

            var regex = new Regex(@"(Images|Video|Audio)/(.*)");

            foreach (var zip in files)
            {
                try
                {
                    if (!zip.FileName.StartsWith("Images") && !zip.FileName.StartsWith("Video") && !zip.FileName.StartsWith("Audio")) continue;

                    var matches = regex.Match(zip.FileName);
                    var prefix = matches.Groups[1].Value;
                    var fileName = matches.Groups[2].Value;
                    var newFileName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";

                    content.Replace($"@{Uri.UnescapeDataString(fileName)}", newFileName);
                    zip.FileName = $"{prefix}/{newFileName}";
                    zip.Extract(folderPath);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Could not process file {fileName}", zip.FileName);
                }
            }

            File.WriteAllText(contentXmlPath, content.ToString());

            var serializer = new XmlSerializer(typeof(Package));

            using var xmlReader = new XmlTextReader(contentXmlPath)
            {
                Namespaces = false
            };

            var package = (Package)serializer.Deserialize(xmlReader);

            var entity = new PackageEntity
            {
                Id = id,
                Name = packageName,
                UploadedByUserId = userId,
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

            var hash = new StringBuilder();
            foreach (byte hashByte in _sha256.ComputeHash(stream))
            {
                hash.Append(hashByte.ToString("x2"));
            }

            return hash.ToString();
        }
    }
}
