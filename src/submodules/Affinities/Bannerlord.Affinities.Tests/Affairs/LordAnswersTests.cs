using Bannerlord.Affinities.Affairs;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class LordAnswersTests
{
    private readonly LordAnswers _lordAnswers = new();

    [Fact]
    public void EachGrantedRequest_HasAnAnswerOfItsOwn()
    {
        string[] answers =
        {
            _lordAnswers.Enlisted(), _lordAnswers.Discharged(), _lordAnswers.Retained(), _lordAnswers.Dubbed(),
            _lordAnswers.ManorGranted(), _lordAnswers.Promised(), _lordAnswers.Released()
        };

        Assert.Equal(answers.Length, answers.Distinct().Count());
    }

    [Fact]
    public void Promised_GivesTheLordsWord()
    {
        Assert.Equal("So be it. You have my word on it.", _lordAnswers.Promised());
    }

    [Fact]
    public void TheOtherAnswers_FitTheirRequests()
    {
        Assert.Equal("Then ride with my company. You will have your wages.", _lordAnswers.Enlisted());
        Assert.Equal("Go, then. You have my leave.", _lordAnswers.Discharged());
        Assert.Equal("Then wear my livery. You are my man, and I will be a good lord to you.", _lordAnswers.Retained());
        Assert.Equal("Kneel. Rise a knight, and bear it well.", _lordAnswers.Dubbed());
        Assert.Equal("The land is yours, to hold of my gift.", _lordAnswers.ManorGranted());
        Assert.Equal("Go, then. I release you from your indenture.", _lordAnswers.Released());
    }
}
