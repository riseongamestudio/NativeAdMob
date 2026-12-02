using UnityEngine;

namespace RiseOn.NativeAdMob.Android {
    // The interface and method names must match the Java side exactly:
    // AndroidJavaProxy dispatches by name. Callbacks arrive on JNI threads;
    // the core wrapper preserves their thread and gates disposal.
    internal sealed class InFeedAdListenerProxy : AndroidJavaProxy {
        private const string JavaListenerClassName = "com.riseon.nativeadmob.InFeedAdListener";

        private readonly IInFeedAdCallbacks callbacks;

        internal InFeedAdListenerProxy(IInFeedAdCallbacks callbacks)
            : base(JavaListenerClassName) {
            this.callbacks = callbacks;
        }

        // Nothing downstream listens for a load beginning, and neither
        // AdMob nor MAX reports one. The native contract still calls it.
        public void OnLoadingStarted() {}

        public void OnLoadingCompleted(
            int errorCode
          , string errorMessage
          , int cachedCount
          , int cacheSize)
            => callbacks.OnLoadingCompleted(
                errorCode
              , errorMessage
              , cachedCount
              , cacheSize);

        public void OnAdPaid(
            string adSource
          , string adUnitId
          , double value
          , string currencyCode
          , int precision)
            // Precision is reported by the SDK but nothing downstream asks
            // for it, so it stops here rather than riding along unused.
            => callbacks.OnAdPaid(adSource, adUnitId, value, currencyCode);

        public void OnSlotDisplayed(int slotIndex, int generation)
            => callbacks.OnSlotDisplayed(slotIndex, generation);

        public void OnSlotShowNotReady(int slotIndex)
            => callbacks.OnSlotShowNotReady(slotIndex);

        // Named for the Java interface method, not the C# callback it
        // forwards to: AndroidJavaProxy dispatches by name, and the old
        // OnSlotDisplayFailed name silently swallowed every slot failure
        // Java tried to report.
        public void OnSlotPresentationFailed(
            int slotIndex
          , int errorCode
          , string errorMessage)
            => callbacks.OnSlotDisplayFailed(
                slotIndex
              , errorCode
              , errorMessage);
    }
}