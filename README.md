# RiseOn.NativeAdMob

AdMob native ads in three layouts: full screen, half screen (collapsible), and in-feed slots, with two solid covers ordered alongside ads. Supports Android and iOS, with an Editor preview.

Package `com.riseon.nativeadmob`, namespace `RiseOn.NativeAdMob`.

## Contents

- [Requirements](#requirements)
- [Installation](#installation)
- [Overview](#overview)
- [Quick start](#quick-start)
  - [Create a placement](#create-a-placement)
  - [Callback thread](#callback-thread)
  - [Covers](#covers)
  - [In-feed slots](#in-feed-slots)
  - [Editor](#editor)
- [Components](#components)
- [Change log](#change-log)
- [License](#license)

## Requirements

| Dependency | Installation | Purpose |
|---|---|---|
| Unity 6000.7.0f1 or later | Unity Hub | Minimum supported Unity version |
| Odin Inspector | Install a licensed Sirenix copy | All package assemblies require Odin; Requirements reports its absence |
| `com.google.ads.mobile` 11.5.0 | Installed through `package.json`; OpenUPM needs scope `com.google` | Google Mobile Ads Unity plugin, including native Android `play-services-ads` and iOS pod `Google-Mobile-Ads-SDK` |
| `com.unity.ugui` 2.0.0 | Installed through `package.json` | Editor preview |
| `com.unity.modules.uielements` 1.0.0 | Installed through `package.json` | UI Toolkit preview interaction |

Developers can retain the package in desktop/WebGL builds. These Players log one error at startup per session; ads and covers have no effect and subsequent calls do not repeat platform errors. Editor preview remains available. Android builds must select Standard Google Mobile Ads SDK in Project Settings > RiseOn > Native AdMob (`Project/RiseOn/NativeAdMob`); the validator checks the Android SDK configuration.

## Installation

**RiseOn registry** (recommended): add RiseOn scope `com.riseon` and OpenUPM scope `com.google` (for Google Mobile Ads) to `Packages/manifest.json`, then add the package:

<!-- riseon:self-install -->
```json
{
  "scopedRegistries": [
    {
      "name": "RiseOn",
      "url": "https://upm.riseongamestudio.com",
      "scopes": ["com.riseon"]
    },
    {
      "name": "OpenUPM",
      "url": "https://package.openupm.com",
      "scopes": ["com.google"]
    }
  ],
  "dependencies": {
    "com.riseon.nativeadmob": "2.1.7"
  }
}
```
<!-- /riseon:self-install -->

**Git URL**: *Package Manager → + → Add package from git URL*:

```text
https://github.com/riseongamestudio/NativeAdMob.git
```

Git installations still need a registry such as OpenUPM for Google Mobile Ads; Package Manager does not resolve Git dependencies automatically.

**Local directory**: add the package to `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.riseon.nativeadmob": "file:D:/path/to/NativeAdMob"
  }
}
```

Retain the dependency registries for local installations. Read API changes in [CHANGELOG.md](CHANGELOG.md) when upgrading.

Interactive previews use UIDocument without an EventSystem; drawing retains uGUI and the close sprite. Set **Preview Order** on the Native AdMob page: preview/cover defaults are 30000–30004, above game Canvas orders 0–9999. Click **Create preview settings** to persist the order; opening the page creates no file.

Editor ratings use full/half/outlined sprites. Android/iOS in-feed ratings use antialiased native vectors.

## Overview

| Layout | Class | Purpose |
|---|---|---|
| Full screen | `FullScreenAd` | App open, interstitial, end card |
| Half screen | `HalfScreenAd` | Collapsible in the lower screen; `HeightRatio` is the covered fraction |
| In-feed | `InFeedAd` | List slots; one instance per ad unit, multiple slots |
| Covers | `FullScreenCover`, `HalfScreenCover` | Solid layers covering gaps between ads |

Operating-system native views draw above Unity. The core assembly contains the API and state machine. Android, IOS, and Editor platform assemblies compile in the Editor; Players receive only their platform implementation, which registers with core at startup. The package loads and displays ads; game policy such as remove-ads purchases, frequency, and Remote Config belongs in game code before calling it.

## Quick start

### Create a placement

Create one placement instance at startup, after Google Mobile Ads initialization, and retain it for the app lifetime:

```csharp
using RiseOn.NativeAdMob;
using UnityEngine;

var interstitial = new FullScreenAd(new FullScreenAd.Settings {
    AdUnitId        = "ca-app-pub-xxxxxxxx/yyyyyyyy",
    BackgroundColor = Color.black,
    Format          = "interstitial",                 // Placement name included in every OnAdPaid
    Close           = new CloseSettings { Cooldown = 3 },
});
interstitial.OnAdPaid   += info => LogRevenue(info.Format, info.Value, info.Currency);
interstitial.OnAdHidden += OnInterstitialClosed;
interstitial.Load();      // Call once; the package reloads and retries automatically.

// Show when needed.
if (interstitial.IsReady()) interstitial.Show();
```

- Display results arrive through `OnAdDisplayed`, `OnAdDisplayFailed`, and `OnAdHidden`.
- `HalfScreenAd` works the same way, with `HeightRatio` in `Settings`.
- Set `CacheSize = 2` for placements that display a second ad as soon as the first closes.
- `CloseSettings` controls cooldown (`Cooldown`), button side (`CloseSide`), timer side (`TimerSide`), and whether closing opens the advertised destination (`RedirectOnClose`); change it later with `SetClose`.

### Callback thread

Events and `onDisplayed` callbacks arrive on Unity's main thread, in the order native reported them. Unity is paused while a full-screen ad or cover is up, so they arrive once it resumes.

Set `RaisesEventsOnNativeThread = true` on a placement only to act while Unity is still paused, such as showing the next ad of a chain under the cover. All of its events and callbacks then arrive on the native thread, where the handler must not touch Unity.

### Covers

- Half screen: call `HalfScreenCover.Show(color, heightRatio)` **before** showing a `HalfScreenAd` with the same `HeightRatio`; remove the cover when the ad finishes.
- Full screen: call `FullScreenCover.Show()` first, typically between chained ads. This pauses Unity. An overlay ad of this pack removes the cover itself when its show ends or fails, unless `RaisesEventsOnNativeThread` is set; then, or with another SDK's ad, call `Hide()` from its native callback on every terminal path, including display failure.

### In-feed slots

```csharp
var feed = new InFeedAd(new InFeedAd.Settings {
    AdUnitId  = "ca-app-pub-xxxxxxxx/zzzzzzzz",
    SlotCount = 3,
});

feed.Initialize(new Vector2Int(widthPx, heightPx), roundCornerPx: 24);  // Call after measuring the slot and again when it resizes.
feed[0].SetPosition(new Vector2Int(xPx, yPxFromTop));                   // Pixels, top-left origin.
feed[0].Show();
feed[0].Hide();                                                       // When the slot leaves the viewport.
```

- In-feed loading starts at creation; create it early so the first slot can have an ad ready.
- Show only fully visible slots. The package draws nothing without an ad, so retain a game placeholder underneath.
- Measure uGUI slots and convert corner radii to pixels as described in [core integration, A11](Runtime/README.md#a11-game-integration).

### Editor

Preview interaction uses UIDocument; drawing uses uGUI. Keep game Canvases in 0–9999; preview/cover defaults are 30000–30004. Set Preview Order on the Native AdMob page. See [Editor details](Runtime/Platforms/Editor/README.md).

## Components

| Document | Contents |
|---|---|
| [Runtime/README.md](Runtime/README.md) | Architecture, ad lifecycle, layout engine, templates, shared cache/layer/pause/layout/media/AdChoices rules, operation, and incident records |
| [Android](Runtime/Platforms/Android/README.md) | Activities, window types, event dispatch, javac gate, adb |
| [iOS](Runtime/Platforms/iOS/README.md) | File correspondence, pt/px conventions, subviews, UnityPause |
| [Editor](Runtime/Platforms/Editor/README.md) | Representative captures rather than full simulation, sorting order, pause |

## Change log

See [CHANGELOG.md](CHANGELOG.md).

## License

MIT; see [LICENSE.md](LICENSE.md).
