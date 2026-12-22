# NativeAdMob integration contract

Integrators read the [root README](../README.md) for installation and placement creation. Maintainers read these rules before changing transport or layout:

- [Android](Platforms/Android/README.md)
- [iOS](Platforms/iOS/README.md)
- [Editor](Platforms/Editor/README.md)

## A11. Game integration

Events and callbacks arrive on Unity's main thread. With `RaisesEventsOnNativeThread` they stay on the native one (Android dispatches on a HandlerThread, iOS retains the callback thread, Editor callbacks are synchronous), so compute Unity-dependent data in advance.

A pack overlay ad removes the full-screen cover when its show ends, unless `RaisesEventsOnNativeThread` is set. Otherwise call `FullScreenCover.Hide()` from a callback independent of the player loop on every terminal display path, including display failure. Full-screen covers pause Unity; coroutines, Update, and callbacks posted to Unity cannot remove them while the loop is paused. Use `HalfScreenCover` with ratio 1 for full-screen coverage without pausing. Show half-screen covers before half-screen ads to retain window order on both platforms. Keep game Canvases in 0–9999; preview/cover uses the native band 30000–32767, configurable on the Native AdMob page; see the Editor README.

Keep one `InFeedAd` per ad unit, call `Initialize` before using slots, and `Dispose` when dropping the unit. Each `onDisplayed` belongs to its `Item.Show`; hide, reinitialize, and dispose cancel pending callbacks. Late callbacks must not complete new shows, and callbacks run once. Do not add a retry loop over the package's native retry.

## Maintenance decisions to preserve

Retain native-published readiness and cached counts accompanying completion; paid events follow ad identity independently of load generation. Reserve code 0 for successful loads; SDK errors with code 0 use code -1 with the original domain/code/message in the message. Preserve generation across C#, clients, Java/Obj-C++, and callbacks, capturing values before queueing events. Keep static readonly callback anchors and matching JNI/PInvoke signatures at both ends.

Keep immediate previews with representative layouts; they do not simulate networking, dwell, or the full layout engine. Change all three platforms when changing shared layout rules, and verify native differences separately. Keep full-screen ads as Activities/presentations so mediation SDKs retain valid foreground ownership and lifecycles. Keep ads cached for at most one hour; do not destroy warm ads just to load others or use AppOpenAd's four-hour limit. Keep SDK-rendered native AdChoices, valid media dimensions, and real registered asset views.

## Installation requirements

Use Unity 6000.7.0f1 or later and Odin Inspector; every package assembly requires `ODIN_INSPECTOR_4_1`, except Requirements, which reports missing Odin. The package does not call Odin APIs, but RiseOn packages share installation requirements. Ads/covers run on Android/iOS and preview runs in the Editor. Desktop/WebGL builds may retain the package: one unsupported error is logged at startup per session, and ad/cover calls have no effect or repeated platform errors. Select Standard Google Mobile Ads SDK for Android in Project Settings > RiseOn > Native AdMob.

Maintainers preserve the following layout decisions when changing the engine.

## B6. Layout priorities and text rules

Only display layouts valid for the requested rectangle. Prioritize (1) the most elements, then (2) attractive layout, then (3) enlarging important elements.

- **Text is whole or scrolls on one line; never clip it.** Prefer whole text, then font size, then scrolling. In-feed `TEXT_LADDER_MODES` / `TEXT_LADDER_SCALES`: wrapped 1.0/0.85/0.7 → secondary scrolling 0.8/0.65 → wrapped 0.55 → secondary scrolling 0.5 → headline scrolling 0.8/0.65/0.5. A scrolling step is always smaller than the wrapped size that failed; run `NudgeCutTextsWhole` before each step. Overlay rails cap scale by rail **width** (160dp→0, 400dp→1), add lines (headline ≤4, body ≤6), reduce scale by three 0.34 steps, then use marquee; `MARQUEE_TEXT_SHRINK` is 0.8.
- **In-feed scoring** (`EvaluatePlan`): movement 1,000,000/px; empty space 100/px; tier deviation 1,000; each scrolling text 3,000; right-side media 500; scrim 6,000; media area −30/%; each element −10,000. Scrolling pays to retain an element and never outranks removing one.
- **Tiers define text scale, not slot size.** Scoring may choose ROOMY for a 96dp slot, so cap all emitted tier spacing by the slot's short side: `CellSpacingCapPx` = clamp(shortSide×0.02, 1dp, 5dp), CTA padding ≤ shortSide×0.035, scrim padding = clamp(shortSide×0.015, 1dp, 4dp).
- **Missing assets occupy no space.** Hide missing creative assets and reuse their space instead of rejecting the ad. Validation rejects policy failures: clipped text, undersized media, or overlap.
- **72dp floor** (`MIN_ICON_ROW_TEXT_WIDTH_DP`): a headline beside an icon needs ≥72dp text width; otherwise put the icon alone and use full-width text. **One anchor per block:** center text below a standalone icon; left-align beside an icon.
- An icon in the button row uses button height: `min(iconTier, ctaHeight)`.
- Boxes derive size from the slot/ad, and text from boxes: CTA = clamp(shortSide×0.18, 24dp, 36dp), badge = clamp(shortSide×0.10, 15px, 18dp), text ratios 0.45 / 0.55. Thresholds use dp, with intentional pixel floors of 15, 19, and 256.
- The entire rectangle is clickable. The double-click latch releases on visibility for in-feed/half-screen and focus for full-screen.
- Plan avoidance in `onMeasure` using actual dimensions and retain idempotence when requesting layout again; avoid an endless measure → mutate → layout cycle.

## B7. Media policy floors and templates

- **Main assets always use `MediaView`/`GADMediaView`.** `setImageView()` causes AdMob to reject requests with code 3. An image fallback is an `ImageView` child of MediaView.
- **120dp applies only to video creatives.** Images use a 56/88/120dp ladder with a **48dp** floor (`MediaPolicyFloorPx`). If video does not fit, choose a layout **without media**: no undersized video, still image inside MediaView, or scrim. A 96dp slot on a real device **never displays video**.
- **Do not insert custom views inside MediaView:** SDK-owned children do not survive binding. Ambient views are siblings behind it.
- MediaView's black background is intentional; letterbox bands use the panel color and black is reserved for video.
- Prefer left media; `MEDIA_RIGHT` has a 500 penalty and loses ties.
- Scrim is the last option (penalty 6,000): FIT image with a cropped ambient fill dimmed 55% behind it, **one** `#B3000000` veil over the whole slot, and bottom-anchored text. Ambient is exclusive to scrim. `IsAllowedScrimOverlay` permits the scrim text block over media.
- Video is never a background.
- Do not hardcode an aspect-ratio fallback. Without a reported ratio, use the largest empty band meeting the floor; with a ratio, size the box accordingly, grow to actual bounds, and split slack equally during measurement. `DEFAULT_MEDIA_ASPECT_RATIO` is only a probe.
- In-feed MEDIA_TOP consumes excess height; its minimum remains the planned size so validation measures consistently.
- Overlay side-media requires aspect strictly <0.85, panel ≤1.3×W, share ≤0.56, media column height matching aspect, and rail ≥120dp.

## B8. Side-media variants retain the original space budget

A portrait creative in a sufficiently short panel uses a left media column and a right rail: **plain MEDIA_LEFT**. When media leaves height available, CTA and possibly body move underneath: **MEDIA_LEFT with elements below**. The second variant improves appearance, so anything fitting the plain variant must also fit this variant.

With elements below, media stops bleeding to the left edge and aligns with the other elements. Deduct that inset from the existing budget instead of adding it:

```text
x = (media-to-rail gap) + (panel right padding) = 2 × SideRailPadding(railOuterPlain)
share = x / 3   (integer pixels on Android)
remainder 1 → media-to-rail gap; remainder 2 → left and right edges (a balanced pair)
rail interior = W − media − x   (both variants, pixel-exact)
```

Identical `ConfigureResponsiveSideRail` inputs therefore produce identical results; `railScaleCap` reads the plain variant's column width. In `sideRow`, media has fixed width and the rail has weight: adding padding-left without deducting from the budget directly shrinks the rail. See Android `OverlayAdContentView`'s `if (sideMediaLayout)` branch (`sidePaddingBudget`, `sideRowLeftInsetPx`, `railGap`, `sideRowRightPadding`) and iOS `ROOverlayAdContentView.mm`'s `if (_sideMediaLayout)` branch. Measure everything from the media edge plus the left inset. The side-media Ad badge avoids media, follows its right edge, and sits beside the left control. Compare left padding + gap + right padding with budget `x` in view-tree checks.

## B9. Horizontal padding across three platforms

`5dp` applies to panel edges, margins for elements below, and the rail padding **cap**; actual rail padding is `max(2, min(5, railOuterWidth×3%))`. The three edges of side-media with elements below use B8 instead.

| Platform | Constant |
|---|---|
| Android | `OverlayAdContentView.HORIZONTAL_PADDING_DP` |
| iOS | `kROHorizontalPadding` |
| Editor | `EditorAd.ContentHorizontalPaddingDp` |

In-feed slots have **zero padding**, apart from corner insets (B11) and the badge band when the top element is text.

## B10. Overlay media bounds and control avoidance

Media grows upward from the stack, preserving a reported aspect ratio or filling the available area without one. Its fixed bounds are the shared 5dp side margins and panel top. In the control band, close/timer columns act as walls. Grow until the first wall; split horizontal blocking slack equally to center the result.

- Four candidates: between the top-row controls; below that row; between edge-anchored controls immediately under the badge; below edge controls. Choose the largest media and move controls accordingly. Badges may overlap; close/timer must be avoided. Retain Android `layoutUnrenderable` and iOS last-resort branches when no candidate meets the media floor. Half-screen uses the same maximizer.
- Only visible walls count; edge-control candidates start at `top = 0`.
- Both close/timer positions obstruct media regardless of which is visible, with **no buffer**. The available interval is the actual [left..right], and media is centered within it.
- Chrome shrink ladders run for both formats. Compact floors are the stacked-avoid default but do not remove row-separating padding; once an icon is eliminated, settling must not enlarge it again.
- Media margins are measured from the column padding edge; subtract `paddingLeft`.
- Half-screen uses one height resolver (`ResolveHalfScreenPanelHeight`), shared by covers; measure the height the panel actually receives.
- Short panels respect ratio: media → hero icon → ticker (<120dp) → allow growth to 48dp if even ticker does not fit. Stacked half-screen first avoids the control band, shrinking CTA 44→36, icon 36→28, and padding; overlap media only when necessary.
- Check `layoutUnrenderable` when creatives do not fit, including full screen; control boxes are 30dp and close draws two strokes.
- Diagnose a currently visible ad using the [Android view tree and logs](Platforms/Android/README.md#diagnosing-device-layouts), comparing panel, boxes, top, interval, and slack in control-avoidance code.

## B11. Rounded in-feed slots

`InFeedAd.Settings.RoundCornerPx` is the default; the actual radius follows the rectangle through `Initialize(sizePx, roundCornerPx)` → `ConfigureSlot`, allowing the unit to warm at startup before slots are measured. Clamp to half the short side. Geometry is `d = ceil(r × (1 − 1/√2))` (`CornerInsetForRadius` / `kROCornerInsetRatio` / `EditorAd.inFeedCornerInsetRatio`).

- Ordinary layouts inset content to touch the rounded corner; the outer column spends the inset as padding and the engine measures media using `ContentWidth/Height`.
- Scrim backgrounds fill the whole slot and are arc-clipped (`clipToOutline` / `clipsToBounds`). The outer column has no inset; the text block supplies its own.
- Insets are floors, not additions: `scrimPad = max(slot padding, cornerInset)`; badge `edgeInset = max(CONTENT_EDGE_INSET_PX, cornerInset)`.
- The badge belongs to root and supplies its own inset in every template, including scrim.
- Transparent colors still clip.
- Convert radii from canvas units to pixels before passing them to the package.

## B12. Ad attribution and AdChoices

Retain the exact attribution label `Ad` and always show it with the ad. Keep SDK-rendered/clickable AdChoices; `ADCHOICES_TOP_RIGHT` selects the corner, not its inset. Preserve NativeAdView padding and compensating Android content margins when changing in-feed AdChoices: setAdChoicesView does not guarantee movement of the SDK mark. On iOS adjust GADNativeAdAttributionView constraints for in-feed insets instead of frames controlled by Auto Layout. Check `In-feed AdChoices` logs and view trees when upgrading GMA; internal SDK overlay structure has no stable contract. Developers verify AdChoices overlays on devices; Editor shows only a representative 15dp glyph.

## B13. In-feed rotation, dwell, and watchdogs

Rotate by **appearances**; `DWELL_REFRESH_INTERVAL_MS` of 30s applies only to slots that never hide.

- A glance does not count: require `MIN_DWELL_MS` 4s before hide qualifies for rotation; `MIN_SWAP_INTERVAL_MS` 3s spaces swaps.
- Rotate while hidden, after the hide frame commits, posting from the frame callback.
- Foreground means resume, not rotation: present only empty slots and read ad age using elapsed real time there.
- Background Activities cannot draw windows: wait for foreground instead of reporting failure.
- The 1s watchdog covers stuck materialization (`MATERIALIZING_ENTRY_TIMEOUT_MS` 20s, the final safety net) and active entries that never become visible (`ACTIVE_ENTRY_VISIBILITY_TIMEOUT_MS` 3s, only with a pending Show; do not discard prefetch while the feed is hidden).
- Arm expiration where the entry is created.
- Show before readiness re-arms the current delay without counting a failure; repeated display failures use backoff.
