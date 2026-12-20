using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class PatronageAffairsTests
{
    private readonly PatronageAffairs _patronageAffairs;

    public PatronageAffairsTests()
    {
        var rig = new Rig();
        var parts = new AffairsParts(rig);
        _patronageAffairs = new PatronageAffairs(
            parts.CampaignLookup, rig.Affinity, rig.SeekIndenture,
            rig.BreakIndenture, rig.DubKnight, rig.StandingLadder, rig.PetitionManor, rig.PatronageRules, rig.StandingRules,
            parts.DistraintOfficers, parts.Names, rig.TalkOfTheShire);
    }

    [Fact]
    public void ManorAnswer_TellsTheGrantFirst_AndLeavesTheKingsOfficersToFollowIt()
    {
        Outcome outcome = _patronageAffairs.ManorAnswer(ManorPetitionResult.Granted, "neville");

        Assert.True(outcome.Succeeded);
        Assert.Equal("neville grants you a manor for your service. It costs you 40 of his favour.", outcome.Message);
        Assert.NotNull(outcome.Then);
    }

    [Fact]
    public void FieldDubbingAnswer_SaysOnlyHeIsAKnightAlready_WhenDubbedInTalkBeforeHeKnelt()
    {
        Outcome outcome = _patronageAffairs.FieldDubbingAnswer(DubbingResult.NotAnEsquire, "neville", Dignity.Knight);

        Assert.False(outcome.Succeeded);
        Assert.Equal("You are a knight already.", outcome.Message);
    }

    [Fact]
    public void FieldDubbingAnswer_KeepsTheOldRefusal_WhenHeIsBelowEsquire()
    {
        Outcome outcome = _patronageAffairs.FieldDubbingAnswer(DubbingResult.NotAnEsquire, "neville", Dignity.Commoner);

        Assert.False(outcome.Succeeded);
        Assert.Equal("Only an esquire is dubbed knight.", outcome.Message);
    }

    [Fact]
    public void FieldDubbingAnswer_DubsAsAskingWould_WhenHeIsStillAnEsquire()
    {
        Outcome outcome = _patronageAffairs.FieldDubbingAnswer(DubbingResult.Dubbed, "neville", Dignity.Esquire);

        Assert.True(outcome.Succeeded);
        Assert.StartsWith("neville dubs you knight.", outcome.Message);
    }

    [Fact]
    public void ManorAnswer_SetsNothingGoing_WhenTheManorIsRefused()
    {
        Assert.Null(_patronageAffairs.ManorAnswer(ManorPetitionResult.FavourTooLow, "neville").Then);
    }
}
