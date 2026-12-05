using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;
using Xunit;

namespace Bannerlord.Affinities.Tests.ServiceTests;

public class TickEnlistmentRiseTests
{
    [Fact]
    public void Execute_ReleasesTheSoldierRatherThanStrikingHimOff_WhenHeBecameABaronWhileLongAway()
    {
        Rig rig = Attending();
        rig.World.Attending.Clear();
        rig.Favour.Set("hero", "lord-house", 60);
        rig.StandingLadder.Place("hero", Dignity.Baron, 40f);

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 60f);

        Assert.Equal(EnlistmentDay.LeadsOwnCompany, result);
        Assert.Null(rig.Enlistments.Find("hero"));
        Assert.Empty(rig.DeedLog.DeedsOf("hero"));
        Assert.Equal(60, rig.Favour.FavourWith("hero", "lord-house"));
    }

    [Fact]
    public void Execute_RecordsNoDesertionOnAnyLaterDay_OnceTheSoldierHasBecomeABaron()
    {
        Rig rig = Attending();
        rig.World.Attending.Clear();
        rig.Favour.Set("hero", "lord-house", 60);
        rig.TickEnlistment.Execute("hero", 3f);
        rig.StandingLadder.Place("hero", Dignity.Baron, 4f);

        for (float day = 4f; day <= 40f; day++)
        {
            rig.TickEnlistment.Execute("hero", day);
        }

        Assert.Empty(rig.DeedLog.DeedsOf("hero"));
        Assert.Equal(60, rig.Favour.FavourWith("hero", "lord-house"));
    }

    [Fact]
    public void Execute_PaysNoWage_OnTheDayASoldierWithHisLordIsReleasedAsABaron()
    {
        Rig rig = Attending();
        rig.StandingLadder.Place("hero", Dignity.Baron, 2f);

        rig.TickEnlistment.Execute("hero", 2f);

        Assert.Equal(0, rig.World.GoldOf("hero"));
        Assert.Equal(0, rig.ServiceRoll.DaysServed("hero", "lord-house"));
    }

    private static Rig Attending()
    {
        var rig = new Rig();
        rig.Enlistments.Save(new Enlistment("hero", "lord", "lord-house", 1f, 1f, 3));
        rig.World.Attending.Add(("hero", "lord"));

        return rig;
    }
}
