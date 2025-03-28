using MyGame.Api.Models;
using MyGame.Database.Entities;
using Newtonsoft.Json;

namespace MyGame.Api.Extensions;

public static class PackagesExtensions
{
    public static PackageListInfo ToPackageListInfo(this PackageEntity packageEntity)
    {
        var package = JsonConvert.DeserializeObject<Package>(packageEntity.PackageJson);
        return new PackageListInfo
        {
            Id = packageEntity.Id,
            Name = packageEntity.Name,
            UploadedOn = packageEntity.UploadedOn,
            UploadedBy = packageEntity.UploadedByUser.DisplayName,
            Rounds = package!.Rounds.Select(x => x.Name).ToList()
        };
    }

    public static QuestionMediaType ToMediaType(this XmlPackageRoundThemeQuestionAtom? atom)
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

    public static PackageDetailsInfo ToPackageDetailsInfo(this PackageEntity packageEntity)
    {

        var package = JsonConvert.DeserializeObject<Package>(packageEntity.PackageJson);

        return new PackageDetailsInfo
        {
            Id = packageEntity.Id,
            Name = packageEntity.Name,
            Rounds = package!.Rounds.Select(x => new PackageRoundDetailsInfo
            {
                Name = x.Name,
                Themes = x.Themes.Select(x => x.Name).ToList()
            }).ToList(),
            UploadedOn = packageEntity.UploadedOn,
            UploadedBy = packageEntity.UploadedByUser.DisplayName,
            Avatar = packageEntity.UploadedByUser.Avatar
        };
    }
}
