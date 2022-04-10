using MyGame.Api.Entities;
using MyGame.Api.Models;
using System.Text.RegularExpressions;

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
    }
}
