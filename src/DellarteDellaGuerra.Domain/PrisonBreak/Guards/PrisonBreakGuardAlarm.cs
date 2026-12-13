using System;

namespace DellarteDellaGuerra.Domain.PrisonBreak.Guards
{
    public enum GuardAlarmStep
    {
        Unchanged,
        Alarmed,
        Searching
    }

    /// <summary>What a calm or wary guard noticed in one look around.</summary>
    public readonly struct GuardGlance
    {
        public GuardGlance(bool seesEnemy, bool touchesEnemy, bool seesCorpse, bool isCautious, float alarmFactor)
        {
            SeesEnemy = seesEnemy;
            TouchesEnemy = touchesEnemy;
            SeesCorpse = seesCorpse;
            IsCautious = isCautious;
            AlarmFactor = alarmFactor;
        }

        public bool SeesEnemy { get; }

        /// <summary>Sees an enemy close enough to bump into.</summary>
        public bool TouchesEnemy { get; }

        public bool SeesCorpse { get; }

        public bool IsCautious { get; }

        public float AlarmFactor { get; }
    }

    /// <summary>
    /// How a prison break guard's alarm rises, as vanilla 1.5.7 raises it (<c>AlarmedBehaviorGroup.UpdateAgentAlarmState</c>):
    /// what it sees and hears adds at most 3 a second, scaled by the stealth difficulty. A guard that keeps seeing an
    /// enemy becomes alarmed at 2, or at 1 when the enemy is close enough to touch; one that only hears an enemy is
    /// not. A cautious guard that keeps seeing a corpse starts searching at 2.
    /// </summary>
    public sealed class PrisonBreakGuardAlarm
    {
        private const float MaxAlarmPerSecond = 3f;
        private const float CautiousLevel = 1f;

        /// <summary>The alarm of a guard that is alarmed.</summary>
        public float AlarmedLevel => 2f;

        public float Increase(float seen, float heard, float dt, float difficulty) =>
            Math.Min(MaxAlarmPerSecond, seen + heard) * dt * difficulty;

        public GuardAlarmStep Next(GuardGlance glance)
        {
            if (glance.SeesEnemy &&
                (glance.AlarmFactor >= AlarmedLevel || glance.TouchesEnemy && glance.AlarmFactor >= CautiousLevel))
            {
                return GuardAlarmStep.Alarmed;
            }

            if (glance.SeesCorpse && glance.AlarmFactor >= AlarmedLevel && glance.IsCautious)
            {
                return GuardAlarmStep.Searching;
            }

            return GuardAlarmStep.Unchanged;
        }
    }
}
