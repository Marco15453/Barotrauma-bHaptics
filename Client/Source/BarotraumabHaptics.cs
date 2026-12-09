using Barotrauma;
using Barotrauma.LuaCs;
using HarmonyLib;
using tact_csharp2;

namespace BarotraumabHaptics
{
    public partial class BarotraumabHaptics : IAssemblyPlugin
    {
        private Harmony harmony;
        private CoroutineHandle coroutineHandle;

        private String bHaptics_apiKey = "6x9EqIMqD7SexibiynMN";
        private String bHaptics_applicationKey = "6b17d09064e0f1a748ba1484";

        public void Initialize()
        {
            BhapticsSDK2Wrapper.registryAndInit(bHaptics_apiKey, bHaptics_applicationKey, "Barotrauma");
            

            Task.Run(WaitForbHapticsPlayer);

            harmony = new Harmony("com.ifnotpetya.barotraumabhaptics");
            harmony.PatchAll();

            LuaCsLogger.LogMessage("bHaptics Mod erfolgreich geladen!");
        }

        private void OnbHapticsLoadedCompleted()
        {
            LuaCsLogger.LogMessage("bHaptics Player connected!");
            BhapticsSDK2Wrapper.play("game_start");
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
                OnbHapticsLoadedCompleted();
            else
                LuaCsLogger.LogError("bHaptics Player has not been connected successfully! Make sure bHaptics Player is running in the background!");
        }
    }
}
