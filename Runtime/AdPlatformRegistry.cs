using UnityEngine;

namespace RiseOn.NativeAdMob {
    internal static class AdPlatformRegistry {
        internal static IAdPlatform Installed { get; private set; }

        internal static bool IsUnsupported => !Application.isEditor
            && Application.platform is not RuntimePlatform.Android and not RuntimePlatform.IPhonePlayer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Initialize() {
            if (!IsUnsupported) return;

            Installed = null;
            Debug.LogError($"NativeAdMob is unsupported on {Application.platform}; ads and covers are disabled.");
        }

        // Called by the platform assembly's RuntimeInitializeOnLoadMethod
        // bootstrap, before any scene code can construct an ad.
        internal static void Install(IAdPlatform platform) {
            Installed = platform;
        }
    }
}