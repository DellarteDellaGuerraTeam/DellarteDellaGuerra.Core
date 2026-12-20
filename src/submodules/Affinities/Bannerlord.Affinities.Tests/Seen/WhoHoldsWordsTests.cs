using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Seen;
using Xunit;

namespace Bannerlord.Affinities.Tests.SeenTests;

public class WhoHoldsWordsTests
{
    private readonly WhoHoldsWords _whoHoldsWords = new();

    private static OfficeHeld Held(string name, string holder, string? patron = "York", bool heldByYou = false, bool inYourGift = false) =>
        new(name, OfficeKind.Sheriff, name, holder, heldByYou, patron, inYourGift);

    private static OfficeHeld Vacant(string name, string? patron = "Cobham", string? refusal = null, bool inYourGift = false) =>
        new(name, OfficeKind.Steward, name, null, false, patron, inYourGift, refusal, 15);

    private static WhoHoldsFacts Facts(OfficeHeld[] shireOffices, OfficeHeld[] placeOffices, string? governor = "York") =>
        new("Dover", "Kent", "Royal shire", governor, shireOffices, placeOffices);

    [Fact]
    public void Title_NamesThePlace()
    {
        Assert.Equal("Who holds office at Dover", _whoHoldsWords.Title(Facts(new OfficeHeld[0], new OfficeHeld[0])));
    }

    [Fact]
    public void Text_OpensWithTheShireAndItsGovernor()
    {
        string text = _whoHoldsWords.Text(Facts(new OfficeHeld[0], new OfficeHeld[0]));

        Assert.StartsWith("Dover lies in Kent (Royal shire), governed by York.", text);
    }

    [Fact]
    public void Text_TellsWhoHoldsEachPlace_AndOfWhoseGift()
    {
        string text = _whoHoldsWords.Text(Facts(new[] { Held("Sheriff of Kent", "Beaumont") }, new OfficeHeld[0]));

        Assert.Contains("\nSheriff of Kent: Beaumont, of York's gift.", text);
    }

    [Fact]
    public void Text_TellsAPlaceThePlayerHolds()
    {
        string text = _whoHoldsWords.Text(Facts(new[] { Held("Sheriff of Kent", "Player", heldByYou: true) }, new OfficeHeld[0]));

        Assert.Contains("\nSheriff of Kent: you hold it, of York's gift.", text);
    }

    [Fact]
    public void Text_TellsAVacantPlaceOpenToThePlayer_AndWhatItCosts()
    {
        string text = _whoHoldsWords.Text(Facts(new OfficeHeld[0], new[] { Vacant("Steward of Dover") }));

        Assert.Contains("\nSteward of Dover: vacant, Cobham's to give. You may petition for it (15 favour spent).", text);
        Assert.EndsWith("One vacant place here is open to your petition.", text);
    }

    [Fact]
    public void Text_TellsWhyAVacantPlaceIsClosedToThePlayer_InTheOfficesPagesWords()
    {
        string text = _whoHoldsWords.Text(Facts(new OfficeHeld[0], new[] { Vacant("Steward of Dover", refusal: "It asks favour of 30.") }));

        Assert.Contains("\nSteward of Dover: vacant, Cobham's to give. It asks favour of 30.", text);
        Assert.EndsWith("No vacant place here is open to you yet.", text);
    }

    [Fact]
    public void Text_TellsAVacantPlaceInThePlayersOwnGift_WithoutOfferingIt()
    {
        WhoHoldsFacts facts = Facts(new OfficeHeld[0], new[] { Vacant("Steward of Dover", inYourGift: true, refusal: "The office is in your own gift.") });

        Assert.Contains("\nSteward of Dover: vacant, yours to give.", _whoHoldsWords.Text(facts));
        Assert.Empty(_whoHoldsWords.Choices(facts));
    }

    [Fact]
    public void Text_TellsAVacantPlaceInNobodysGift_WithoutOfferingIt()
    {
        WhoHoldsFacts facts = Facts(new[] { Vacant("Justice of the Peace of Kent", patron: null) }, new OfficeHeld[0]);

        Assert.Contains("\nJustice of the Peace of Kent: vacant, in nobody's gift.", _whoHoldsWords.Text(facts));
        Assert.EndsWith("No place here stands vacant for the asking.", _whoHoldsWords.Text(facts));
    }

    [Fact]
    public void Text_SaysSo_WhenThePlaceLiesInNoShire()
    {
        var facts = new WhoHoldsFacts("Hideout", null, null, null, new OfficeHeld[0], new OfficeHeld[0]);

        Assert.Equal("Hideout lies in no shire the heralds know, and nobody here holds office.", _whoHoldsWords.Text(facts));
    }

    [Fact]
    public void Choices_OfferEveryVacantPlaceInAnothersGift_OpenOrClosed()
    {
        WhoHoldsFacts facts = Facts(
            new[] { Held("Sheriff of Kent", "Beaumont"), Vacant("Justice of the Peace of Kent", refusal: "It asks for an esquire or better.") },
            new[] { Vacant("Steward of Dover") });

        IReadOnlyList<OfficeHeld> choices = _whoHoldsWords.Choices(facts);

        Assert.Equal(new[] { "Justice of the Peace of Kent", "Steward of Dover" }, choices.Select(choice => choice.OfficeName));
        Assert.Equal(new[] { false, true }, choices.Select(_whoHoldsWords.MayPetition));
    }

    [Fact]
    public void ChoiceLabel_GivesTheFavourSpent_ForAnOpenPlace()
    {
        Assert.Equal("Steward of Dover (-15 favour)", _whoHoldsWords.ChoiceLabel(Vacant("Steward of Dover")));
        Assert.Equal("In the gift of Cobham.", _whoHoldsWords.ChoiceHint(Vacant("Steward of Dover")));
    }

    [Fact]
    public void ChoiceHint_GivesTheRefusal_ForAClosedPlace()
    {
        OfficeHeld closed = Vacant("Steward of Dover", refusal: "Your house stands above its patron's.");

        Assert.Equal("Steward of Dover", _whoHoldsWords.ChoiceLabel(closed));
        Assert.Equal("Your house stands above its patron's.", _whoHoldsWords.ChoiceHint(closed));
    }

    [Fact]
    public void ChoiceLine_PutsThePlaceFirst_AndWhoseGiftAndTheFavourSpentAfter()
    {
        var layout = new ChoiceLayout();
        var open = new WindowChoice("dover:Steward", _whoHoldsWords.ChoiceLine(Vacant("Steward of Dover")), true);

        Assert.Equal("Steward of Dover: in the gift of Cobham; 15 of your favour is spent on the asking.",
            _whoHoldsWords.ChoiceLine(Vacant("Steward of Dover")));
        Assert.Equal("Steward of Dover", layout.Label(open));
    }

    [Fact]
    public void ChoiceShortReason_IsTheRefusalUpToItsFirstPause()
    {
        OfficeHeld tooLittle = Vacant("Steward of Dover", refusal: "It asks favour of 30.");
        OfficeHeld above = Vacant("Steward of Dover", refusal: "Your house stands above its patron's, and he will not have you.");

        Assert.Equal("it asks favour of 30", _whoHoldsWords.ChoiceShortReason(tooLittle));
        Assert.Equal("your house stands above its patron's", _whoHoldsWords.ChoiceShortReason(above));
    }
}
