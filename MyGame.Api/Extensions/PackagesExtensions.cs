using MyGame.Api.Entities;
using MyGame.Api.Models;

namespace MyGame.Api.Extensions;

public static class PackagesExtensions
{
    public static PackageListInfo ToPackageListInfo(this PackageEntity package)
    {
        return new PackageListInfo
        {
            Id = package.Id,
            Name = package.Name,
            UploadedOn = package.UploadedOn,
            UploadedBy = package.UploadedByUser.DisplayName,
            Rounds = package.Package.Rounds.Round.Select(x => x.Name).ToList()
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

    public static PackageDetailsInfo ToPackageDetailsInfo(this PackageEntity package)
    {
        return new PackageDetailsInfo
        {
            Id = package.Id,
            Name = package.Name,
            Rounds = package.Package.Rounds.Round.Select(x => new PackageRoundDetailsInfo
            {
                Name = x.Name,
                Themes = x.Themes.Theme.Select(x => x.Name).ToList()
            }).ToList(),
            UploadedOn = package.UploadedOn,
            UploadedBy = package.UploadedByUser.DisplayName,
            Avatar = package.UploadedByUser.Avatar
        };
    }
}
