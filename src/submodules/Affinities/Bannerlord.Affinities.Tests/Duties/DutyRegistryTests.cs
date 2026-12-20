using Bannerlord.Affinities.DI;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Registry;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Bannerlord.Affinities.Tests.DutiesTests;

public class DutyRegistryTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void Read_RestoresTheDutiesAndCyclesWritten_CaseAndAll()
    {
        var registry = new DutyRegistry(_saveLine);
        registry.Save(new Duty("s", DutyKind.HoldCountyCourt, 3.5f, 13.5f, "warwick", 0, true,
            new CourtCase("beaumont", "clinton", "mill", "warwick", false, "clinton", "beauchamp")));
        registry.Save(new Duty("o", DutyKind.TakeOutlaw, 4f, 14f, null));
        registry.SaveCycle(new DutyCycle("s", 1.25f, 17.5f, 3, 1));
        registry.SaveCycle(new DutyCycle("o", null, 9f));

        var loaded = new DutyRegistry(_saveLine);
        loaded.Read(registry.Write());

        Assert.Equal(registry.Find("s"), loaded.Find("s"));
        Assert.Equal(registry.Find("o"), loaded.Find("o"));
        Assert.Equal(registry.FindCycle("s"), loaded.FindCycle("s"));
        Assert.Equal(registry.FindCycle("o"), loaded.FindCycle("o"));
    }

    [Fact]
    public void Read_OfASaveMadeBeforeDuties_HoldsNone()
    {
        var registry = new DutyRegistry(_saveLine);
        registry.Save(new Duty("s", DutyKind.TakeOutlaw, 1f, 11f, null));

        registry.Read(new List<string>());

        Assert.Empty(registry.All());
        Assert.Empty(registry.Cycles());
    }

    [Fact]
    public void Read_LeavesOutADutyOfAKindThisBuildDoesNotKnow()
    {
        var registry = new DutyRegistry(_saveLine);

        registry.Read(new List<string>
        {
            "D|s|HoldTheAssizes|1|11||0|0|||||||",
            "D|o|TakeOutlaw|1|11||0|0|||||||"
        });

        Assert.Equal("o", Assert.Single(registry.All()).OfficeId);
    }

    [Fact]
    public void JudgementRoll_RestoresWhatWasWritten_AndKeepsOnlyTheNewest()
    {
        var roll = new JudgementRoll(_saveLine);

        for (int index = 0; index < 25; index++)
        {
            roll.Record("o", index == 24);
        }

        roll.Record("p", true);
        var loaded = new JudgementRoll(_saveLine);
        loaded.Read(roll.Write());

        Assert.Equal(20, loaded.Recent("o").Count);
        Assert.True(loaded.Recent("o").Last());
        Assert.Equal(roll.Recent("o"), loaded.Recent("o"));
        Assert.True(Assert.Single(loaded.Recent("p")));
    }

    [Fact]
    public void JudgementRoll_LoadsAnOldSaveWithoutOffices_AsEmpty()
    {
        var loaded = new JudgementRoll(_saveLine);

        loaded.Read(new List<string> { _saveLine.Write(true), _saveLine.Write(false) });

        Assert.Empty(loaded.Recent("o"));
    }

    [Fact]
    public void Build_SavesEveryStateUnderAKeyOfItsOwn_TheDutiesIncluded()
    {
        IServiceProvider serviceProvider = new AffinitiesServiceContainer().Build();

        List<string> keys = serviceProvider.GetServices<ISavedState>().Select(state => state.Key).ToList();

        Assert.Equal(keys.Count, keys.Distinct().Count());
        Assert.Contains("AffinitiesDuties", keys);
        Assert.Contains("AffinitiesJudgements", keys);
    }
}
