using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.AccountsTests;

public class CloseDayUseCaseTests
{
    private readonly Rig _rig = new();

    private sealed class StubAccountSource : IAccountSource
    {
        private readonly IReadOnlyList<AccountLine> _lines;

        public StubAccountSource(params AccountLine[] lines)
        {
            _lines = lines;
        }

        public IReadOnlyList<AccountLine> Draw() => _lines;
    }

    private CloseDayUseCase CloseDayOver(params IAccountSource[] sources)
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Ecclesiastical("ely", "york", "see_ely", "Ely"));

        return new CloseDayUseCase(sources, _rig.AccountBook, _rig.ShireMap, _rig.SeeTreasury,
            new SeeFeeRelief(_rig.Offices, _rig.OfficeCatalogue, _rig.DailyRate, _rig.ShireMap, _rig.SeeTreasury));
    }

    [Fact]
    public void DrawUp_PutsTheLinesOfEverySourceInTheBook_SummedPerPartyAndKind()
    {
        CloseDayUseCase closeDay = CloseDayOver(
            new StubAccountSource(new AccountLine("clan_a", AccountKind.ManorRents, 30)),
            new StubAccountSource(
                new AccountLine("clan_a", AccountKind.ManorRents, 12),
                new AccountLine("clan_b", AccountKind.OfficeFees, 5)));

        closeDay.DrawUp();

        Assert.Equal(42, _rig.AccountBook.NetOf("clan_a"));
        Assert.Equal(5, _rig.AccountBook.NetOf("clan_b"));
    }

    [Fact]
    public void DrawUp_KeepsTheDayTheBookWasDrawnUpOn_UntilTheNextDrawing()
    {
        var source = new StubAccountSource(new AccountLine("clan_a", AccountKind.OfficeFeesPaid, -60));
        CloseDayUseCase closeDay = CloseDayOver(source);

        closeDay.DrawUp(91f);
        float? beforeTheNextRound = _rig.AccountBook.DrawnUpOn;
        closeDay.Execute(92f);

        Assert.Equal(91f, beforeTheNextRound);
        Assert.Equal(92f, _rig.AccountBook.DrawnUpOn);
    }

    [Fact]
    public void DrawUp_DepositsNothing_EvenForASee()
    {
        CloseDayUseCase closeDay = CloseDayOver(
            new StubAccountSource(new AccountLine("see_ely", AccountKind.ShireFarm, 150)));

        closeDay.DrawUp();

        Assert.Equal(150, _rig.AccountBook.NetOf("see_ely"));
        Assert.Equal(0, _rig.SeeTreasury.BalanceOf("see_ely"));
    }

    [Fact]
    public void DrawUp_ReplacesYesterdaysBook_WhenRunAgain()
    {
        var source = new StubAccountSource(new AccountLine("clan_a", AccountKind.ManorRents, 30));
        CloseDayUseCase closeDay = CloseDayOver(source);

        closeDay.DrawUp();
        closeDay.DrawUp();

        Assert.Equal(30, _rig.AccountBook.NetOf("clan_a"));
    }

    [Fact]
    public void Execute_DepositsTheNetOfASeeInItsTreasury_Always()
    {
        CloseDayUseCase closeDay = CloseDayOver(new StubAccountSource(
            new AccountLine("see_ely", AccountKind.ShireFarm, 150),
            new AccountLine("see_ely", AccountKind.OfficeFeesPaid, -30)));

        closeDay.Execute();

        Assert.Equal(120, _rig.SeeTreasury.BalanceOf("see_ely"));
    }

    [Fact]
    public void Execute_DepositsNothingForAHouse_AndStillBooksIt()
    {
        CloseDayUseCase closeDay = CloseDayOver(new StubAccountSource(new AccountLine("clan_a", AccountKind.ManorRents, 30)));

        closeDay.Execute();

        Assert.Equal(0, _rig.SeeTreasury.BalanceOf("clan_a"));
        Assert.Equal(30, _rig.AccountBook.NetOf("clan_a"));
    }

    [Fact]
    public void Execute_DepositsAgainEachDay_WhenRunOnSeveralDays()
    {
        CloseDayUseCase closeDay = CloseDayOver(new StubAccountSource(new AccountLine("see_ely", AccountKind.ShireFarm, 150)));

        closeDay.Execute();
        closeDay.Execute();

        Assert.Equal(300, _rig.SeeTreasury.BalanceOf("see_ely"));
    }

    [Fact]
    public void Execute_DepositsNothing_WhenTheSeeHasNoAccounts()
    {
        CloseDayUseCase closeDay = CloseDayOver(new StubAccountSource());

        closeDay.Execute();

        Assert.Equal(0, _rig.SeeTreasury.BalanceOf("see_ely"));
        Assert.Empty(_rig.AccountBook.Parties());
    }

    [Fact]
    public void Execute_DepositsTheFarmLessOfficeFees_ThroughTheWholeRig()
    {
        ShireFixtures.Govern(
            _rig, ShireFixtures.Ecclesiastical("ely", "york", "see_ely", "Ely", ShireFixtures.Town("t1")));
        _rig.World.LordBySettlement["t1"] = "clan_a";
        _rig.World.TaxBySettlement["t1"] = 1000;
        _rig.Offices.Save(new Office("ely:JusticeOfThePeace", OfficeKind.JusticeOfThePeace, "ely", "ely", "clan_b", "see_ely"));

        _rig.CloseDay.Execute();

        Assert.Equal(120, _rig.SeeTreasury.BalanceOf("see_ely"));
        Assert.Equal(30, _rig.AccountBook.NetOf("clan_b"));
    }
}
