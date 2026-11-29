#nullable disable
using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.HorseNeck
{
    /// <summary>
    /// Battles and scenes: attaches the neck script to every mount that has the neck bones,
    /// weakens the effect with speed and switches it off when the horse dies (ragdoll untouched).
    /// </summary>
    public class HorseNeckMissionLogic : MissionLogic
    {
        private readonly HorseNeckConfig _cfg;
        private readonly Dictionary<Agent, DadgHorseNeckScript> _horses = new Dictionary<Agent, DadgHorseNeckScript>();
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
                MBAgentVisuals visuals = agent.AgentVisuals;
                if (visuals == null) return;
                DadgHorseNeckScript script = HorseNeckAttacher.TryAttach(visuals.GetEntity(), visuals.GetSkeleton(), _cfg, out string err);
                if (err != null)
                {
                    _failures++;
                    _lastError = err;
                }
                if (script != null) _horses[agent] = script;
            }
            catch (Exception ex)
            {
                _failures++;
                _lastError = ex.Message;
            }
        }

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            if (affectedAgent != null && _horses.TryGetValue(affectedAgent, out DadgHorseNeckScript s))
            {
                s.Active = false;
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
            foreach (KeyValuePair<Agent, DadgHorseNeckScript> kv in _horses)
            {
                Agent a = kv.Key;
                if (!a.IsActive()) continue;
                float speed = a.MovementVelocity.Length;
                float t = Math.Max(0f, Math.Min(1f, (speed - _cfg.SpeedStart) / range));
                float target = 1f + (_cfg.GallopFactor - 1f) * t;
                DadgHorseNeckScript s = kv.Value;
                s.Factor += (target - s.Factor) * k;
            }
        }

        protected override void OnEndMission()
        {
            foreach (DadgHorseNeckScript s in _horses.Values) s.Active = false;
            _horses.Clear();
        }
    }
}
