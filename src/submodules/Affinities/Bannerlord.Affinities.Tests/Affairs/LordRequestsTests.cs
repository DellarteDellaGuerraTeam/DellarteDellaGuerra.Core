using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Patronage;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class LordRequestsTests
{
    // A baron before the head of a house who does not outrank him, with whom he has no dealings.
    private static readonly TalkFacts BaronBeforeAnEqual = new(
        IsHeadOfHouse: true,
        IsEnlisted: false,
        MaySoldier: false,
        SoldiersForHim: false,
        RetainedByHim: false,
        LordIsGreater: false,
        MakesKnights: true,
        Rank: Dignity.Baron);

    private readonly LordRequests _lordRequests = new();

    [Fact]
    public void Any_IsFalse_ForABaronBeforeALordWhoDoesNotOutrankHim()
    {
        Assert.False(_lordRequests.Any(BaronBeforeAnEqual));
    }

    [Fact]
    public void Any_IsTrue_ForABaronBeforeALordWhoOutranksHim_ForHeMayAskHisLivery()
    {
        TalkFacts facts = BaronBeforeAnEqual with { LordIsGreater = true };

        Assert.True(_lordRequests.Indenture(facts));
        Assert.True(_lordRequests.Any(facts));
    }

    [Fact]
    public void Any_IsTrue_ForABaronWhoWearsTheLordsLivery_ForHeMayAskAManorOrHisRelease()
    {
        TalkFacts facts = BaronBeforeAnEqual with { RetainedByHim = true };

        Assert.True(_lordRequests.Manor(facts));
        Assert.True(_lordRequests.Leave(facts));
        Assert.True(_lordRequests.Any(facts));
    }

    [Fact]
    public void Any_IsTrue_ForACommonerBeforeAKinsmanWhoIsNotHeadOfHisHouse_ForHeMayEnlist()
    {
        TalkFacts facts = BaronBeforeAnEqual with { IsHeadOfHouse = false, MaySoldier = true, Rank = Dignity.Commoner };

        Assert.True(_lordRequests.Enlist(facts));
        Assert.True(_lordRequests.Any(facts));
    }

    [Fact]
    public void Any_IsFalse_BeforeAKinsmanWhoIsNotHeadOfHisHouse_WhenTheBaronHasNoDealingsWithHim()
    {
        TalkFacts facts = BaronBeforeAnEqual with { IsHeadOfHouse = false, LordIsGreater = true };

        Assert.False(_lordRequests.Any(facts));
    }

    [Fact]
    public void Enlist_IsNotOffered_ToAManAlreadyInACompany()
    {
        TalkFacts facts = BaronBeforeAnEqual with { MaySoldier = true, IsEnlisted = true };

        Assert.False(_lordRequests.Enlist(facts));
    }

    [Fact]
    public void Discharge_IsOffered_OnlyBeforeTheLordHeSoldiersFor()
    {
        TalkFacts facts = BaronBeforeAnEqual with { IsEnlisted = true, SoldiersForHim = true };

        Assert.True(_lordRequests.Discharge(facts));
        Assert.True(_lordRequests.Any(facts));
        Assert.False(_lordRequests.Discharge(facts with { SoldiersForHim = false }));
    }

    [Theory]
    [InlineData(Dignity.Gentleman, false)]
    [InlineData(Dignity.Esquire, true)]
    [InlineData(Dignity.Knight, false)]
    public void Dubbing_IsOffered_OnlyToAnEsquireBeforeAHouseThatMakesKnights(Dignity rank, bool offered)
    {
        TalkFacts facts = BaronBeforeAnEqual with { Rank = rank };

        Assert.Equal(offered, _lordRequests.Dubbing(facts));
        Assert.False(_lordRequests.Dubbing(facts with { MakesKnights = false }));
    }

    [Theory]
    [InlineData(Dignity.Gentleman, false)]
    [InlineData(Dignity.Esquire, false)]
    [InlineData(Dignity.Knight, true)]
    [InlineData(Dignity.Baron, false)]
    public void Promise_IsOffered_OnlyToAKnightHeRetains(Dignity rank, bool offered)
    {
        TalkFacts facts = BaronBeforeAnEqual with { Rank = rank, RetainedByHim = true };

        Assert.Equal(offered, _lordRequests.Promise(facts));
    }

    [Fact]
    public void Promise_IsNotOffered_ToAKnightOfAnotherLordsAffinity()
    {
        TalkFacts facts = BaronBeforeAnEqual with { Rank = Dignity.Knight, RetainedByHim = false };

        Assert.False(_lordRequests.Promise(facts));
    }

    [Fact]
    public void Indenture_IsNotOffered_BeforeTheLordWhoseLiveryHeWearsAlready()
    {
        TalkFacts facts = BaronBeforeAnEqual with { LordIsGreater = true, RetainedByHim = true };

        Assert.False(_lordRequests.Indenture(facts));
    }

    [Fact]
    public void LeaveWords_StateWhatTheReleaseCostsBeforeHeAsks()
    {
        Assert.Equal(
            "I ask to be released from my indenture. (You give up all the favour you have won, and any office that came with the livery)",
            _lordRequests.LeaveWords());
    }
}
