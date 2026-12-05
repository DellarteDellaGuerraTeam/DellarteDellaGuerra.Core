using Xunit;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Service;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.ServiceTests;

public class TickEnlistmentUseCaseTests
{
    [Fact]
    public void Execute_ReturnsNotEnlisted_WhenTheHeroServesNobody()
    {
        var rig = new Rig();
        rig.World.Attending.Add(("hero", "lord"));

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 10f);

        Assert.Equal(EnlistmentDay.NotEnlisted, result);
        Assert.Equal(0, rig.World.GoldOf("hero"));
        Assert.Equal(0, rig.ServiceRoll.DaysServed("hero", "lord-house"));
    }

    [Fact]
    public void Execute_ReturnsServed_WhenTheSoldierIsWithTheLord()
    {
        Rig rig = Attending(daysServed: 0, lastAttendedDay: 1f);

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 2f);

        Assert.Equal(EnlistmentDay.Served, result);
    }

    [Fact]
    public void Execute_CountsTheDayAndRecordsTheAttendance_WhenTheSoldierIsServed()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 1f);

        rig.TickEnlistment.Execute("hero", 9f);

        Enlistment enlistment = rig.Enlistments.Find("hero")!;
        Assert.Equal(4, enlistment.DaysServed);
        Assert.Equal(9f, enlistment.LastAttendedDay);
        Assert.Equal(1f, enlistment.SinceDay);
    }

    [Fact]
    public void Execute_AddsADayToTheServiceRollOfTheLordsHouse_WhenTheSoldierIsServed()
    {
        Rig rig = Attending(daysServed: 0, lastAttendedDay: 1f);
        rig.ServiceRoll.Set("hero", "lord-house", 40);

        rig.TickEnlistment.Execute("hero", 2f);

        Assert.Equal(41, rig.ServiceRoll.DaysServed("hero", "lord-house"));
    }

    [Theory]
    [InlineData(Dignity.Commoner, 15)]
    [InlineData(Dignity.Gentleman, 30)]
    [InlineData(Dignity.Esquire, 50)]
    [InlineData(Dignity.Knight, 90)]
    public void Execute_PaysTheDailyWageOfTheRank_WhenTheSoldierIsServed(Dignity rank, int wage)
    {
        Rig rig = Attending(daysServed: 0, lastAttendedDay: 1f);
        rig.StandingLadder.Place("hero", rank, 1f);
        rig.World.Gold["hero"] = 100;

        rig.TickEnlistment.Execute("hero", 2f);

        Assert.Equal(100 + wage, rig.World.GoldOf("hero"));
    }

    [Fact]
    public void Execute_PaysNoWageAndCountsNoDay_WhenTheSoldierIsAbsent()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 1f);
        rig.World.Attending.Clear();

        rig.TickEnlistment.Execute("hero", 3f);

        Assert.Equal(0, rig.World.GoldOf("hero"));
        Assert.Equal(0, rig.ServiceRoll.DaysServed("hero", "lord-house"));
        Assert.Equal(new Enlistment("hero", "lord", "lord-house", 1f, 1f, 3), rig.Enlistments.Find("hero"));
    }

    [Fact]
    public void Execute_RewardsNothing_WhenTheSixthDayIsServed()
    {
        Rig rig = Attending(daysServed: 5, lastAttendedDay: 1f);

        rig.TickEnlistment.Execute("hero", 7f);

        Assert.Empty(rig.DeedLog.Deeds);
        Assert.Equal(0, rig.Favour.FavourWith("hero", "lord-house"));
    }

    [Fact]
    public void Execute_RewardsAWeekOfService_WhenTheSeventhDayIsServed()
    {
        Rig rig = Attending(daysServed: 6, lastAttendedDay: 1f);

        rig.TickEnlistment.Execute("hero", 8f);

        Assert.Equal(new Deed("hero", "lord-house", DeedKind.WeekOfService, 8f), Assert.Single(rig.DeedLog.Deeds));
        Assert.Equal(4, rig.Favour.FavourWith("hero", "lord-house"));
    }

    [Fact]
    public void Execute_RewardsNothing_WhenTheEighthDayIsServed()
    {
        Rig rig = Attending(daysServed: 7, lastAttendedDay: 1f);

        rig.TickEnlistment.Execute("hero", 9f);

        Assert.Empty(rig.DeedLog.Deeds);
    }

    [Fact]
    public void Execute_RewardsAWeekOfService_WhenTheFourteenthDayIsServed()
    {
        Rig rig = Attending(daysServed: 13, lastAttendedDay: 1f);
        rig.Favour.Set("hero", "lord-house", 10);

        rig.TickEnlistment.Execute("hero", 15f);

        Assert.Equal(DeedKind.WeekOfService, Assert.Single(rig.DeedLog.Deeds).Kind);
        Assert.Equal(14, rig.Favour.FavourWith("hero", "lord-house"));
    }

    [Fact]
    public void Execute_ReturnsAbsentAndKeepsTheEnlistment_WhenTheSoldierHasBeenAwayExactlyFiveDays()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 10f);
        rig.World.Attending.Clear();

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 15f);

        Assert.Equal(EnlistmentDay.Absent, result);
        Assert.NotNull(rig.Enlistments.Find("hero"));
        Assert.Empty(rig.DeedLog.Deeds);
    }

    [Fact]
    public void Execute_ReturnsDesertedAndStrikesTheSoldierOff_WhenTheSoldierHasBeenAwaySixDays()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 10f);
        rig.World.Attending.Clear();

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 16f);

        Assert.Equal(EnlistmentDay.Deserted, result);
        Assert.Null(rig.Enlistments.Find("hero"));
    }

    [Fact]
    public void Execute_RecordsADesertionDeedAndLosesTwentyFiveFavour_WhenTheSoldierDeserts()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 10f);
        rig.World.Attending.Clear();
        rig.Favour.Set("hero", "lord-house", 60);

        rig.TickEnlistment.Execute("hero", 16f);

        Assert.Equal(new Deed("hero", "lord-house", DeedKind.Desertion, 16f), Assert.Single(rig.DeedLog.Deeds));
        Assert.Equal(35, rig.Favour.FavourWith("hero", "lord-house"));
    }

    [Fact]
    public void Execute_ClampsFavourAtZero_WhenTheSoldierDesertsWithLittleFavour()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 10f);
        rig.World.Attending.Clear();
        rig.Favour.Set("hero", "lord-house", 10);

        rig.TickEnlistment.Execute("hero", 16f);

        Assert.Equal(0, rig.Favour.FavourWith("hero", "lord-house"));
    }

    [Fact]
    public void Execute_ReturnsNotEnlisted_WhenTheDeserterIsTickedAgain()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 10f);
        rig.World.Attending.Clear();
        rig.TickEnlistment.Execute("hero", 16f);

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 17f);

        Assert.Equal(EnlistmentDay.NotEnlisted, result);
        Assert.Single(rig.DeedLog.Deeds);
    }

    [Fact]
    public void Execute_StartsTheAbsenceCountAgain_WhenTheSoldierReturnsToTheLord()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 10f);
        rig.World.Attending.Clear();
        rig.TickEnlistment.Execute("hero", 15f);
        rig.World.Attending.Add(("hero", "lord"));
        rig.TickEnlistment.Execute("hero", 16f);
        rig.World.Attending.Clear();

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 21f);

        Assert.Equal(EnlistmentDay.Absent, result);
    }

    [Fact]
    public void Execute_ReturnsAbsent_WhenTheSoldierWasJustEnlistedAndIsNotYetWithTheLord()
    {
        var rig = new Rig();
        rig.Enlistments.Save(new Enlistment("hero", "lord", "lord-house", 10f, 10f, 0));

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 10f);

        Assert.Equal(EnlistmentDay.Absent, result);
    }

    [Fact]
    public void Execute_ReturnsIdle_WhenTheLordKeepsNoCompany()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 1f);
        rig.World.LordsWithoutCompany.Add("lord");

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 2f);

        Assert.Equal(EnlistmentDay.Idle, result);
    }

    [Fact]
    public void Execute_MovesTheLastAttendedDayToToday_WhenTheDayIsIdle()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 1f);
        rig.World.LordsWithoutCompany.Add("lord");

        rig.TickEnlistment.Execute("hero", 9f);

        Assert.Equal(new Enlistment("hero", "lord", "lord-house", 1f, 9f, 3), rig.Enlistments.Find("hero"));
    }

    [Fact]
    public void Execute_PaysNoWageAndPutsNoDayOnTheRoll_WhenTheDayIsIdle()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 1f);
        rig.World.LordsWithoutCompany.Add("lord");
        rig.ServiceRoll.Set("hero", "lord-house", 40);
        rig.World.Gold["hero"] = 100;

        rig.TickEnlistment.Execute("hero", 2f);

        Assert.Equal(100, rig.World.GoldOf("hero"));
        Assert.Equal(40, rig.ServiceRoll.DaysServed("hero", "lord-house"));
    }

    [Fact]
    public void Execute_RecordsNoDeed_WhenTheSeventhDayFallsIdle()
    {
        Rig rig = Attending(daysServed: 6, lastAttendedDay: 1f);
        rig.World.LordsWithoutCompany.Add("lord");

        rig.TickEnlistment.Execute("hero", 8f);

        Assert.Empty(rig.DeedLog.Deeds);
        Assert.Equal(6, rig.Enlistments.Find("hero")!.DaysServed);
    }

    [Fact]
    public void Execute_NeverStrikesTheSoldierOff_WhenTheLordKeepsNoCompanyForMonths()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 1f);
        rig.World.Attending.Clear();
        rig.World.LordsWithoutCompany.Add("lord");

        EnlistmentDay last = EnlistmentDay.NotEnlisted;

        for (float day = 2f; day <= 120f; day += 1f)
        {
            last = rig.TickEnlistment.Execute("hero", day);
        }

        Assert.Equal(EnlistmentDay.Idle, last);
        Assert.NotNull(rig.Enlistments.Find("hero"));
        Assert.Empty(rig.DeedLog.Deeds);
    }

    [Fact]
    public void Execute_StartsTheAbsenceCountFromTheLastIdleDay_WhenTheLordKeepsCompanyAgain()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 1f);
        rig.World.Attending.Clear();
        rig.World.LordsWithoutCompany.Add("lord");
        rig.TickEnlistment.Execute("hero", 50f);
        rig.World.LordsWithoutCompany.Clear();

        EnlistmentDay fiveDaysOn = rig.TickEnlistment.Execute("hero", 55f);
        EnlistmentDay sixDaysOn = rig.TickEnlistment.Execute("hero", 56f);

        Assert.Equal(EnlistmentDay.Absent, fiveDaysOn);
        Assert.Equal(EnlistmentDay.Deserted, sixDaysOn);
    }

    [Fact]
    public void Execute_ServesTheDay_WhenTheLordKeepsCompanyAgainAndTheSoldierIsWithHim()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 1f);
        rig.World.LordsWithoutCompany.Add("lord");
        rig.TickEnlistment.Execute("hero", 2f);
        rig.World.LordsWithoutCompany.Clear();

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 3f);

        Assert.Equal(EnlistmentDay.Served, result);
        Assert.Equal(4, rig.Enlistments.Find("hero")!.DaysServed);
    }

    [Fact]
    public void Execute_ReturnsIdle_WhenTheSoldierIsHeldAPrisoner()
    {
        Rig rig = HeldSince(lastAttendedDay: 1f);

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 20f);

        Assert.Equal(EnlistmentDay.Idle, result);
        Assert.NotNull(rig.Enlistments.Find("hero"));
    }

    [Fact]
    public void Execute_PaysNoWageAndCountsNoDay_WhileTheSoldierIsHeld()
    {
        Rig rig = HeldSince(lastAttendedDay: 1f);

        rig.TickEnlistment.Execute("hero", 2f);

        Assert.Equal(0, rig.World.GoldOf("hero"));
        Assert.Equal(0, rig.Enlistments.Find("hero")!.DaysServed);
        Assert.Equal(0, rig.ServiceRoll.DaysServed("hero", "lord-house"));
    }

    [Fact]
    public void Execute_RecordsNoDesertion_HoweverLongTheSoldierIsHeld()
    {
        Rig rig = HeldSince(lastAttendedDay: 1f);

        rig.TickEnlistment.Execute("hero", 60f);

        Assert.Empty(rig.DeedLog.DeedsOf("hero"));
    }

    [Fact]
    public void Execute_StartsTheAbsenceCountFromTheLastDayHeld_WhenTheSoldierIsFreeAgain()
    {
        Rig rig = HeldSince(lastAttendedDay: 1f);
        rig.TickEnlistment.Execute("hero", 30f);
        rig.World.HeldHeroes.Remove("hero");

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 35f);

        Assert.Equal(EnlistmentDay.Absent, result);
    }

    [Theory]
    [InlineData(EnlistmentDay.LordDied)]
    [InlineData(EnlistmentDay.AtWarWithLord)]
    [InlineData(EnlistmentDay.LordOfAnotherRealm)]
    [InlineData(EnlistmentDay.LeadsOwnCompany)]
    public void Execute_EndsTheEnlistmentWithoutBlame_WhenTheCompanyCanHoldTheSoldierNoLonger(EnlistmentDay reason)
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 1f);
        Part(rig, reason);

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 2f);

        Assert.Equal(reason, result);
        Assert.Null(rig.Enlistments.Find("hero"));
        Assert.Empty(rig.DeedLog.DeedsOf("hero"));
    }

    [Fact]
    public void Execute_PaysNoWageForTheDay_WhenTheSoldierIsReleased()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 1f);
        Part(rig, EnlistmentDay.LordDied);

        rig.TickEnlistment.Execute("hero", 2f);

        Assert.Equal(0, rig.World.GoldOf("hero"));
    }

    [Fact]
    public void Execute_ReleasesTheSoldierRatherThanStrikingHimOff_WhenTheLordIsDeadAndTheSoldierLongAway()
    {
        Rig rig = Attending(daysServed: 3, lastAttendedDay: 1f);
        rig.World.Attending.Clear();
        Part(rig, EnlistmentDay.LordDied);

        EnlistmentDay result = rig.TickEnlistment.Execute("hero", 60f);

        Assert.Equal(EnlistmentDay.LordDied, result);
    }

    private static Rig HeldSince(float lastAttendedDay)
    {
        var rig = new Rig();
        rig.Enlistments.Save(new Enlistment("hero", "lord", "lord-house", 1f, lastAttendedDay, 0));
        rig.World.HeldHeroes.Add("hero");

        return rig;
    }

    private static void Part(Rig rig, EnlistmentDay reason)
    {
        rig.World.AddHouse("hero-house", "hero");

        if (reason == EnlistmentDay.LordDied)
        {
            rig.World.DeadHeroes.Add("lord");
        }
        else if (reason == EnlistmentDay.AtWarWithLord)
        {
            rig.World.SetAtWar("hero-house", "lord-house");
        }
        else if (reason == EnlistmentDay.LeadsOwnCompany)
        {
            rig.StandingLadder.Place("hero", Dignity.Baron, 1f);
        }
        else
        {
            rig.World.RealmByClan["hero-house"] = "york";
            rig.World.RealmByClan["lord-house"] = "lancaster";
        }
    }

    private static Rig Attending(int daysServed, float lastAttendedDay)
    {
        var rig = new Rig();
        rig.Enlistments.Save(new Enlistment("hero", "lord", "lord-house", 1f, lastAttendedDay, daysServed));
        rig.World.Attending.Add(("hero", "lord"));

        return rig;
    }
}
