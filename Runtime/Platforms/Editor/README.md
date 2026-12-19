# NativeAdMob — Editor

Developers use Play Mode to see representative layouts immediately on Show. Preview does not simulate networking, dwell, retry, or ad rotation. Maintainers keep representative stacked overlay and media-top/scrim in-feed layouts, verify native layout on devices, and align shared padding, tiers, icons, media, corner radii, and badges with Android/iOS.

Keep the preview assembly a runtime assembly with `includePlatforms: []` and constraints `ODIN_INSPECTOR_4_1`, `UNITY_EDITOR`. Unity cannot AddComponent preview components if this assembly becomes editor-only. Android and IOS assemblies compile in the Editor, but only the preview bootstrap registers the platform during Editor Play Mode.

Developers interact with close, CTA, media, icons, and AdChoices through UIDocument; drawing remains uGUI with the existing close and rating sprites. The package creates no EventSystem or input module.

Keep game Canvases in 0–9999. Default preview orders are InFeedAd 30000, HalfScreenCover 30001, HalfScreenAd 30002, FullScreenCover 30003, FullScreenAd 30004. Each input UIDocument sits 0.5 above its corresponding canvas.

Set Preview Order in Project Settings > RiseOn > Native AdMob. Click Create preview settings to create `Assets/RiseOn/NativeAdMob/Resources/NativeAdMobPreviewSettings.asset`; opening the page creates no asset. Preview Order is limited to 30000–32762 so the whole stack and input stay in the native band; new previews read the saved value.

The game retains ownership of its Canvas; the package changes neither game Canvases nor vendor stub prefabs. This stack orders only NativeAdMob-owned views. Use the NativeAdMob overlay preview to check its covers/ads; integrations for other SDKs must place their full-screen previews in the same native band above covers.

Do not use Editor timeScale 0 as evidence that Hide works while Unity is paused natively. Maintainers retain holder-counted pause and restore the previous scale after the last holder releases, including preview destruction.

When integrating Ads Core, set its Editor Sorting Order to at least Preview Order + 4 so Ads-owned mediation previews sit above NativeAdMob FullScreenCover; leave game Canvases and vendor prefabs alone. Direct vendor SDK callers check their SDK's own stub: NativeAdMob does not coordinate or change stubs outside this package.
