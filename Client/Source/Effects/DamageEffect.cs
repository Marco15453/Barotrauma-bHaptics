using Barotrauma;
using OneOf.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarotraumabHaptics.Source.Effects
{
    public static class DamageEffect
    {
        public enum DAMAGE_EVENT
        {
            UNKNOWN = 0,

            TORSO,
            WRAIST,

            RIGHT_HAND, RIGHT_FOREARM, RIGHT_ARM,
            LEFT_HAND, LEFT_FOREARM, LEFT_ARM,
        }

        public static string GetEventId(DAMAGE_EVENT damageEvent)
        {
            return damageEvent.ToString().ToLowerInvariant();
        }

        public static float GetEventIntensity(float damage)
        {
            if (damage <= 0f)
                return 0f;

            float normalized = Math.Clamp(damage / 50, 0f, 1f);
            return Math.Clamp(MathF.Sqrt(normalized), 0.15f, 1f);
        }

        public static DAMAGE_EVENT GetDamageEvent(LimbType limb)
        {
            switch(limb)
            {
                case LimbType.LeftHand:
                    return DAMAGE_EVENT.LEFT_HAND;
                case LimbType.LeftForearm:
                    return DAMAGE_EVENT.LEFT_FOREARM;
                case LimbType.LeftArm:
                    return DAMAGE_EVENT.LEFT_ARM;
                case LimbType.RightHand:
                    return DAMAGE_EVENT.RIGHT_HAND;
                case LimbType.RightForearm:
                    return DAMAGE_EVENT.RIGHT_FOREARM;
                case LimbType.RightArm:
                    return DAMAGE_EVENT.RIGHT_ARM;
                case LimbType.Waist:
                    return DAMAGE_EVENT.WRAIST;
                case LimbType.Torso:
                    return DAMAGE_EVENT.TORSO;

                default:
                    return DAMAGE_EVENT.UNKNOWN;
            }
        }
    }
}
