namespace RiseOn.NativeAdMob.Editor {
    internal static class EditorSortingOrder {
        internal static int InFeedAd => EditorPreviewSettings.Order;
        internal static int HalfScreenCover => InFeedAd + 1;
        internal static int HalfScreenAd => InFeedAd + 2;
        internal static int FullScreenCover => InFeedAd + 3;
        internal static int FullScreenAd => InFeedAd + 4;
    }
}