using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Ledger;
using Bannerlord.Affinities.Tests.Fakes;
using Bannerlord.Affinities.Tests.RetainingTests;
using Xunit;

namespace Bannerlord.Affinities.Tests.LedgerTests;

public class FeeDueNoteTests
{
    private readonly Rig _rig = new();
    private readonly FeeDueNote _feeDueNote;

    public FeeDueNoteTests()
    {
        new HouseBuilder(_rig).House("dynham", Dignity.Knight);
        _feeDueNote = new FeeDueNote(
            _rig.SealIndenture, _rig.DignityRoll, new Names(new CampaignLookup(), _rig.ShireMap, new PlaceNames()));
    }

    [Fact]
    public void For_SaysWhatTheFeeBecomesAtTheWeeklyRound_ForAHouseJustDubbed()
    {
        var indenture = new Indenture("dynham", "player", 2000, 0f);

        Assert.Equal(
            " A knight's house now: at the next weekly round its fee becomes a knight's, 3500 a year.",
            _feeDueNote.For(indenture));
    }

    [Fact]
    public void For_IsEmpty_WhenTheFeeIsAlreadyTheFeeOfTheHousesDegree()
    {
        var indenture = new Indenture("dynham", "player", 3500, 0f);

        Assert.Equal("", _feeDueNote.For(indenture));
    }
}
