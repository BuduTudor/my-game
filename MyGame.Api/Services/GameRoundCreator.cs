using Microsoft.Extensions.Options;
using MyGame.Api.Extensions;
using MyGame.Api.Models;
using MyGame.Api.Options;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

namespace MyGame.Api.Services
{
    public class GameRoundCreator : IGameRoundCreator
    {
        private static readonly Regex _durationRegex = new Regex("duration=([0-9|\\.]+)");

        private readonly StorageOptions _storageOptions;
        private readonly ILogger<GameRoundCreator> _logger;

        public GameRoundCreator(ILogger<GameRoundCreator> logger, IOptions<StorageOptions> storageOptions = null)
        {
            _storageOptions = storageOptions?.Value ?? new StorageOptions();
            _logger = logger;
        }

        public GameSessionRound Create(PackageRound round, int index, Guid packageId)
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
                    Questions = theme.Questions.Question.Select(question => ToQuestion(question, packageId)).ToList()
                }).ToList()
            };
        }

        private GameSessionQuestion ToQuestion(PackageRoundThemeQuestion question, Guid packageId)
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

                var (content, length) = LoadContent(atom, packageId);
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


        private (string?, int?) LoadContent(PackageRoundThemeQuestionAtom? atom, Guid packageId)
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
                var path = Path.Combine(_storageOptions.Path, packageId.ToString(), folder, atom.Text);
                if (!File.Exists(path)) return (null, null);

                return ($"package/assets/{packageId}/{folder}/{atom.Text}", 3);
            }

            var mediaPath = Path.Combine(_storageOptions.Path, packageId.ToString(), folder, atom.Text);
            if (!File.Exists(mediaPath)) return (null, null);

            var duration = GetDuration(mediaPath) ?? 20;

            return ($"package/assets/{packageId}/{folder}/{atom.Text}", duration);
        }

        private int? GetDuration(string path)
        {
            try
            {
                using var process = new Process();

                process.StartInfo = new ProcessStartInfo(_storageOptions.FfProbePath, $"-i {path} -show_format");
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.Start();
                process.WaitForExit();
                var output = process.StandardOutput.ReadToEnd();
                var durationMatch = _durationRegex.Matches(output).Single();
                return (int)Math.Ceiling(double.Parse(durationMatch.Groups[1].Value, CultureInfo.InvariantCulture));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not get duration. Path: {0}", _storageOptions.FfProbePath);
                return null;
            }
        }
    }
}
