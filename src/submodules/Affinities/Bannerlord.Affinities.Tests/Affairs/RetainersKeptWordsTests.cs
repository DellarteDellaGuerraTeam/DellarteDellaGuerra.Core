using System.Collections.Generic;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.AffairsTests;

public class RetainersKeptWordsTests
{
    private static readonly Indenture Basset = new("basset", "player", 2000, 6f);
    private static readonly Indenture Dynham = new("dynham", "player", 2000, 6f);

    private readonly FakeIndentureRepository _indentures = new();
    private readonly RetainersKeptWords _retainersKeptWords;

    public RetainersKeptWordsTests()
    {
        _retainersKeptWords = new RetainersKeptWords(_indentures, new DailyRate());
    }

    [Fact]
    public void ForTheWeek_TellsThatAllKeepHisLiveryAndWhatTheirFeesComeToAWeek_WhenNothingChanged()
    {
        _indentures.Save(Basset);
        _indentures.Save(Dynham);
        int week = new DailyRate().Of(2000) * 7 * 2;

        Assert.Equal(
            "Your 2 retainers keep your livery. Their fees come to " + week + " denars a week.",
            Week());
    }

    [Fact]
    public void ForTheWeek_SpeaksOfOneRetainer_WhenHeHasOnlyOne()
    {
        _indentures.Save(Basset);
        int week = new DailyRate().Of(2000) * 7;

        Assert.Equal("Your retainer keeps your livery. The fee comes to " + week + " denars a week.", Week());
    }

    [Fact]
    public void ForTheWeek_SaysNothing_WhenHeHasNoRetainers()
    {
        Assert.Null(Week());
    }

    [Fact]
    public void ForTheWeek_SaysNothing_WhenHeHasNoHouse()
    {
        _indentures.Save(Basset);

        Assert.Null(_retainersKeptWords.ForTheWeek(
            null, new string[0], Review(), new Indenture[0], new Indenture[0], Round()));
    }

    [Fact]
    public void ForTheWeek_SaysNothing_WhenHisFeesWentUnpaid()
    {
        _indentures.Save(Basset);

        Assert.Null(Week(unpaid: new[] { "player" }));
    }

    [Fact]
    public void ForTheWeek_SaysNothing_WhenARetainerLeftHim()
    {
        _indentures.Save(Basset);

        Assert.Null(Week(round: Round(left: new[] { Dynham })));
    }

    [Fact]
    public void ForTheWeek_SaysNothing_WhenTheReviewEndedAnIndentureOfHis()
    {
        _indentures.Save(Basset);
        AffinityReview review = new(new[] { Dynham }, new Indenture[0], new Indenture[0], new Indenture[0]);

        Assert.Null(Week(review: review));
    }

    [Fact]
    public void ForTheWeek_SaysNothing_WhenARetainerJoinedHimThisWeek()
    {
        _indentures.Save(Basset);
        _indentures.Save(Dynham);

        Assert.Null(Week(round: Round(sealedToday: new[] { Dynham })));
    }

    [Fact]
    public void ForTheWeek_SaysNothing_WhenARetainerOfHisWasDubbed()
    {
        _indentures.Save(Basset);

        Assert.Null(Week(dubbed: new[] { Basset }));
    }

    [Fact]
    public void ForTheWeek_SaysNothing_WhenAFeeOfHisWasReRated()
    {
        _indentures.Save(Basset);

        Assert.Null(Week(reRated: new[] { Basset }));
    }

    [Fact]
    public void ForTheWeek_SpeaksStill_WhenTheChangesWereAnotherLordsAffair()
    {
        _indentures.Save(Basset);
        var other = new Indenture("grey", "neville", 2000, 6f);

        Assert.NotNull(Week(
            dubbed: new[] { other }, reRated: new[] { other }, round: Round(sealedToday: new[] { other }, left: new[] { other })));
    }

    private string? Week(
        IReadOnlyList<string>? unpaid = null,
        AffinityReview? review = null,
        IReadOnlyList<Indenture>? dubbed = null,
        IReadOnlyList<Indenture>? reRated = null,
        RetainingRound? round = null) =>
        _retainersKeptWords.ForTheWeek(
            "player", unpaid ?? new string[0], review ?? Review(), dubbed ?? new Indenture[0],
            reRated ?? new Indenture[0], round ?? Round());

    private static AffinityReview Review() =>
        new(new Indenture[0], new Indenture[0], new Indenture[0], new Indenture[0]);

    private static RetainingRound Round(IReadOnlyList<Indenture>? sealedToday = null, IReadOnlyList<Indenture>? left = null) =>
        new(sealedToday ?? new Indenture[0], left ?? new Indenture[0]);
}