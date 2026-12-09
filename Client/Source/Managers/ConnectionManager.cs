using Barotrauma;
using tact_csharp2;

namespace BarotraumabHaptics.Source.Managers
{
    public static class ConnectionManager
    {
        public enum ConnectionState
        {
            Uninitialized = 0,
            PlayerNotInstalled,
            PlayerNotRunning,
            Disconnected,
            Connecting,
            Connected,
            Disposed
        }

        public static event Action<ConnectionState, ConnectionState>? StateChanged;

        public static ConnectionState State { get; private set; } = ConnectionState.Uninitialized;
        public static bool IsConnected => State == ConnectionState.Connected;

        private static float _checkTimer;
        

        public static void Refresh()
        {
            if (State == ConnectionState.Disposed)
                return;

            try
            {
                if (!BhapticsSDK2Wrapper.isPlayerInstalled())
                {
                    SetState(ConnectionState.PlayerNotInstalled);
                    return;
                }

                if (!BhapticsSDK2Wrapper.isPlayerRunning())
                {
                    SetState(ConnectionState.PlayerNotRunning);
                    return;
                }

                if (!BhapticsSDK2Wrapper.wsIsConnected())
                {
                    SetState(ConnectionState.Disconnected);
                    return;
                }

                SetState(ConnectionState.Connected);
            }
            catch (Exception e)
            {
                SetState(ConnectionState.Disconnected);
                LuaCsLogger.LogError($"[bHaptics] Connection check failed: {e.Message}");
            }
        }

        public static void SetState(ConnectionState state)
        {
            if (State == state)
                return;
            LuaCsLogger.LogMessage($"[bHaptics] Connection: {State} -> {state}");
            State = state;
            StateChanged?.Invoke(State, state);
        }

        public static void Dispose()
        {
            SetState(ConnectionState.Disposed);
            BhapticsSDK2Wrapper.bHapticsShutdown();
        }
    }
}
