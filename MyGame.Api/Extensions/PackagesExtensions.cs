using MediaToolkit.Services;
using MediaToolkit.Tasks;
using MyGame.Api.Entities;
using MyGame.Api.Models;
using System.Globalization;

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

        public static GameSessionRound ToGameSessionRound(this PackageRound round, int index, IMediaToolkitService mediaToolkitService, string storagPath, Guid packageId)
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
                    IsRemoved = false,
                    Questions = theme.Questions.Question.Select(async question => await ToQuestion(question, mediaToolkitService, storagPath, packageId)).Select(x => x.Result).ToList()
                }).ToList()
            };
        }

        private static async Task<GameSessionQuestion> ToQuestion(PackageRoundThemeQuestion question, IMediaToolkitService mediaToolkitService, string storagePath, Guid packageId)
        {
            var questionAtom = question.Scenario?.Atom.FirstOrDefault();
            var answerContentAtom = question.Scenario?.Atom.ElementAtOrDefault(1);
            var (questionContent, questionContentLength) = await LoadContent(questionAtom, mediaToolkitService, storagePath, packageId);
            var (answerContent, answerContentLength) = answerContentAtom != null ? await LoadContent(answerContentAtom, mediaToolkitService, storagePath, packageId) : (null, null);

            return new GameSessionQuestion
            {
                Id = Guid.NewGuid(),
                Answer = question.Right.Answer,
                Price = question.Price,
                QuestionContent = questionContent,
                QuestionContentLength = questionContentLength,
                QuestionMediaType = questionAtom.ToMediaType(),
                AnswerContent = answerContent,
                AnswerContentLength = answerContentLength,
                AnswerMediaType = answerContentAtom != null ? answerContentAtom.ToMediaType() : null,
                IsAuction = question.Type?.Name?.ToLower() == "auction" || question.Type?.Name?.ToLower() == "sponsored",
                IsSecretQuestion = string.Equals(question.Type?.Name, "cat", StringComparison.InvariantCultureIgnoreCase),
                IsComplete = false
            };
        }

        public static QuestionMediaType ToMediaType(this PackageRoundThemeQuestionAtom? atom)
        {
            return atom?.Type?.ToLower() switch
            {
                "image" => QuestionMediaType.Image,
                "video" => QuestionMediaType.Video,
                "voice" => QuestionMediaType.Audio,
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

        private static async Task<(string?, int?)> LoadContent(PackageRoundThemeQuestionAtom? atom, IMediaToolkitService mediaToolkitService, string storagePath, Guid packageId)
        {
            if (atom == null) return (null, null);

            var mediaType = atom.ToMediaType();
            var folder = mediaType.ToFolder();

            if (mediaType == QuestionMediaType.Text)
            {
                return (atom.Text, null);
            }

            if (mediaType == QuestionMediaType.Image)
            {
                var path = Path.Combine(storagePath, packageId.ToString(), folder, atom.Text);
                if (!File.Exists(path)) return (null, null);

                return ($"package/assets/{packageId}/{folder}/{atom.Text}", null);
            }

            var mediaPath = Path.Combine(storagePath, packageId.ToString(), folder, atom.Text);
            if (!File.Exists(mediaPath)) return (null, null);

            var metadata = await mediaToolkitService.ExecuteAsync(new FfTaskGetMetadata(mediaPath));
            int? duration = null;
            if (double.TryParse(metadata.Metadata.Format.Duration, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var mediaDuration))
            {
                duration = (int)Math.Ceiling(mediaDuration);
            }

            return ($"package/assets/{packageId}/{folder}/{atom.Text}", duration);
        }
    }
}
