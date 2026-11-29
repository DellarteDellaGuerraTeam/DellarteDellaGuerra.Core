using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.OfficesTests;

public class ReviewOfficesUseCaseTests
{
    private const string Crown = "york";

    private readonly Rig _rig = new();

    public ReviewOfficesUseCaseTests()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", Crown, ShireFixtures.Village("v1")));
    }

    private Office Appoint(string id, OfficeKind kind, string holderClanId, string patronId, float day = 0f)
    {
        var office = new Office(id, kind, kind == OfficeKind.Bailiff ? "v1" : "essex", "essex");
        _rig.OfficeRegister.Appoint(office, holderClanId, patronId, day);

        return _rig.Offices.Find(id)!;
    }

    [Fact]
    public void Execute_ReturnsNothing_WhenEveryOfficeIsInOrder()
    {
        Appoint("o", OfficeKind.JusticeOfThePeace, "clan_a", Crown);

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(10f);

        Assert.Empty(vacancies);
        Assert.Equal("clan_a", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_SkipsVacantOffices_Always()
    {
        _rig.Offices.Save(new Office("o", OfficeKind.JusticeOfThePeace, "essex", "essex"));

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(10f);

        Assert.Empty(vacancies);
    }

    [Fact]
    public void Execute_VacatesWithTermEnded_WhenTheTermEndsExactlyToday()
    {
        Appoint("o", OfficeKind.Sheriff, "clan_a", Crown, 10f);

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(94f);

        Assert.Equal(VacancyReason.TermEnded, Assert.Single(vacancies).Reason);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_VacatesWithTermEnded_WhenTheTermEndedBeforeToday()
    {
        Appoint("o", OfficeKind.Sheriff, "clan_a", Crown, 10f);

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(120f);

        Assert.Equal(VacancyReason.TermEnded, Assert.Single(vacancies).Reason);
    }

    [Fact]
    public void Execute_KeepsTheOfficer_WhenTheTermEndsTomorrow()
    {
        Appoint("o", OfficeKind.Sheriff, "clan_a", Crown, 10f);

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(93f);

        Assert.Empty(vacancies);
        Assert.Equal("clan_a", _rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_VacatesWithNewPatron_WhenTheGiftHasPassedToAnotherHouse()
    {
        Appoint("o", OfficeKind.JusticeOfThePeace, "clan_a", "lancaster");

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(10f);

        Assert.Equal(VacancyReason.NewPatron, Assert.Single(vacancies).Reason);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_VacatesWithNewPatron_WhenTheGiftHasNoPatronAnyMore()
    {
        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", null));
        Appoint("o", OfficeKind.JusticeOfThePeace, "clan_a", Crown);

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(10f);

        Assert.Equal(VacancyReason.NewPatron, Assert.Single(vacancies).Reason);
    }

    [Fact]
    public void Execute_VacatesWithNewPatron_WhenTheLordOfTheSeatChanged()
    {
        _rig.World.LordBySettlement["v1"] = "clan_new_lord";
        Appoint("o", OfficeKind.Bailiff, "clan_a", "clan_old_lord");

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(10f);

        Assert.Equal(VacancyReason.NewPatron, Assert.Single(vacancies).Reason);
    }

    [Fact]
    public void Execute_VacatesWithAtWarWithPatron_WhenTheHolderIsAtWarWithThePatron()
    {
        Appoint("o", OfficeKind.JusticeOfThePeace, "clan_a", Crown);
        _rig.World.SetAtWar("clan_a", Crown);

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(10f);

        Assert.Equal(VacancyReason.AtWarWithPatron, Assert.Single(vacancies).Reason);
        Assert.Null(_rig.Offices.Find("o")!.HolderClanId);
    }

    [Fact]
    public void Execute_VacatesWithTermEnded_BeforeNewPatron()
    {
        Appoint("o", OfficeKind.Sheriff, "clan_a", "lancaster", 10f);

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(94f);

        Assert.Equal(VacancyReason.TermEnded, Assert.Single(vacancies).Reason);
    }

    [Fact]
    public void Execute_VacatesWithNewPatron_BeforeAtWarWithPatron()
    {
        Appoint("o", OfficeKind.JusticeOfThePeace, "clan_a", "lancaster");
        _rig.World.SetAtWar("clan_a", "lancaster");

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(10f);

        Assert.Equal(VacancyReason.NewPatron, Assert.Single(vacancies).Reason);
    }

    [Fact]
    public void Execute_ReportsTheOfficeAsItStoodWhileHeld_WhenItFallsVacant()
    {
        Appoint("o", OfficeKind.Sheriff, "clan_a", Crown, 10f);

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(94f);

        Office reported = Assert.Single(vacancies).Office;
        Assert.Equal("clan_a", reported.HolderClanId);
        Assert.Equal(Crown, reported.GrantedByPatronId);
    }

    [Fact]
    public void Execute_ReportsEveryOfficeThatFellVacant_AndKeepsTheOthers()
    {
        Appoint("kept", OfficeKind.JusticeOfThePeace, "clan_a", Crown);
        Appoint("expired", OfficeKind.Sheriff, "clan_b", Crown, 0f);
        Appoint("lost", OfficeKind.Bailiff, "clan_c", "clan_old_lord");

        IReadOnlyList<Vacancy> vacancies = _rig.ReviewOffices.Execute(100f);

        Assert.Equal(2, vacancies.Count);
        Assert.Equal("clan_a", _rig.Offices.Find("kept")!.HolderClanId);
    }
}
