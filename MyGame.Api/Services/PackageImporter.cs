using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyGame.Api.DataAccess;
using MyGame.Api.Entities;
using MyGame.Api.Exceptions;
using MyGame.Api.Extensions;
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

            var xmlReader = new XmlTextReader(Path.Combine(folderPath, "content.xml"))
            {
                Namespaces = false
            };
            var package = (Package)serializer.Deserialize(xmlReader);

            foreach (var round in package.Rounds.Round)
            {
                foreach (var theme in round.Themes.Theme)
                {
                    foreach (var question in theme.Questions.Question)
                    {
                        if (question.Scenario == null) continue;
                        question.Scenario.Atom = question.Scenario.Atom.Where(x => !string.IsNullOrWhiteSpace(x.Text)).ToList();

                        foreach (var atom in question.Scenario.Atom)
                        {
                            MoveFile(atom, folderPath);
                        }
                    }
                }
            }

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

        private void MoveFile(PackageRoundThemeQuestionAtom? atom, string folderPath)
        {
            if (atom == null) return;

            var mediaType = atom.ToMediaType();
            if (mediaType == QuestionMediaType.Text) return;

            var folder = mediaType.ToFolder();

            var previousName = Uri.EscapeUriString(atom.Text.Substring(1));
            var newName = $"{Guid.NewGuid()}{Path.GetExtension(previousName)}";
            MoveFile(folderPath, folder, previousName, newName);
            atom.Text = newName;
        }

        private void MoveFile(string storagePath, string folder, string previousFileName, string currentFileName)
        {
            try
            {
                File.Move(
                    Path.Combine(storagePath, folder, previousFileName),
                    Path.Combine(storagePath, folder, currentFileName));
            }
            catch (Exception)
            {
                return;
            }
        }
    }
}
