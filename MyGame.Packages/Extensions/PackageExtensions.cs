using MyGame.Packages.Contracts.Models;
using MyGame.Packages.Xml;
using MyGame.Packages.Xml.Version4;

namespace MyGame.Packages.Extensions;

internal static class PackageExtensions
{
    public static QuestionMediaType ToMediaType(this XmlPackageRoundThemeQuestionAtom? atom)
    {
        return atom?.Type.ToLower() switch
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
