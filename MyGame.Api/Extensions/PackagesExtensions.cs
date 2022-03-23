using MyGame.Api.Entities;
using MyGame.Api.Models;

namespace MyGame.Api.Extensions
{
    public static class PackagesExtensions
    {
        public static PackageListInfo ToPackageListInfo(this PackageEntity package)
        {
            return new PackageListInfo
            {
                Id = package.Id,
                Name = package.Name,
                UploadedOn = package.UploadedOn,
            };
        }

        public static GameSessionRound ToGameSessionRound(this PackageRound round, int index, string storagPath, Guid packageId)
        {
            return new GameSessionRound
            {
                Name = round.Name,
                Index = index + 1,
                IsFinal = string.Equals(round.Type, "final", StringComparison.InvariantCultureIgnoreCase),
                Themes = round.Themes.Theme.Select(theme => new GameSessionTheme
                {
                    Id = Guid.NewGuid(),
                    Name = theme.Name,
                    Comments = theme.Info?.Comments,
                    IsRemoved = false,
                    Questions = theme.Questions.Question.Select(question => ToQuestion(question, storagPath, packageId)).ToList()
                }).ToList()
            };
        }

        private static GameSessionQuestion ToQuestion(PackageRoundThemeQuestion question, string storagePath, Guid packageId)
        {
            var result = new GameSessionQuestion
            {
                Id = Guid.NewGuid(),
                Answer = string.Join(", ", question.Right.Answer.Select(x => x.Trim())),
                Price = int.TryParse(question.Type?.Param?.FirstOrDefault(x => x.Name == "cost")?.Value, out var priceOverride)
                    ? priceOverride
                    : question.Price,
                DisplayPrice = question.Price,
                IsAuction = question.Type?.Name?.ToLower() == "auction",
                IsSponsored = question.Type?.Name?.ToLower() == "sponsored",
                IsSecretQuestion = string.Equals(question.Type?.Name, "cat", StringComparison.InvariantCultureIgnoreCase) ||
                    string.Equals(question.Type?.Name, "bagcat", StringComparison.InvariantCultureIgnoreCase),
                SecretQuestionTheme = question.Type?.Param.FirstOrDefault(x => x.Name == "theme")?.Value,
                IsComplete = false,
                Comments = question.Info?.Comments
            };

            var hasMarker = false;

            foreach (var atom in question.Scenario.Atom)
            {
                if (atom == null) continue;

                var mediaType = atom.ToMediaType();
                if (mediaType == QuestionMediaType.Marker)
                {
                    hasMarker = true;
                    continue;
                }

                if (mediaType == QuestionMediaType.Say)
                {
                    result.Comments = atom.Text;
                    continue;
                }

                var (content, length) = LoadContent(atom, storagePath, packageId);
                var part = new GameSessionMediaPart
                {
                    Content = content,
                    Length = length,
                    MediaType = mediaType
                };

                if (hasMarker)
                {
                    result.AnswerParts.Add(part);
                }
                else
                {
                    result.QuestionParts.Add(part);
                }
            }
            
            return result;
        }

        public static QuestionMediaType ToMediaType(this PackageRoundThemeQuestionAtom? atom)
        {
            return atom?.Type?.ToLower() switch
            {
                "image" => QuestionMediaType.Image,
                "video" => QuestionMediaType.Video,
                "voice" => QuestionMediaType.Audio,
                "marker" => QuestionMediaType.Marker,
                "say" => QuestionMediaType.Say,
                _ => QuestionMediaType.Text
            };
        }

        public static string ToFolder(this QuestionMediaType mediaType)
        {
            return mediaType switch
            {
                QuestionMediaType.Image => "Images",
                QuestionMediaType.Video => "Video",
                QuestionMediaType.Audio => "Audio",
                _ => string.Empty
            };
        }

        private static (string?, int?) LoadContent(PackageRoundThemeQuestionAtom? atom, string storagePath, Guid packageId)
        {
            if (atom == null) return (null, null);

            var mediaType = atom.ToMediaType();
            var folder = mediaType.ToFolder();

            if (mediaType == QuestionMediaType.Marker || mediaType == QuestionMediaType.Say)
            {
                return (null, null);
            }

            if (mediaType == QuestionMediaType.Text)
            {
                return (atom.Text, null);
            }

            if (mediaType == QuestionMediaType.Image)
            {
                var path = Path.Combine(storagePath, packageId.ToString(), folder, atom.Text);
                if (!File.Exists(path)) return (null, null);

                return ($"package/assets/{packageId}/{folder}/{atom.Text}", 3);
            }

            var mediaPath = Path.Combine(storagePath, packageId.ToString(), folder, atom.Text);
            if (!File.Exists(mediaPath)) return (null, null);

            return ($"package/assets/{packageId}/{folder}/{atom.Text}", 20);
        }
    }
}
