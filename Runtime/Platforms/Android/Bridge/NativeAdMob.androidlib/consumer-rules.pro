# Unity calls these entry points by name through JNI.
-keep class com.riseon.nativeadmob.InFeedAd {
    public <init>(android.app.Activity, java.lang.String, int, int, int);
    public void SetListener(com.riseon.nativeadmob.InFeedAdListener);
    public void Configure(android.app.Activity, int, int, int, int, int, int, int);
    public void Show(android.app.Activity, int, int);
    public void Hide(int);
    public void SetPosition(int, int, int);
    public void Release();
}

-keep class com.riseon.nativeadmob.OverlayAd {
    public <init>(java.lang.String);
    public void SetListener(com.riseon.nativeadmob.NativeAdLoadListener);
    public void Configure(boolean, float, int, int, int, int, int, boolean);
    public void SetClose(int, int, int, boolean);
    public void Load(android.app.Activity);
    public void Show(android.app.Activity, com.riseon.nativeadmob.NativeAdCompletedListener);
    public void Hide();
    public void Release();
}

-keep class com.riseon.nativeadmob.FullScreenCover {
    public static void Show(android.app.Activity, int);
    public static void Hide();
}

-keep class com.riseon.nativeadmob.HalfScreenCover {
    public static void Show(android.app.Activity, int, float);
    public static void Hide();
}

# AndroidJavaProxy implements these interfaces and dispatches callbacks by name.
-keep interface com.riseon.nativeadmob.InFeedAdListener {
    public void OnLoadingStarted();
    public void OnLoadingCompleted(int, java.lang.String, int, int);
    public void OnAdPaid(java.lang.String, java.lang.String, double, java.lang.String, int);
    public void OnSlotDisplayed(int, int);
    public void OnSlotShowNotReady(int);
    public void OnSlotPresentationFailed(int, int, java.lang.String);
}

-keep interface com.riseon.nativeadmob.NativeAdLoadListener {
    public void OnStateChanged(boolean, boolean);
    public void OnShowNotReady();
    public void OnLoadingCompleted(int, java.lang.String, int, int);
    public void OnLoadingStarted();
    public void OnAdPaid(java.lang.String, java.lang.String, double, java.lang.String, int);
    public void OnDisplayed();
    public void OnPresentationFailed(int, java.lang.String);
}

-keep interface com.riseon.nativeadmob.NativeAdCompletedListener {
    public void OnAdCompleted(java.lang.String, boolean, int);
}
