using Barotrauma;
using Barotrauma.LuaCs;
using Barotrauma.LuaCs.Events;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using System.Diagnostics;
using System.Reflection;
using tact_csharp2;

namespace BarotraumabHaptics
{
    public partial class BarotraumabHaptics : IAssemblyPlugin, IEventUpdate
    {
        public IConfigService ConfigService { get; set; }
        public IPluginManagementService PluginService { get; set; }

        private Harmony? harmony;
        private readonly Stopwatch _connectionTimer = Stopwatch.StartNew();

        private readonly string bHaptics_applicationKey = "6b17d09064e0f1a748ba1484";

        public void Initialize()
        {
            if(!PluginService.TryGetPackageForPlugin<BarotraumabHaptics>(out var package))
            {
                LuaCsLogger.LogError($"[bHaptics] Failed to find content package.");
                return;
            }

            if (!ConfigurationManager.Initialize(ConfigService, package))
                return;

            var key = Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(a => a.Key == "BhapticsApiKey")?.Value;
            if (string.IsNullOrEmpty(key))
            {
                LuaCsLogger.LogError("[bHaptics] Unable to load apiKey!");
                return;
            }

            BhapticsSDK2Wrapper.registryAndInit(key, bHaptics_applicationKey, "Barotrauma");

            LuaCsSetup.Instance.EventService.Subscribe<IEventUpdate>(this);

            harmony = new Harmony("com.ifnotpetya.barotraumabhaptics");
            harmony.PatchAll();

            ConnectionManager.StateChanged += OnConnectionStateChanged;

            LuaCsLogger.LogMessage("Barotrauma bHaptics Integration loaded successfully");
        }

        public void OnLoadCompleted()
        {
            // Currently not required
        }

        public void PreInitPatching()
        {
            // Currently not required
        }

        public void OnUpdate(double deltaTime)
        {
            HealthManager.Update(deltaTime);

            if (_connectionTimer.ElapsedMilliseconds < 1000)
                return;

            _connectionTimer.Restart();

            ConnectionManager.Refresh();
            DeviceManager.Refresh();
        }

        public void Dispose()
        {
            LuaCsSetup.Instance.EventService.Unsubscribe<IEventUpdate>(this);
            ConnectionManager.StateChanged -= OnConnectionStateChanged;
            _connectionTimer.Stop();
            harmony?.UnpatchSelf();
            ConnectionManager.Dispose();
            harmony = null;
        }

        private void OnConnectionStateChanged(ConnectionManager.ConnectionState prevState, ConnectionManager.ConnectionState newState)
        {
            if (newState == ConnectionManager.ConnectionState.Connected && ConfigurationManager.StartupEnabled.Value)
                HapticManager.PlayEffect("game_start");
        }
    }
}
