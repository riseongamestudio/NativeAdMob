using UnityEngine;

namespace RiseOn.NativeAdMob.IOS {
    internal static class AdPlatformBootstrap {
        // Install on the device before scene code constructs an ad.
        [RuntimeInitializeOnLoadMethod(
            RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Install() {
            if (Application.platform is not RuntimePlatform.IPhonePlayer) return;

            AdPlatformRegistry.Install(new AdPlatform());
        }
    }
}