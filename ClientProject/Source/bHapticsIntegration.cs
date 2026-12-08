using Barotrauma;
using Barotrauma.LuaCs;
using HarmonyLib;
using tact_csharp2;

namespace bHapticsIntegration
{
    public partial class bHapticsIntegration : IAssemblyPlugin
    {
        private Harmony harmony;

        public void Initialize()
        {
            BhapticsSDK2Wrapper.registryAndInit("", "", "bHapticsIntegration");

            Task.Run(WaitForbHapticsPlayer);

            harmony = new Harmony("com.ifnotpetya.barotrauma.bhaptics");
            harmony.PatchAll();

            LuaCsLogger.LogMessage("bHaptics Mod erfolgreich geladen!");
        }

        public void OnLoadCompleted()
        {

        }

        public void PreInitPatching()
        {

        }

        public void Dispose()
        {
            harmony?.UnpatchSelf();
            BhapticsSDK2Wrapper.bHapticsShutdown();
        }

        private async Task WaitForbHapticsPlayer()
        {
            int attempts = 0;
            while (!BhapticsSDK2Wrapper.wsIsConnected() && attempts < 50)
            {
                await Task.Delay(100);
                attempts++;
            }

            if (BhapticsSDK2Wrapper.wsIsConnected())
                LuaCsLogger.LogMessage("bHaptics Player connected!");
            else
                LuaCsLogger.LogError("bHaptics Player has not been connected successfully! Make sure bHaptics Player is running in the background!");
        }
    }
}
