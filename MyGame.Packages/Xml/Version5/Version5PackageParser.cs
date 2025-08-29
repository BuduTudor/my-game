using System.Xml;
using System.Xml.Serialization;
using Microsoft.AspNetCore.SignalR;
using MyGame.Packages.Contracts.Messages;
using MyGame.Packages.Contracts.Models;
using MyGame.Packages.Hubs;

namespace MyGame.Packages.Xml.Version5;

internal class Version5PackageParser(
    IHubContext<PackageUploadHub> packageUploadHub) : IPackageParser
{
    public async Task<Package?> ParseAsync(string contentFilePath)
    {
        var serializer = new XmlSerializer(typeof(XmlPackage));
        using var xmlReader = new XmlTextReader(contentFilePath);
        xmlReader.Namespaces = false;
        
        if (serializer.Deserialize(xmlReader) is not XmlPackage xmlPackage)
        {
            return null;
        }

        var package = new Package();
        foreach (var round in xmlPackage.Rounds.Round)
        {
            var packageRound = await CreateRound(package.Id, round);
            package.Rounds.Add(packageRound);
        }
        
        return package;
    }

    private async Task<PackageRound> CreateRound(Guid packageId, XmlRound xmlRound)
    {
        await SendUploadProgress(packageId, "Portal.ProcessingRound", new { name = xmlRound.Name });
        
        var round = new PackageRound
        {
            Id = Guid.NewGuid(),
            Name = xmlRound.Name,
            IsFinal = string.Equals(xmlRound.Type, "final", StringComparison.InvariantCultureIgnoreCase)
        };

        foreach (var xmlTheme in xmlRound.Themes.Theme)
        {
            var theme = await CreateTheme(packageId, xmlTheme);
            round.Themes.Add(theme);
        }
        
        return round;
    }

    private async Task<PackageTheme> CreateTheme(Guid packageId, XmlTheme xmlTheme)
    {
        await SendUploadProgress(packageId, "Portal.ProcessingTheme", new { name = xmlTheme.Name });

        var theme = new PackageTheme
        {
            Id = Guid.NewGuid(),
            Name = xmlTheme.Name
        };

        foreach (var xmlQuestion in xmlTheme.Questions.Question)
        {
            var question = await CreateQuestion(packageId, xmlQuestion);
            theme.Questions.Add(question);
        }

        return theme;
    }
    
    private async Task<PackageQuestion> CreateQuestion(Guid packageId, XmlQuestion xmlQuestion)
    {
        var question = new PackageQuestion
        {
            Id = Guid.NewGuid(),
            Answer = string.Join(", ", xmlQuestion.Right.Answer.Select(x => x.Trim())),
            Price = GetQuestionPrice(xmlQuestion),
            DisplayPrice = xmlQuestion.Price,
            //IsAuction = xmlQuestion.Type.Name.ToLower() == "auction",
            IsSponsored = string.Equals(xmlQuestion.Type, XmlQuestionType.NoRisk, StringComparison.InvariantCultureIgnoreCase),
            IsSecretQuestion = string.Equals(xmlQuestion.Type, XmlQuestionType.SecretQuestion, StringComparison.InvariantCultureIgnoreCase),
            SecretQuestionTheme = xmlQuestion.Params.Params.FirstOrDefault(x => x.Name == "theme")?.Text
        };

        // await AddQuestionParts(packageId, question, xmlQuestion);

        return question;
    }
    
    private async Task SendUploadProgress(Guid packageId, string message, object parameters)
    {
        await packageUploadHub.Clients.All.SendAsync("ProgressUpdate", new UploadProgressMessage
        {
            PackageId = packageId,
            Message = message,
            Parameters = parameters
        });
    }

    private int GetQuestionPrice(XmlQuestion xmlQuestion)
    {
        var priceParam = xmlQuestion.Params.Params.FirstOrDefault(x => x.Name == "price");
        if (priceParam == null) return xmlQuestion.Price;

        if (priceParam.NumberSet.Maximum > 0)
            return priceParam.NumberSet.Maximum;
        
        return xmlQuestion.Price;
    }
}