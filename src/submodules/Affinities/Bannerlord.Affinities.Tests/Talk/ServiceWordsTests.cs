using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Ledger;
using Xunit;

namespace Bannerlord.Affinities.Tests.TalkTests;

public class ServiceWordsTests
{
    private readonly ServiceWords _serviceWords = new();
    private readonly NextRewardWords _nextRewardWords = new(new PatronageRules(), new StandingRules());

    [Fact]
    public void FromYourLord_SpeaksTheServicePagesRowInTheFirstPerson_AndSaysTheFeeIsPaid()
    {
        string row = _nextRewardWords.For(Dignity.Knight, 55, false);

        string said = _serviceWords.FromYourLord(new OwnLordFacts(55, row, 3500, false));

        Assert.Equal(
            "You stand well with me. I would promise you a barony in my feud. At 60 I would grant a manor. "
            + "Your fee of 3500 a year is paid as it falls due.",
            said);
    }

    [Fact]
    public void FromYourLord_OwnsHeIsBehindWithTheFees_WhenHeCannotShowAWeeksFees()
    {
        string said = _serviceWords.FromYourLord(new OwnLordFacts(70, _nextRewardWords.For(Dignity.Baron, 70, false), 5000, true));

        Assert.Equal(
            "I hold you high in my favour. I would hear a petition for a manor. Favour also opens the offices in my gift. "
            + "I own I am behind with my men's fees, your 5000 a year among them.",
            said);
    }

    [Fact]
    public void FromYourLord_TellsAnEsquireAtWhatFavourHeWouldDubHim()
    {
        string said = _serviceWords.FromYourLord(new OwnLordFacts(0, _nextRewardWords.For(Dignity.Esquire, 0, false), 2000, false));

        Assert.StartsWith(
            "You have yet to earn my favour. At 40 favour I would dub you after a battle won at my side against another lord's men.",
            said);
    }

    [Fact]
    public void FromYourMan_TellsHisDegreeHisFeeAndARecentBattleAtYourSide()
    {
        Assert.Equal(
            "My house is an esquire's house, and yours to command. My fee of 2000 a year is paid, and I thank you for it. "
            + "We won a battle at your side on 3 Spring.",
            _serviceWords.FromYourMan(new RetainerFacts("an esquire", 2000, false, "3 Spring")));
        Assert.Equal(
            "My house is a knight's house, and yours to command. My fee of 3500 a year is slow in coming, and my men grumble.",
            _serviceWords.FromYourMan(new RetainerFacts("a knight", 3500, true, null)));
    }
}
