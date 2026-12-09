using Barotrauma;
using FarseerPhysics;
using HarmonyLib;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Sigil;
using tact_csharp2;
using static BarotraumabHaptics.Source.Effects.DamageEffect;
using static BarotraumabHaptics.Source.Utilities.Methods;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(Character), "DamageLimb")]
    internal static class CharacterDamageLimbPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Character __instance, Vector2 worldPosition, Limb hitLimb, AttackResult __result)
        {
            if (Character.Controlled == null)
                return;

            if (__instance != Character.Controlled)
                return;

            if (hitLimb == null || __result.Damage <= 0)
                return;

            if (!BhapticsSDK2Wrapper.wsIsConnected())
                return;

            float relativeX = worldPosition.X - hitLimb.WorldPosition.X;
            float relativeY = worldPosition.Y - hitLimb.WorldPosition.Y;
            float facingX = relativeX * __instance.AnimController.Dir;
            float angleX = facingX < 0f ? 180f : 0;

            bool angleAxis = false;

            DAMAGE_EVENT damageEvent = GetDamageEvent(hitLimb.type);
            if (damageEvent == DAMAGE_EVENT.TORSO || damageEvent == DAMAGE_EVENT.WRAIST)
                angleAxis = true;

            float offsetY = damageEvent == DAMAGE_EVENT.TORSO ? GetTorsoOffset(hitLimb, worldPosition) : 0f;

            BhapticsSDK2Wrapper.playParam(GetEventId(damageEvent), -1, GetEventIntensity(__result.Damage), 1f, angleAxis ? angleX : 0f, offsetY);

            LuaCsLogger.LogMessage(
                $"[bHaptics] " +
                $"Damage_Event: {damageEvent} | " +
                $"Limb: {hitLimb.type} | " +
                $"Damage: {__result.Damage:F2} | " +
                $"X: {relativeX:F2} | " +
                $"Y: {relativeY:F2} | " +
                $"Direction: {__instance.AnimController.Dir} | "
            );
        }
    }
}
