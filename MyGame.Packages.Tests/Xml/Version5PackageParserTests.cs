using FakeItEasy;
using Mediator;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using MyGame.Infrastructure.Configuration;
using MyGame.Packages.Contracts.Models;
using MyGame.Packages.Hubs;
using MyGame.Packages.Xml.Version5;

namespace MyGame.Packages.Tests.Xml;

public class Version5PackageParserTests : BasePackageParserTests
{
    private readonly Guid _packageId = Guid.NewGuid();
    private readonly IHubContext<PackageUploadHub> _hubContext = A.Fake<IHubContext<PackageUploadHub>>();
    private readonly IOptions<StorageOptions> _options = Options.Create(new StorageOptions());
    private readonly IMediator _mediator = A.Fake<IMediator>();
    private readonly Version5PackageParser _sut;

    public Version5PackageParserTests() : base("Version5.xml")
    {
        _sut = new(_hubContext, _options, _mediator);
    }

    [Fact]
    public async Task Should_Load_Round1_Theme1_Question_1()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.FirstOrDefault()?.Questions.ElementAtOrDefault(0);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.Standard, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(100, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("How much is 1km in meters?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("1000 meters", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme1_Question_2()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.FirstOrDefault()?.Questions.ElementAtOrDefault(1);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.Standard, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(200, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("How much is 1km in meters? (oral question)", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("1000 meters", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme1_Question_3()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.FirstOrDefault()?.Questions.ElementAtOrDefault(2);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.Standard, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(300, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Equal(2, question.QuestionItems.Count);
        Assert.Equal("Whose cat is this?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal(MediaType.Image, question.QuestionItems.Last().MediaType);
        Assert.Equal($"package/assets/{package!.Id}/Images/20251105_003728.jpg", question.QuestionItems.Last().Value);
        Assert.Equal(3, question.QuestionItems.Last().Duration);
        Assert.Equal("Nikita's", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme1_Question_4()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.FirstOrDefault()?.Questions.ElementAtOrDefault(3);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.Standard, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(400, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Equal(2, question.QuestionItems.Count);
        Assert.Equal("What is this audio clip?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal(MediaType.Audio, question.QuestionItems.Last().MediaType);
        Assert.Equal($"package/assets/{package!.Id}/Audio/sample-3s.mp3", question.QuestionItems.Last().Value);
        Assert.Equal(20, question.QuestionItems.Last().Duration);
        Assert.Equal("Test clip", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
        
    [Fact]
    public async Task Should_Load_Round1_Theme1_Question_5()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.FirstOrDefault()?.Questions.ElementAtOrDefault(4);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.Standard, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(500, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Equal(2, question.QuestionItems.Count);
        Assert.Equal("What is this video?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal(MediaType.Video, question.QuestionItems.Last().MediaType);
        Assert.Equal($"package/assets/{package!.Id}/Video/sample-5.mp4", question.QuestionItems.Last().Value);
        Assert.Equal(20, question.QuestionItems.Last().Duration);
        Assert.Equal("Test video", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }

    [Fact]
    public async Task Should_Skip_Minigame_Questions()
    {
        var package = await _sut.ParseAsync(_packageId, Content);

        var theme = package?.Rounds.FirstOrDefault()?.Themes.FirstOrDefault();
        Assert.NotNull(theme);
        Assert.Equal(5, theme.Questions.Count);
        Assert.DoesNotContain(theme.Questions, x => x.QuestionItems.Any(y => y.MediaType == MediaType.Html));
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme2_Question_1()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(1)?.Questions.ElementAtOrDefault(0);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.WithSecret, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(100, question.DisplayPrice);
        Assert.NotNull(question.PriceNumberSet);
        Assert.Equal(1000, question.PriceNumberSet.Minimum);
        Assert.Equal(1000, question.PriceNumberSet.Maximum);
        Assert.Equal(0, question.PriceNumberSet.Step);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("How many days are in a normal year?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("365", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme2_Question_2()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(1)?.Questions.ElementAtOrDefault(1);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.WithSecret, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(200, question.DisplayPrice);
        Assert.NotNull(question.PriceNumberSet);
        Assert.Equal(0, question.PriceNumberSet.Minimum);
        Assert.Equal(0, question.PriceNumberSet.Maximum);
        Assert.Equal(0, question.PriceNumberSet.Step);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("How many days are in a normal February?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("28", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme2_Question_3()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(1)?.Questions.ElementAtOrDefault(2);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.WithSecret, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(300, question.DisplayPrice);
        Assert.NotNull(question.PriceNumberSet);
        Assert.Equal(400, question.PriceNumberSet.Minimum);
        Assert.Equal(5000, question.PriceNumberSet.Maximum);
        Assert.Equal(0, question.PriceNumberSet.Step);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("Is Earth the third planet is the solar system?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("Yes", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme2_Question_4()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(1)?.Questions.ElementAtOrDefault(3);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.WithSecret, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.Any, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(400, question.DisplayPrice);
        Assert.NotNull(question.PriceNumberSet);
        Assert.Equal(100, question.PriceNumberSet.Minimum);
        Assert.Equal(500, question.PriceNumberSet.Maximum);
        Assert.Equal(100, question.PriceNumberSet.Step);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("Is cheese good?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("Of course", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme2_Question_5()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(1)?.Questions.ElementAtOrDefault(4);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.WithSecretAndCostAnnouncedBeforeGiving, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(500, question.DisplayPrice);
        Assert.NotNull(question.PriceNumberSet);
        Assert.Equal(900, question.PriceNumberSet.Minimum);
        Assert.Equal(900, question.PriceNumberSet.Maximum);
        Assert.Equal(0, question.PriceNumberSet.Step);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("Has the cost been announced?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("Maybe", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme2_Question_6()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(1)?.Questions.ElementAtOrDefault(5);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.WithSecret, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(600, question.DisplayPrice);
        Assert.NotNull(question.PriceNumberSet);
        Assert.Equal(1000, question.PriceNumberSet.Minimum);
        Assert.Equal(1000, question.PriceNumberSet.Maximum);
        Assert.Equal(0, question.PriceNumberSet.Step);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("Is there such a thing as too many oleds?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("No", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
        
    [Fact]
    public async Task Should_Load_Round1_Theme2_Question_7()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(1)?.Questions.ElementAtOrDefault(6);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.WithSecretWithoutQuestion, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(700, question.DisplayPrice);
        Assert.NotNull(question.PriceNumberSet);
        Assert.Equal(500, question.PriceNumberSet.Minimum);
        Assert.Equal(500, question.PriceNumberSet.Maximum);
        Assert.Equal(0, question.PriceNumberSet.Step);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("How can there be a secret without a question?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("We'll find out", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme3_Question_1()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(2)?.Questions.ElementAtOrDefault(0);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.Standard, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(100, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("How does a question with a button work?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("I guess you click something?", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme3_Question_2()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(2)?.Questions.ElementAtOrDefault(1);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.WithStake, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(200, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("Is the earth flat?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("No", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme3_Question_3()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(2)?.Questions.ElementAtOrDefault(2);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.NoRisk, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(300, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("Are you happy?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("Any answer is correct", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme3_Question_4()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(2)?.Questions.ElementAtOrDefault(3);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.ForAll, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(400, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("What type of animal are the skavens based on?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("Rats", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme3_Question_5()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(2)?.Questions.ElementAtOrDefault(4);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.WithStakeForAll, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(500, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("WAAAAAAAAGH?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("Yes", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme3_Question_6()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(2)?.Questions.ElementAtOrDefault(5);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.Standard, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(600, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("Other type of question?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("Any answer is correct", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme4_Question_1()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(3)?.Questions.ElementAtOrDefault(0);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.Standard, question.QuestionType);
        Assert.Equal(AnswerType.Number, question.AnswerType);
        Assert.Equal(5, question.AnswerDeviation);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(100, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("How many times has Lenny played Witcher 3?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("30", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme4_Question_2()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(3)?.Questions.ElementAtOrDefault(1);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.Standard, question.QuestionType);
        Assert.Equal(AnswerType.Selection, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.NotEmpty(question.AnswerOptions);
        Assert.Contains(question.AnswerOptions, x => x is { Name: "A", Value: "5000BC" });
        Assert.Contains(question.AnswerOptions, x => x is { Name: "B", Value: "69BC" });
        Assert.Contains(question.AnswerOptions, x => x is { Name: "C", Value: "0" });
        Assert.Contains(question.AnswerOptions, x => x is { Name: "D", Value: "1991" });
        Assert.Equal(200, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("What is the year in which Denis was born?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("B", question.RightAnswer);
        Assert.Equal(RightAnswerSource.AnswerOptions, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme4_Question_3()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(3)?.Questions.ElementAtOrDefault(2);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.Standard, question.QuestionType);
        Assert.Equal(AnswerType.Text, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(300, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.NotEmpty(question.AnswerItems);
        Assert.Contains(question.AnswerItems, x => x.MediaType == MediaType.Image && x.Value == $"package/assets/{package!.Id}/Images/2025-porsche-911-gts-coupe-410761234.jpg");
        Assert.Contains(question.AnswerItems, x => x.MediaType == MediaType.Image && x.Value == $"package/assets/{package!.Id}/Images/porsche-cayenne-turbo-gt-front-3_4-angle-1999464161.jpg");
        Assert.Contains(question.AnswerItems, x => x.MediaType == MediaType.Image && x.Value == $"package/assets/{package!.Id}/Images/2023-porsche-718-cayman-front-angle-view-carbuzz-501664-1600-4205718402.jpg");
        Assert.Equal("911, Cayenne, Cayman", question.RightAnswer);
        Assert.Single(question.QuestionItems);
        Assert.Equal("Name at least 3 porsches", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("911, Cayenne, Cayman", question.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme4_Question_4()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(3)?.Questions.ElementAtOrDefault(3);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.ForAll, question.QuestionType);
        Assert.Equal(AnswerType.Selection, question.AnswerType);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.NotEmpty(question.AnswerOptions);
        Assert.Contains(question.AnswerOptions, x => x is { Name: "A", Value: "1" });
        Assert.Contains(question.AnswerOptions, x => x is { Name: "B", Value: "2" });
        Assert.Contains(question.AnswerOptions, x => x is { Name: "C", Value: "3" });
        Assert.Contains(question.AnswerOptions, x => x is { Name: "D", Value: "4" });
        Assert.Equal(400, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Single(question.QuestionItems);
        Assert.Equal("How many wheels does a car have?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal("D", question.RightAnswer);
        Assert.Equal(RightAnswerSource.AnswerOptions, question.RightAnswerSource);
    }
    
    [Fact]
    public async Task Should_Load_Round1_Theme4_Question_5()
    {
        var package = await _sut.ParseAsync(_packageId, Content);
        
        var question = package?.Rounds.FirstOrDefault()?.Themes.ElementAtOrDefault(3)?.Questions.ElementAtOrDefault(4);
        Assert.NotNull(question);
        Assert.Equal(QuestionType.Standard, question.QuestionType);
        Assert.Equal(AnswerType.Point, question.AnswerType);
        Assert.Equal(0.18, question.AnswerDeviation);
        Assert.Equal(QuestionSelectionMode.ExceptCurrent, question.SelectionMode);
        Assert.Equal("0.42,0.49,1.78", question.RightAnswer);
        Assert.Empty(question.AnswerOptions);
        Assert.Equal(500, question.DisplayPrice);
        Assert.Null(question.PriceNumberSet);
        Assert.Null(question.Theme);
        Assert.Null(question.Comments);
        Assert.Empty(question.AnswerItems);
        Assert.Equal(2, question.QuestionItems.Count);
        Assert.Equal("Where is the car?", question.QuestionItems.First().Value);
        Assert.Equal(MediaType.Text, question.QuestionItems.First().MediaType);
        Assert.Equal($"package/assets/{package!.Id}/Images/2025-porsche-911-gts-coupe-410761234.jpg", question.QuestionItems.Last().Value);
        Assert.Equal(MediaType.Image, question.QuestionItems.Last().MediaType);
        Assert.Equal(RightAnswerSource.RightAnswerValue, question.RightAnswerSource);
    }

    [Fact]
    public async Task Should_Load_Final_Round()
    {
        var package = await _sut.ParseAsync(_packageId, Content);

        Assert.NotNull(package);
        var round = package.Rounds.Last();
        Assert.NotNull(round);
        Assert.Equal(2, round.Themes.Count);
        var firstQuestion = round.Themes[0].Questions.First();
        Assert.Equal("What car does Snek drive?", firstQuestion.QuestionItems.First().Value);
        Assert.Equal("VW Polo", firstQuestion.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, firstQuestion.RightAnswerSource);
        var secondQuestion = round.Themes[1].Questions.First();
        Assert.Equal("What is the capital of Great Britain?", secondQuestion.QuestionItems.First().Value);
        Assert.Equal("London", secondQuestion.RightAnswer);
        Assert.Equal(RightAnswerSource.RightAnswerValue, secondQuestion.RightAnswerSource);
    }
}