namespace RiseOn.NativeAdMob {
    // Callbacks may arrive on any thread; the wrapper preserves the native thread and gates disposal.
    internal interface IInFeedAdCallbacks {
        void OnLoadingCompleted(
            int errorCode
          , string errorMessage
          , int cachedCount
          , int cacheSize);
        void OnAdPaid(
            string source
          , string adUnitId
          , double value
          , string currencyCode);
        void OnSlotDisplayed(int slotIndex, int generation);
        void OnSlotShowNotReady(int slotIndex);
        void OnSlotDisplayFailed(
            int slotIndex, int errorCode, string errorMessage);
    }
}