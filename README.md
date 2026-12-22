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
| Unity 6000.7.0f1 or newer | Unity Hub | Editor and builds |
| [Odin Inspector](https://odininspector.com) 4.1 | By hand from the Asset Store, before this package | Editor controls; every RiseOn package requires it |
| `com.google.ads.mobile` | Automatic, OpenUPM registry | Google Mobile Ads SDK |
| `com.unity.ugui` | Automatic, Unity registry | Editor preview |
| `com.unity.modules.uielements` | Automatic, built into Unity | Preview interaction |

Desktop and WebGL builds log one error at startup and show no ads. Android builds must select **Standard Google Mobile Ads SDK** in **Project Settings > RiseOn > Native AdMob**; the validator checks it.

## Installation

Install Odin Inspector first. Then add this to `Packages/manifest.json`. Keep the registries and packages the project already has.

<!-- riseon:self-install -->
```json
{
  "scopedRegistries": [
    { "name": "RiseOn", "url": "https://upm.riseongamestudio.com", "scopes": ["com.riseon"] },
    { "name": "OpenUPM", "url": "https://package.openupm.com", "scopes": ["com.google"] }
  ],
  "dependencies": {
    "com.riseon.nativeadmob": "2.1.7"
  }
}
```
<!-- /riseon:self-install -->

Git: in Package Manager, choose **Add package from git URL** and enter `https://github.com/riseongamestudio/NativeAdMob.git`. Keep the registries above: the dependencies come from them.

Local: set the dependency to a `file:` path, `"com.riseon.nativeadmob": "file:D:/path/to/NativeAdMob"`. Keep the registries above: the dependencies come from them.

Previews use UIDocument and need no EventSystem. **Preview Order** on the Native AdMob page sets their sorting order (default 30000 to 30004). Click **Create preview settings** to save it.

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

public sealed class InterstitialExample : MonoBehaviour {
    private void Start() {
        var interstitial = new FullScreenAd(new FullScreenAd.Settings {
            AdUnitId        = "ca-app-pub-xxxxxxxx/yyyyyyyy",   // your ad unit
            BackgroundColor = Color.black,
            Format          = "interstitial",                   // placement name, included in every OnAdPaid
            Close           = new CloseSettings { Cooldown = 3 },
        });
        interstitial.OnAdPaid   += info => Debug.Log($"{info.Format}: {info.Value} {info.Currency}");
        interstitial.OnAdHidden += () => Debug.Log("closed");
        interstitial.Load();      // call once; the package reloads and retries by itself

        // Show when needed.
        if (interstitial.IsReady()) interstitial.Show();
    }
}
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
using RiseOn.NativeAdMob;
using UnityEngine;

public sealed class InFeedExample : MonoBehaviour {
    public void Place(int widthPx, int heightPx, int xPx, int yPxFromTop) {
        var feed = new InFeedAd(new InFeedAd.Settings {
            AdUnitId  = "ca-app-pub-xxxxxxxx/zzzzzzzz",   // your ad unit
            SlotCount = 3,
        });

        feed.Initialize(new Vector2Int(widthPx, heightPx), roundCornerPx: 24);  // after measuring the slot, and on resize
        feed[0].SetPosition(new Vector2Int(xPx, yPxFromTop));                   // pixels, top-left origin
        feed[0].Show();
        feed[0].Hide();                                                         // when the slot leaves the viewport
    }
}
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
