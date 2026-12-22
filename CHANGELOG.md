# Change log

All significant changes to `com.riseon.nativeadmob` are recorded here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), with [Semantic Versioning](https://semver.org/).

## [3.0.0] - 2026-12-23

- **Breaking:** ad events and callbacks now arrive on Unity's main thread; `RaisesEventsOnNativeThread` keeps a placement on the native thread.
- The Android library compiles with the game's own SDK version, so a fresh Unity install needs no extra Android platform.

## [2.1.7] - 2026-12-19

- Pin Unity UGUI 2.7.0 for Unity 6000.7.

## [2.1.6] - 2026-12-19

- Align package self-install documentation with the Unity 6.7 Odin 4.1 release.

## [2.1.5] - 2026-12-19

- Declare Unity 6000.7.0f1 metadata for the Odin 4.1 package.

## [2.1.4] - 2026-12-19

- Republish with the Odin 4.1 release tooling pin.

## [2.1.4] - 2026-12-19

- Require Odin Inspector 4.1 with `ODIN_INSPECTOR_4_1` and Unity 6000.7.

## [2.1.2] - 2026-12-16

### Changed

- Installation examples target `com.riseon.nativeadmob@2.1.4`; package documentation is now in English. Package ID, namespace, assembly names, public API and serialized fields remain unchanged.

### Fixed

- Open the exact Google Mobile Ads settings menu command, including its trailing ellipsis.
- Declare the UI Toolkit built-in module used by Editor previews on Unity 6000.3 and 6000.7.

### Tests

- Verify NativeAdMob owns its UI Toolkit dependency closure and preview assembly in the registered package graph.

## [2.1.1] - 2026-12-07

### Fixed

- Preview tests in clean projects restore assets and remove exactly the test directories they created.

## [2.1.0] - 2026-12-06

### Changed

- Preview close, CTA, and AdChoices work through UIDocument when the scene has no EventSystem; close sprites remain unchanged and no input module is created.
- Keep game Canvases in 0–9999; preview/cover defaults are 30000–30004. Click Create preview settings at Project Settings > RiseOn > Native AdMob to create `Assets/RiseOn/NativeAdMob/Resources/NativeAdMobPreviewSettings.asset`, then set Preview Order; changes apply to new previews.
- Developers manually move any old preview settings they created outside Resources into that location; the package does not move assets. Ad APIs are unchanged.
- Editor ratings use antialiased full/half/outline sprites; close buttons retain their drawing behavior.
- Android/iOS in-feed stars use vectors instead of font glyphs; native renderers retain rating fill and empty-star outlines.
- The settings path is `Project/RiseOn/NativeAdMob`; the page label remains Native AdMob. APIs and serialized data are unchanged.

## [2.0.3] - 2026-12-05

### Fixed

- Desktop/WebGL builds can retain NativeAdMob without Android SDK configuration. The package logs one unsupported error at startup per session even before any API call; ad/cover calls avoid native SDKs and do not repeat platform errors.
- Android builds still report missing Google Mobile Ads configuration, unreadable SDK selection, or Next-Gen selection; Android/iOS still report missing bootstraps. APIs and serialized data are unchanged; callers need no changes.

## [2.0.2] - 2026-12-04

### Fixed

- `LogMissingPlatform` is a static local helper at the end of the `Platform` getter; the getter retains both error messages and logs only once when the platform or cover interface is missing.

## [2.0.1] - 2026-12-03

### Fixed

- Android minified builds package consumer keep rules for constructors, JNI methods, covers, and callback interfaces that Unity invokes by name.
- Overlay completion and in-feed display callbacks use static local helpers with explicit context, preserving callback order, reload, generation, and native threads.
- All 30 single-owner ARGB color, cover, configuration, and preview construction helpers are static locals at the end of their callers, with explicit context; layout, sprite caches, and preview callbacks are preserved.
- Editor preview constants use PascalCase and American spelling; values and layouts are unchanged.

## [2.0.0] - 2026-12-03

- The README documents Odin, minimum SDK versions, and registry/Git/local installation; registry examples follow the released version.

### Fixed

- Launcher, lint, and release use one tooling revision; the validator checks metadata/GUIDs at `.androidlib` plugin roots.

### Shared tooling alignment

- Launcher, checklist, and lint/release workflows share a UPM revision with SHA/digest verification. Developers run `python tools/riseon.py check` as described in CONTRIBUTING; source tooling is excluded from package archives.
- Package metadata identifies the source repository and README examples install the manifest version. Maintainers check C# worktree, Git blob, and archive bytes before release; versions remain unchanged until release.

### Changed

- Require Unity 6000.7.0f1 or later and Odin Inspector. Requirements reports missing Odin; other assemblies are gated.
- Ad functionality targets Android/iOS; Android requires Standard Google Mobile Ads SDK. Project Settings > RiseOn > Native AdMob reports Next-Gen and offers a button to select Standard.
- `OnAdPaid` provides `AdInfo`, whose constructor is internal. External code constructing it must use game-owned revenue data or callback results; there is no old-constructor shim.
- Rename assembly/rootNamespace/namespace `RiseOn.NativeAdMob.iOS` to `RiseOn.NativeAdMob.IOS`; update named references, IVT, and consumer assembly-qualified type names. Asmdef GUIDs are unchanged, so GUID references need no changes. IOS types are internal with no serialized fields; consumers review their own reflection/type strings and serialized data, without MovedFrom/aliases.
- Use `EditorGraphicUtils`, PascalCase constants, and lowerCamelCase callback anchors; C# bytes use BOM, CRLF, and no final newline.
- Child READMEs document current thread, pause, cache, and preview contracts.
- Install through the RiseOn registry; repository workflows create release assets on tag pushes using the `**` filter. This change itself created no tag or new version.

### Fixed

- SDK load errors with code 0 on Android/iOS are reported as failures, retaining original domain/code/message in details.
- Old in-feed display callbacks cannot complete new shows after Hide, Initialize, or Dispose.
- Android overlays follow host orientation, including landscape; API 26 omits orientation requests for translucent Activities.
- Creating an ad before platform registration reports an explicit bootstrap error.
- `BaseAd` summaries document native-thread callbacks and the caller's responsibility to marshal Unity work to the main thread.
- The core README documents Android view-tree collection and current preview fields; single-owner UI helpers live in their callers, private static readonly preview fields use lowerCamelCase, and comments use American spelling.

## [1.0.3] - 2026-09-25

### Fixed

- UnityLinker stripped unreferenced `RiseOn.NativeAdMob.Android` and `RiseOn.NativeAdMob.iOS` platform assemblies when installed as a package, preventing platform bootstrap and ad display. Both declare `[assembly: AlwaysLinkAssembly]`. Installations under `Assets/` were unaffected because Unity does not strip project assemblies this way.

## [1.0.2] - 2026-09-23

### Changed

- Adopt the Unity package layout: `Core/` becomes `Runtime/`, and `Platform/<Platform>` becomes `Runtime/Platforms/<Platform>` (Android, iOS, Editor). Assembly names, namespaces, and GUIDs are unchanged; existing projects need no changes.
- Rename `LICENSE` to `LICENSE.md`, the Unity package convention used by Package Manager's Licenses button.
- The root README contains introduction, installation, and quick start; detailed architecture, shared rules, and operation move to `Runtime/README.md`.

### Added

- `CHANGELOG.md`.
- `documentationUrl` in `package.json`, pointing to the correct version's GitHub README.

## [1.0.1] - 2026-09-21

### Changed

- Add author "RiseOn" and change `displayName` to "Native AdMob" in `package.json`.

## [1.0.0] - 2026-09-21

Initial UPM package release.

### Added

- AdMob native `FullScreenAd`, collapsible `HalfScreenAd`, and `InFeedAd`, plus `FullScreenCover` and `HalfScreenCover`.
- Android Java and iOS Obj-C++ implementations, and Editor preview.
- MIT license.
