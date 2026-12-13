using System;
using System.Reflection;
using DellarteDellaGuerra.Domain.Common.Logging.Port;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.PrisonBreak.Noise
{
    /// <summary>
    /// Stops a prison break guard hearing yells and combat noise. Since 1.3 a guard's alarm rises from the yell of an
    /// alarmed guard (every 10 s, about 11 m) and from combat noise (up to about 17 m), so one fight pulled in every
    /// guard nearby. This unsubscribes the guard from <c>Mission.OnAddSoundAlarmFactorToAgents</c>, as vanilla does
    /// when the guard is removed. Thrown stones are handed back by <see cref="PrisonBreakThrownNoiseListener"/>.
    /// </summary>
    public sealed class PrisonBreakNoiseMuffler
    {
        private static readonly MethodInfo? SoundAlarmHandler =
            typeof(AlarmedBehaviorGroup).GetMethod("OnAddSoundAlarmFactor", BindingFlags.Instance | BindingFlags.NonPublic);

        private readonly ILogger _logger;

        public PrisonBreakNoiseMuffler(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<PrisonBreakNoiseMuffler>();
        }

        public void ReportIfUnavailable()
        {
            if (SoundAlarmHandler == null)
            {
                _logger.Error("AlarmedBehaviorGroup.OnAddSoundAlarmFactor not found: prison break guards still hear yells and combat noise");
            }
        }

        public void Muffle(Mission mission, AlarmedBehaviorGroup alarmedBehaviorGroup)
        {
            if (SoundAlarmHandler == null)
            {
                return;
            }

            mission.OnAddSoundAlarmFactorToAgents -= (Mission.OnAddSoundAlarmFactorToAgentsDelegate)Delegate.CreateDelegate(
                typeof(Mission.OnAddSoundAlarmFactorToAgentsDelegate), alarmedBehaviorGroup, SoundAlarmHandler);
        }
    }
}
