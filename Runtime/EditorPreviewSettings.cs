using System.Runtime.CompilerServices;
using UnityEngine;

[assembly: InternalsVisibleTo("RiseOn.NativeAdMob.Validation")]
[assembly: InternalsVisibleTo("RiseOn.NativeAdMob.Editor")]

namespace RiseOn.NativeAdMob.Editor {
    // Editor-only configuration; no asset is needed to use the documented defaults.
    internal sealed class EditorPreviewSettings : ScriptableObject {
        internal const string ResourceName = "NativeAdMobPreviewSettings";
        internal const int MinimumOrder = 30000;
        internal const int MaximumOrder = 32762;

        [SerializeField] internal int sortingOrder = MinimumOrder;

        internal static int Order {
            get {
                var settings = Resources.Load<EditorPreviewSettings>(ResourceName);
                return settings == null ? MinimumOrder : Mathf.Clamp(settings.sortingOrder, MinimumOrder, MaximumOrder);
            }
        }
    }
}