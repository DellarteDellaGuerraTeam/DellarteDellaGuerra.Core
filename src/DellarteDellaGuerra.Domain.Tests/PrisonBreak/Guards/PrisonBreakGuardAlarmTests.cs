using DellarteDellaGuerra.Domain.PrisonBreak.Guards;

namespace DellarteDellaGuerra.Domain.Tests.PrisonBreak.Guards;

public class PrisonBreakGuardAlarmTests
{
    private readonly PrisonBreakGuardAlarm _prisonBreakGuardAlarm = new();

    [Fact]
    public void Increase_ScalesWithTimeAndDifficulty()
    {
        Assert.Equal(0.5f * 0.1f * 2f, _prisonBreakGuardAlarm.Increase(0.3f, 0.2f, 0.1f, 2f), 5);
    }

    [Fact]
    public void Increase_IsCappedAtThreeASecond()
    {
        Assert.Equal(3f * 0.1f, _prisonBreakGuardAlarm.Increase(10f, 5f, 0.1f, 1f), 5);
    }

    [Fact]
    public void SeeingAnEnemyAtFullAlarm_Alarms()
    {
        Assert.Equal(GuardAlarmStep.Alarmed, _prisonBreakGuardAlarm.Next(Glance(seesEnemy: true, alarmFactor: 2f)));
    }

    [Fact]
    public void SeeingAnEnemyAtHalfAlarm_DoesNotAlarm()
    {
        Assert.Equal(GuardAlarmStep.Unchanged, _prisonBreakGuardAlarm.Next(Glance(seesEnemy: true, alarmFactor: 1.5f)));
    }

    [Fact]
    public void TouchingASeenEnemy_AlarmsFromHalfAlarm()
    {
        Assert.Equal(GuardAlarmStep.Alarmed,
            _prisonBreakGuardAlarm.Next(Glance(seesEnemy: true, touchesEnemy: true, alarmFactor: 1f)));
    }

    [Fact]
    public void OnlyHearingAnEnemy_NeverAlarms()
    {
        Assert.Equal(GuardAlarmStep.Unchanged, _prisonBreakGuardAlarm.Next(Glance(alarmFactor: 2f)));
    }

    [Fact]
    public void CautiousGuardSeeingACorpseAtFullAlarm_Searches()
    {
        Assert.Equal(GuardAlarmStep.Searching,
            _prisonBreakGuardAlarm.Next(Glance(seesCorpse: true, isCautious: true, alarmFactor: 2f)));
    }

    [Fact]
    public void CalmGuardSeeingACorpse_DoesNotSearchYet()
    {
        Assert.Equal(GuardAlarmStep.Unchanged, _prisonBreakGuardAlarm.Next(Glance(seesCorpse: true, alarmFactor: 2f)));
    }

    [Fact]
    public void SeeingAnEnemyOutranksACorpse()
    {
        Assert.Equal(GuardAlarmStep.Alarmed,
            _prisonBreakGuardAlarm.Next(Glance(seesEnemy: true, seesCorpse: true, isCautious: true, alarmFactor: 2f)));
    }

    private static GuardGlance Glance(bool seesEnemy = false, bool touchesEnemy = false, bool seesCorpse = false,
        bool isCautious = false, float alarmFactor = 0f) =>
        new(seesEnemy, touchesEnemy, seesCorpse, isCautious, alarmFactor);
}
