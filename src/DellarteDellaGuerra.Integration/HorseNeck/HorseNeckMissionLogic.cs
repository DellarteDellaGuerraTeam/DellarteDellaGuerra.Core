#nullable disable
using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.HorseNeck
{
    /// <summary>
    /// Battles and scenes: gives every mount that has the neck bones a visual double with an arched neck
    /// (<see cref="HorseNeckMirror"/>), weakens the effect with speed and gives the meshes back when the horse dies
    /// (ragdoll untouched). The horse's own skeleton is left alone, so hits work as in the base game.
    /// </summary>
    public class HorseNeckMissionLogic : MissionLogic
    {
        private readonly HorseNeckConfig _cfg;
        private readonly Dictionary<Agent, HorseNeckMirror> _horses = new Dictionary<Agent, HorseNeckMirror>();
        private int _failures;
        private string _lastError;
        private bool _reported;

        public HorseNeckMissionLogic(HorseNeckConfig cfg)
        {
            _cfg = cfg;
        }

        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            if (!_cfg.Enabled || agent == null || !agent.IsMount) return;
            try
            {
                HorseNeckMirror mirror = HorseNeckMirror.TryCreate(agent, _cfg, out string err);
                if (err != null)
                {
                    _failures++;
                    _lastError = err;
                }
                if (mirror != null) _horses[agent] = mirror;
            }
            catch (Exception ex)
            {
                _failures++;
                _lastError = ex.Message;
            }
        }

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            if (affectedAgent != null && _horses.TryGetValue(affectedAgent, out HorseNeckMirror m))
            {
                m.Restore();
                _horses.Remove(affectedAgent);
            }
        }

        public override void OnMissionTick(float dt)
        {
            if (_cfg.Debug && !_reported && Mission != null && Mission.CurrentTime > 3f)
            {
                _reported = true;
                string msg = "[DADG horse neck] " + _horses.Count + " horse(s) adjusted";
                if (_failures > 0) msg += ", " + _failures + " failure(s): " + _lastError;
                InformationManager.DisplayMessage(new InformationMessage(msg));
            }
            if (_horses.Count == 0) return;

            float range = Math.Max(0.1f, _cfg.SpeedFull - _cfg.SpeedStart);
            float k = Math.Min(1f, dt * _cfg.Smoothing);
            foreach (KeyValuePair<Agent, HorseNeckMirror> kv in _horses)
            {
                Agent a = kv.Key;
                if (!a.IsActive()) continue;
                try
                {
                    float speed = a.MovementVelocity.Length;
                    float t = Math.Max(0f, Math.Min(1f, (speed - _cfg.SpeedStart) / range));
                    float target = 1f + (_cfg.GallopFactor - 1f) * t;
                    DadgHorseNeckMirrorScript s = kv.Value.Script;
                    s.Factor += (target - s.Factor) * k;
                    kv.Value.CopyPose(dt);
                }
                catch (Exception ex)
                {
                    _failures++;
                    _lastError = ex.Message;
                }
            }
        }

        protected override void OnEndMission()
        {
            foreach (HorseNeckMirror m in _horses.Values) m.Script.Active = false;
            _horses.Clear();
        }
    }
}
