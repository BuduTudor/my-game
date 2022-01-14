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

        public static GameSessionRound ToGameSessionRound(this PackageRound round, int index, string basePath)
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
                    Questions = theme.Questions.Question.Select(question =>
                    {
                        var questionAtom = question.Scenario?.Atom.FirstOrDefault();
                        var markerAtom = question.Scenario?.Atom.ElementAtOrDefault(1);
                        var answerContentAtom = question.Scenario?.Atom.ElementAtOrDefault(2);
                        
                        return new GameSessionQuestion
                        {
                            Id = Guid.NewGuid(),
                            Answer = question.Right.Answer,
                            Price = question.Price,
                            QuestionContent = LoadContent(questionAtom, basePath),
                            QuestionMediaType = questionAtom.ToMediaType(),
                            AnswerContent = markerAtom != null && answerContentAtom != null ? LoadContent(answerContentAtom, basePath) : null,
                            AnswerMediaType = markerAtom != null && answerContentAtom != null ? answerContentAtom.ToMediaType() : null,
                            IsAuction = question.Type?.Name?.ToLower() == "auction" || question.Type?.Name?.ToLower() == "sponsored",
                            IsSecretQuestion = string.Equals(question.Type?.Name, "cat", StringComparison.InvariantCultureIgnoreCase),
                            IsComplete = false
                        };
                    }).ToList()
                }).ToList()
            };
        }

        public static QuestionMediaType ToMediaType(this PackageRoundThemeQuestionAtom? atom)
        {
            return atom?.Type?.ToLower() switch
            {
                "image" => QuestionMediaType.Image,
                "video" => QuestionMediaType.Video,
                _ => QuestionMediaType.Text
            };
        }

        private static string? LoadContent(PackageRoundThemeQuestionAtom? atom, string basePath)
        {
            if (atom == null) return null;

            if (atom.Type?.ToLower() == "image")
            {
                var path = Path.Combine(basePath, "Images", atom.Text.Substring(1));
                if (!File.Exists(path)) return null;

                var bytes = File.ReadAllBytes(path);
                var prefix = path.EndsWith(".png")
                    ? "data:image/png;base64,"
                    : "data:image/jpeg;base64,";
                return $"{prefix}{Convert.ToBase64String(bytes)}";
            }

            if (atom.Type?.ToLower() == "video")
            {
                var path = Path.Combine(basePath, "Videos", atom.Text.Substring(1));
                if (!File.Exists(path)) return null;

                var bytes = File.ReadAllBytes(path);
                return Convert.ToBase64String(bytes);
            }

            return atom.Text;
        }
    }
}
