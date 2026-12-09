using tact_csharp2;

namespace BarotraumabHaptics.Source.Managers
{
    public static class DeviceManager
    {
        public static bool IsSuitConnected { get; private set; }
        public static bool IsLeftSleeveConnected { get; private set; }
        public static bool IsRightSleeveConnected { get; private set; }

        public static bool HasConnectedDevices => IsSuitConnected || IsLeftSleeveConnected || IsRightSleeveConnected;

        public static void Refresh()
        {
            if(!ConnectionManager.IsConnected)
            {
                IsSuitConnected = false;
                IsLeftSleeveConnected = false;
                IsRightSleeveConnected = false;
                return;
            }

            IsSuitConnected = BhapticsSDK2Wrapper.isbHapticsConnected(0);
            IsLeftSleeveConnected = BhapticsSDK2Wrapper.isbHapticsConnected(1);
            IsRightSleeveConnected = BhapticsSDK2Wrapper.isbHapticsConnected(2);
        }
    }
}
