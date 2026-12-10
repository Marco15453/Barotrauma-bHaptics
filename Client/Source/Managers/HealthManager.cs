using Barotrauma;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarotraumabHaptics.Source.Managers
{
    internal static class HealthManager
    {
        private static double _heartbeatTimer;

        private const float HEALTH_THRESHOLD = 0.5f;
        private const float OXYGEN_THRESHOLD = 50f;

        private const float MIN_BPM = 70f;
        private const float MAX_BPM = 150f;

        public static void Update(double deltaTime)
        {
            Character character = Character.Controlled;

            if(character == null || character.IsDead || !ConnectionManager.IsConnected)
            {
                Reset();
                return;
            }

            float health = Math.Clamp(character.Vitality / character.MaxVitality, 0f, 1f);
            float oxygen = Math.Clamp(character.Oxygen, 0f, 100f);


            float healthStress = Math.Clamp(1f - health / HEALTH_THRESHOLD, 0f, 1f);
            float oxygenStress = Math.Clamp(1f - oxygen / OXYGEN_THRESHOLD, 0f, 1f);

            float stress = MathF.Max(healthStress, oxygenStress);
            
            if(stress <= 0f)
            {
                Reset();
                return;
            }

            float bpm = MIN_BPM + (MAX_BPM - MIN_BPM) * stress;
            float intensity = 0.6f + 0.4f * stress;
            double interval = 60 / bpm;
            _heartbeatTimer -= deltaTime;

            if (_heartbeatTimer > 0)
                return;

            _heartbeatTimer = interval;

#if DEBUG
            LuaCsLogger.LogMessage(
                $"[bHaptics] Heartbeat | " +
                $"Health: {health:P0} | " +
                $"Oxygen: {oxygen:F1}% | " +
                $"Stress: {stress:F2} | " +
                $"BPM: {bpm:F0} | " +
                $"Intensity: {intensity:P0} | " +
                $"Interval: {interval:F3}s"
            );
#endif

            HapticManager.PlayEffect("heartbeat", intensity);

        }

        public static void Reset()
        {
            _heartbeatTimer = 0;
        }
    }
}
