using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.JurisdictionTests;
using Xunit;
using Xunit.Abstractions;

namespace Bannerlord.Affinities.Tests.OfficesTests;

/// <summary>
/// Measures how many degrees the round that fills vacant offices reads. Every candidate for every
/// office is weighed against the office's degree and his patron's, as at a new game's first muster
/// when every office stands empty.
/// </summary>
public class FillVacanciesDegreeReadsTests
{
    private const string Crown = "york";
    private const int Offices = 20;
    private const int Retainers = 20;

    private readonly ITestOutputHelper _output;
    private readonly Rig _rig = new();
    private readonly CountingPeerage _countingPeerage;
    private readonly OfficeCandidates _officeCandidates;
    private readonly FillVacanciesUseCase _fillVacanciesUseCase;

    public FillVacanciesDegreeReadsTests(ITestOutputHelper output)
    {
        _output = output;
        _countingPeerage = new CountingPeerage(_rig.World);
        var dignityRoll = new DignityRoll(_rig.Standings, _rig.World, _countingPeerage);
        var officeRegister = new OfficeRegister(_rig.Offices, _rig.World, dignityRoll, _rig.OfficeCatalogue);
        _officeCandidates = new OfficeCandidates(
            _rig.Offices, officeRegister, _rig.Affinity, _rig.ShireMap, _rig.World, _rig.World);
        _fillVacanciesUseCase = new FillVacanciesUseCase(
            _rig.Offices, _rig.OfficePatrons, officeRegister, _officeCandidates, _rig.ShireMap,
            new OfficeRewards(_rig.Offices, _rig.Affinity, _rig.GoodLordship, _rig.RetainingRules), dignityRoll);

        ShireFixtures.Govern(_rig, ShireFixtures.Royal("essex", Crown, ShireFixtures.Village("v1")));
        _rig.World.LordBySettlement["v1"] = Crown;
        ShireFixtures.AddHouseOfRank(_rig, Crown, Dignity.Earl);

        for (int i = 0; i < Retainers; i++)
        {
            string clanId = "retainer" + i.ToString("00");
            ShireFixtures.AddHouseOfRank(_rig, clanId, Dignity.Knight);
            _rig.Indentures.Save(new Indenture(clanId, Crown, 0, 0f));
        }

        for (int i = 0; i < Offices; i++)
        {
            _rig.Offices.Save(new Office("office" + i.ToString("00"), OfficeKind.JusticeOfThePeace, "essex", "essex"));
        }
    }

    [Fact]
    public void Execute_ReadsEachHousesDegreeOnce_WhereWeighingTheCandidatesOfEveryOfficeReadsItForEach()
    {
        // What the round asked before: every office weighs every candidate, reading degrees each time.
        foreach (Office office in _rig.Offices.GetAll())
        {
            _officeCandidates.For(office, Crown);
        }

        int readsWeighingEveryOffice = _countingPeerage.Asked;

        int filled = _fillVacanciesUseCase.Execute(0f, null).Count;
        int readsInTheRound = _countingPeerage.Asked - readsWeighingEveryOffice;

        _output.WriteLine(
            $"{Offices} offices, {Retainers} retainers: {readsWeighingEveryOffice} degree reads weighing every "
            + $"office's candidates unheld, {readsInTheRound} in the held round, {filled} offices filled.");
        Assert.True(filled > 0);
        Assert.True(readsWeighingEveryOffice >= Offices * Retainers);
        Assert.True(readsInTheRound <= Retainers + 1);
    }
}
