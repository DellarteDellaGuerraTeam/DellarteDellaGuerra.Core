using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;
using Xunit.Abstractions;

namespace Bannerlord.Affinities.Tests.RetainingTests;

/// <summary>
/// Measures how many degrees the weekly round of retaining reads. The round weighs every house
/// against every other as its lord, and each weighing reads both degrees, so without the roll
/// held still the reads grow with the square of the houses.
/// </summary>
public class LordsRetainDegreeReadsTests
{
    private const int Houses = 30;

    private readonly ITestOutputHelper _output;
    private readonly Rig _rig = new();
    private readonly CountingPeerage _countingPeerage;
    private readonly Suitors _suitors;
    private readonly LordsRetainUseCase _lordsRetainUseCase;
    private readonly List<string> _clanIds = new();

    public LordsRetainDegreeReadsTests(ITestOutputHelper output)
    {
        _output = output;
        _countingPeerage = new CountingPeerage(_rig.World);
        var dignityRoll = new DignityRoll(_rig.Standings, _rig.World, _countingPeerage);
        var sealIndenture = new SealIndentureUseCase(
            _rig.Indentures, _rig.World, dignityRoll, _rig.Affinity, _rig.RetainingRules);
        _suitors = new Suitors(
            _rig.World, _rig.World, _rig.Indentures, sealIndenture, _rig.RetainerWillingness, _rig.RetainingRules,
            dignityRoll);
        _lordsRetainUseCase = new LordsRetainUseCase(
            _rig.Indentures, _rig.World, sealIndenture, _suitors, _rig.GoodLordship, _rig.RetainingRules,
            _rig.OfficeRegister, dignityRoll);

        var houseBuilder = new HouseBuilder(_rig);
        Dignity[] degrees = { Dignity.Gentleman, Dignity.Esquire, Dignity.Knight, Dignity.Baron, Dignity.Earl };

        for (int i = 0; i < Houses; i++)
        {
            string clanId = "house" + i.ToString("00");
            houseBuilder.House(clanId, degrees[i % degrees.Length]);
            _rig.World.RealmByClan[clanId] = "realm";
            _clanIds.Add(clanId);
        }
    }

    [Fact]
    public void Execute_ReadsEachHousesDegreeOnce_WhereWeighingEveryPairReadsItForEachPair()
    {
        // What the round asked before: every house weighs every other as its lord.
        foreach (string clanId in _clanIds)
        {
            foreach (string lordClanId in _clanIds)
            {
                _suitors.Refusal(clanId, lordClanId);
            }
        }

        int readsWeighingEveryPair = _countingPeerage.Asked;

        RetainingRound round = _lordsRetainUseCase.Execute(_clanIds, null, 0f);
        int readsInTheRound = _countingPeerage.Asked - readsWeighingEveryPair;

        _output.WriteLine(
            $"{Houses} houses: {readsWeighingEveryPair} degree reads weighing every pair unheld, "
            + $"{readsInTheRound} in the held round, {round.Sealed.Count} indentures sealed.");
        Assert.NotEmpty(round.Sealed);
        Assert.True(readsWeighingEveryPair >= Houses * (Houses - 1));
        Assert.True(readsInTheRound <= Houses);
    }

    [Fact]
    public void Execute_ReadsTheDegreesAfresh_InTheNextRound()
    {
        _lordsRetainUseCase.Execute(_clanIds, null, 0f);
        int afterFirstRound = _countingPeerage.Asked;

        _lordsRetainUseCase.Execute(_clanIds, null, 7f);

        Assert.True(_countingPeerage.Asked > afterFirstRound);
    }
}
