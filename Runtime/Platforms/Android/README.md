# NativeAdMob — Android

Maintainers use the Java bridge under `Bridge/NativeAdMob.androidlib` with the Google Mobile Ads Standard SDK; Next-Gen is blocked before build. Compile every Java file with source/target 8, the Android SDK, and the exact GMA classes.jar resolved by the host; compileOnly avoids packaging the SDK twice. Java/proxy names must match exactly because AndroidJavaProxy dispatches by name. Keep view commands on the main Handler and C# events on a dedicated HandlerThread; capture arguments, including generation, before posting.

Keep full-screen overlays as Activities, using orientation BEHIND to follow the host's portrait, landscape, or auto-rotation. Declare no fixed orientation in the manifest and omit the runtime request on API 26, where translucent Activities cannot request orientation. Keep the full-screen cover opaque and omit noHistory; an ad Activity above it must not cause the cover to finish. Developers show the half-screen cover before the half-screen ad because both use APPLICATION_SUB_PANEL; do not switch to type 1003 to imitate z-order.

Keep native views in the real window's pixel coordinate system, read that window's WindowInsets, and avoid guessing cutouts by device. Keep AdChoices in the SDK view; recheck bytecode/view trees when upgrading GMA because its internal overlay classes have no stable contract. Trigger redirects only from touches starting on close, and wait for the window to lose foreground; an SDK click event does not prove the destination opened. Developers read the pause/callback contract in [core](../../README.md).

## Diagnosing device layouts

Maintainers use the project's Android SDK `adb`, replacing `<serial>` with the target device and `<local-path>` with the output location:

```text
adb -s <serial> logcat -v time -s OverlayAd:V InFeedAd:V NativeAd:V
adb -s <serial> shell dumpsys window windows
adb -s <serial> shell uiautomator dump --windows /data/local/tmp/nativeadmob-ui.xml
adb -s <serial> pull /data/local/tmp/nativeadmob-ui.xml <local-path>
```

Collect logs while reproducing the issue to compare `In-feed validation failed:`, `registered assets overlap` / `is clipped`, and `In-feed AdChoices:` with pixel bounds in the view tree. Use window order and `mFrame` to identify in-feed (`APPLICATION_PANEL`) and half-screen ad/cover (`APPLICATION_SUB_PANEL`) windows. Find AdChoices text, bounds, and `content-desc` in the XML; the SDK owns its child structure. Collect all window trees for in-feed and half-screen ads: `dumpsys activity top` only shows Activity trees and is insufficient for child windows. Run device-path commands in PowerShell; in Git Bash set `MSYS_NO_PATHCONV=1` to preserve `/data/local/tmp/...`.
