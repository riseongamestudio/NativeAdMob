using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace RiseOn.NativeAdMob.Editor {
    // The in-Editor stand-in for a device native ad. It mirrors the device
    // renderer's representative layouts - the stacked overlay with its
    // full-bleed media and corner controls, and the in-feed cell as either
    // the scrim-over-media template or the media-top column - so a developer
    // sees in play mode roughly what the device will draw, without any of
    // the device's loading behavior.
    internal sealed partial class EditorAd : MonoBehaviour {
        private enum InFeedTier {
            Compact
          , Regular
          , Roomy
        }

        private const string AdObjectName            = "Native Editor Ad";
        private const string BuiltInFontName        = "LegacyRuntime.ttf";
        private const string AdAttributionText       = "Ad";
        private const string AdChoicesText           = "AdChoices";
        private const string HeadlineText             = "Native Editor Ad";
        private const string AdvertiserText           = "Google Mobile Ads placeholder";
        private const string BodyText                 = "This GameObject previews the native ad layout in the Unity Editor.";
        private const string CallToActionText       = "Install";
        private const string ImageMediaText          = "IMAGE MEDIA";
        private const string FlexibleMediaText       = "IMAGE / VIDEO MEDIA";
        private const string ClickLogText            = "Native ad preview click";
        private const string TestAdClickUrl         = "https://google.com";
        private const string AdChoicesUrl            = "https://support.google.com/My-Ad-Center-Help/answer/12155764";
        private const string AdChoicesClickLogText = "Native AdChoices preview click";
        private const string PanelObjectName         = "Native Ad Panel";
        private const string BackdropObjectName      = "Backdrop";
        private const string ContentAreaObjectName  = "Content Area";
        private const string ContentObjectName       = "Content";
        private const string DetailsObjectName       = "Details";
        private const string IdentityRowObjectName  = "Identity Row";
        private const string IdentityTextObjectName = "Identity Text";
        private const string IconObjectName          = "Icon";
        private const string IconText                 = "APP";
        private const string MediaObjectName         = "Media";
        private const string ScrimObjectName         = "Scrim";
        private const string CloseObjectName         = "Close";
        private const string CountdownObjectName     = "Countdown";
        // U+2715 matches the device mark. U+00D7 is a thinner mathematical
        // operator centered on the mathematical axis rather than in its box.
        private const string CloseText                = "✕";

        // Text keeps 5dp side padding; media extends edge to edge.
        private const int ContentHorizontalPaddingDp     = 5;
        private const int ContentSpacingDp                = 4;
        // The device's control strip: CONTROL_STRIP_HEIGHT_DP on Android,
        // kROControlStripHeight on iOS. Both are 30.
        private const int ControlSizeDp                   = 30;
        private const int ControlBadgeSpacingDp          = 2;
        // The mark Google draws in the corner. The Java side only reserves
        // room for it and never paints, so this is the preview's own
        // assumption: the AdChoices asset is a 15dp glyph, while the 24dp
        // square and 76px width the reserve asks for are the overlay's touch
        // area, not the drawing.
        private const int AdChoicesSizeDp                = 15;
        // The device keeps close and timer this far from the right edge, as
        // a flat number: RIGHT_CONTROL_INSET_DP on Android. Deriving it from
        // the AdChoices size would push the controls further out every time
        // that assumption changed.
        private const int ControlRightInsetDp            = 18;
        private const int AttributionWidthDp              = 24;
        private const int ControlLeftInsetDp =
                AttributionWidthDp
              + ControlBadgeSpacingDp;
        private const int AttributionHeightDp             = 18;
        private const int AttributionFontSize             = 10;
        private const int IconSizeDp                      = 36;
        private const int IconGapDp                       = 8;
        private const int IconFontSize                    = 10;
        private const float MaxIconRowWidthRatio        = 0.33f;
        private const int MediaMinSizeDp                 = 120;
        private const float ScrimAlpha                     = 0.7f;
        // The device rule verbatim: a headline line beside an icon keeps at
        // least this width, otherwise the icon stands alone and the text
        // takes the full width below it.
        private const int MinIconRowTextWidthDp        = 72;
        private const int InFeedCtaMinHeightDp         = 18;
        private const int InFeedCtaMaxHeightDp         = 36;
        private const int InFeedCompactFontSize         = 12;
        private const int InFeedSecondaryFontSize       = 10;
        private const float InFeedTextHeightMultiplier  = 1.2f;
        private const int InFeedCtaMinFontSize         = 10;
        private const int InFeedAttributionMinFontSize = 5;
        private const int MinBadgeSizePx                 = 15;
        private const int InFeedRegularShortSideDp     = 150;
        private const int InFeedRoomyShortSideDp       = 280;
        private const int InFeedCompactIconDp           = 24;
        private const int InFeedRegularIconDp           = 36;
        private const int InFeedRoomyIconDp             = 48;
        private const int InFeedCompactGapDp            = 1;
        private const int InFeedRegularGapDp            = 3;
        private const int InFeedRoomyGapDp              = 5;
        private const int FullscreenHeadlineFontSize     = 18;
        private const int CompactHeadlineFontSize        = 15;
        private const int AdvertiserFontSize              = 12;
        private const int RatingFontSize                  = 12;
        private const int BodyFontSize                    = 13;
        private const int MediaLabelFontSize             = 15;
        // The device's own numbers, not a size that merely looks close:
        // OverlayAdContentView draws these at CLOSE_TEXT_SIZE_SP 20 and
        // COUNTDOWN_TEXT_SIZE_SP 18 inside a 30dp box. This canvas works in
        // dp already, so sp carries over unchanged. Close is deliberately
        // the larger of the two - that difference is part of the look.
        private const int CloseFontSize                   = 20;
        private const int CountdownFontSize               = 18;
        private const int CallToActionFontSize          = 14;
        private const int CallToActionHeightDp          = 44;
        private const float CanvasMatchWidthOrHeight    = 0.5f;
        private const float ScreenChangeTolerance         = 0.001f;
        private const float TextHeightMultiplier          = 1.5f;
        private const float AndroidBaselineDpi            = 160f;
        private const float MinDeviceSimulatorDpi        = 160f;
        private const float InFeedCtaShortSideRatio    = 0.18f;
        private const float InFeedBadgeShortSideRatio  = 0.10f;
        private const float InFeedAttributionAspectRatio = 4f / 3f;
        private const float InFeedCtaFontHeightRatio   = 0.5f;
        // The scrim block's own inset from the cell's edges - a hair on a
        // small cell, a few points on a large one.
        private const float InFeedScrimPaddingRatio     = 0.015f;
        private const int   InFeedScrimPaddingMinDp    = 1;
        private const int   InFeedScrimPaddingMaxDp    = 4;
        // How far a straight-edged asset has to stand back from a rounded
        // corner of radius r so that its own corner just touches the arc:
        // d = r * (1 - 1 / sqrt 2). The device's number, computed the
        // device's way (ceil in pixels) before it is scaled for the canvas.
        private static readonly float inFeedCornerInsetRatio =
                1f - Mathf.Sqrt(.5f);
        // Text is sized by the box it sits in. The same preview draws a 96dp
        // feed cell and a full screen, so one point size cannot serve both:
        // it looks lost in the roomy box and cramped in the tight one. These
        // are the share of the box a label's cap height should take, with a
        // floor so it stays legible and a ceiling so it never shouts.
        private const float IconTextBoxRatio             = 0.26f;
        private const int   IconTextMinSize              = 5;
        private const int   IconTextMaxSize              = 16;
        private const float CallToActionTextBoxRatio   = 0.40f;
        private const int   CallToActionTextMinSize    = 7;
        private const int   CallToActionTextMaxSize    = 18;
        private const float MediaLabelBoxRatio           = 0.085f;
        private const int   MediaLabelMinSize            = 6;
        private const int   MediaLabelMaxSize            = 18;
        private const float AttributionTextBoxRatio      = 0.62f;
        private const int   AttributionTextMinSize       = 4;
        private const int   AttributionTextMaxSize       = 12;
        private static readonly Vector2 referenceResolution =
                new(360f, 800f);
        private static readonly Color secondaryTextColor =
                new(1f, 1f, 1f, 0.8f);
        private static readonly Color controlColor =
                new(0f, 0f, 0f, 0.7f);
        private static readonly Color attributionColor =
                new(1f, 0.76f, 0.03f, 1f);
        // The device call to action verbatim: #2196F3, bordered #1565C0.
        private static readonly Color callToActionColor =
                new(0x21 / 255f, 0x96 / 255f, 0xF3 / 255f, 1f);
        private static readonly Color callToActionBorderColor =
                new(0x15 / 255f, 0x65 / 255f, 0xC0 / 255f, 1f);
        private static readonly Color elementOutlineColor =
                new(0f, 0f, 0f, 0.35f);

        private Action onDismissed;
        private EditorAdConfig config;
        private CanvasScaler canvasScaler;
        private RectTransform panel;
        private RectTransform content;
        private RectTransform attributionRect;
        private RectTransform adChoicesRect;
        private Image panelGraphic;
        // In-feed only: the clearance every asset keeps from the rounded
        // corners, in canvas units; 0 on a square cell.
        private float inFeedCornerInset;
        private EditorAdaptiveLayoutGroup contentLayout;
        private LayoutElement mediaLayoutElement;
        private LayoutElement detailsLayoutElement;
        private VerticalLayoutGroup detailsLayout;
        private RectTransform identityRowRect;
        private RectTransform identityTextRect;
        private LayoutElement iconLayoutElement;
        private Text mediaLabel;
        private Text headlineText;
        private LayoutElement headlineLayoutElement;
        private Text callToActionText;
        private LayoutElement callToActionLayoutElement;
        private Text attributionText;
        private RectTransform closeButton;
        private GameObject countdownControl;
        private Text countdownText;
        private bool closeControlOnLeft;
        private bool countdownControlOnLeft;
        private float countdownRemaining;
        private float lastUiScale = -1f;
        private int lastScreenWidth = -1;
        private int lastScreenHeight = -1;
        private Rect lastSafeArea;
        private bool pausesGame;
        private bool holdsPause;
        private bool dismissed;
        private bool externalUrlOpening;
        private bool externalUrlFocusLost;

        internal static EditorAd Show(
            EditorAdConfig config
          , Action onDismissed) {
            var previewObject = new GameObject(
                AdObjectName
              , typeof(RectTransform)
              , typeof(Canvas)
              , typeof(CanvasScaler)
              , typeof(EditorAd));
            var preview = previewObject.GetComponent<EditorAd>();
            try { Initialize(preview, config, onDismissed); }
            catch { Destroy(previewObject); throw; }
            return preview;

            static void Initialize(
                EditorAd context
              , EditorAdConfig config
              , Action dismissedCallback) {
                context.config = config;
                context.onDismissed = dismissedCallback;
                context.pausesGame = config.PausesGame;

                var canvas = context.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = ResolveCanvasSortingOrder(config.Mode);

                context.canvasScaler = context.GetComponent<CanvasScaler>();
                context.canvasScaler.uiScaleMode =
                        CanvasScaler.ScaleMode.ConstantPixelSize;
                context.canvasScaler.scaleFactor = ResolveUIScale();

                context.panel = CreatePanel(context, config);
                if (config.Mode is EditorAdMode.InFeed) {
                    context.content = CreateInFeedContent(context, context.panel, config);
                } else {
                    context.content = CreateContent(context, context.panel, config);
                }
                context.adChoicesRect = CreateBadges(context, context.panel);
                CreateControls(context, context.panel, config);
                Canvas.ForceUpdateCanvases();
                context.RefreshResponsiveLayout(true);
                CreateInput(context);

                // Through the shared holder count, not straight onto timeScale:
                // the full-screen cover may be holding the game stopped too, and
                // this ad closing must not restart it underneath the cover.
                if (context.pausesGame) {
                    EditorPause.Acquire();
                    context.holdsPause = true;
                }

                static void CreateInput(EditorAd context) {
                    context.inputSettings = ScriptableObject.CreateInstance<UnityEngine.UIElements.PanelSettings>();
                    context.inputSettings.scaleMode = UnityEngine.UIElements.PanelScaleMode.ConstantPixelSize;
                    context.inputSettings.sortingOrder = context.GetComponent<Canvas>().sortingOrder + .5f;
                    var package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(EditorAd).Assembly);
                    context.inputSettings.themeStyleSheet = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.UIElements.ThemeStyleSheet>(package.assetPath + "/Runtime/Platforms/Editor/Preview/NativeAdMobPreview.tss");
                    if (context.inputSettings.themeStyleSheet == null) throw new InvalidOperationException("NativeAdMob preview theme is missing.");
                    context.inputDocument = context.gameObject.AddComponent<UnityEngine.UIElements.UIDocument>();
                    context.inputDocument.panelSettings = context.inputSettings;
                    context.RebuildInput();
                }

                static int ResolveCanvasSortingOrder(
                    EditorAdMode mode) {
                    return mode switch {
                        EditorAdMode.FullScreen =>
                                EditorSortingOrder.FullScreenAd
                      , EditorAdMode.Collapsible =>
                                EditorSortingOrder.HalfScreenAd
                      , _ => EditorSortingOrder.InFeedAd
                    };
                }

                static RectTransform CreatePanel(
                    EditorAd context
                  , EditorAdConfig config) {
                    var panelObject = new GameObject(
                        PanelObjectName
                      , typeof(RectTransform)
                      , typeof(CanvasRenderer)
                      , typeof(Image));
                    panelObject.transform.SetParent(context.transform, false);

                    var panel = panelObject.GetComponent<RectTransform>();
                    ApplyPanelRect(
                        panel
                      , config
                      , ResolveUIScale()
                      , 0f);

                    context.panelGraphic = panelObject.GetComponent<Image>();
                    // The device paints exactly the color the caller named, so the
                    // preview does too - INCLUDING a fully transparent one. Reading
                    // alpha 0 as "nothing was set" and substituting a house color
                    // made the preview disagree with both device sides on the one
                    // case a caller has to be able to ask for: no backdrop at all.
                    context.panelGraphic.color = config.BackgroundColor;
                    var backgroundIsClickable =
                            config.Mode is not EditorAdMode.InFeed;
                    context.panelGraphic.raycastTarget = backgroundIsClickable;

                    var panelButton = panelObject.GetComponent<RectTransform>();
                    if (backgroundIsClickable) {
                        context.AddAction(panelButton,
                            () => context.TryOpenUrl(
                                TestAdClickUrl
                              , ClickLogText));
                    }
                    if (config.Mode is EditorAdMode.InFeed
                            && config.RoundCornerPx > 0) {
                        ApplyRoundedCorners(context, panelObject, panel, config);
                    }
                    return panel;

                    // The device rounds the cell's backdrop and clips everything inside
                    // to the same curve. Here the panel's Image carries the curve as a
                    // sliced sprite and a Mask cuts the children to it; the visible
                    // backdrop moves to a child, because a Mask reads the alpha of its
                    // own graphic - a transparent color, a real answer on the device,
                    // would otherwise erase the mask along with the paint.
                    static void ApplyRoundedCorners(
                        EditorAd context
                      , GameObject panelObject
                      , RectTransform panel
                      , EditorAdConfig config) {
                        context.panelGraphic.sprite = RoundedRectSprite(
                            config.RoundCornerPx / ResolveUIScale());
                        context.panelGraphic.type = Image.Type.Sliced;
                        // A sliced sprite's border is divided by sprite.pixelsPerUnit /
                        // canvas.referencePixelsPerUnit before it is drawn. The sprite
                        // below is rasterized at a few texels per unit, so that ratio
                        // would blow its border up a hundredfold and leave the mask a
                        // blob with no straight edges at all. The multiplier cancels the
                        // canvas half of the ratio exactly, which puts the border back
                        // in the units the sprite was drawn in.
                        var canvas = context.GetComponent<Canvas>();
                        if (canvas != null) {
                            context.panelGraphic.pixelsPerUnitMultiplier =
                                    canvas.referencePixelsPerUnit;
                        }
                        context.panelGraphic.color = Color.white;
                        var mask = panelObject.AddComponent<Mask>();
                        mask.showMaskGraphic = false;

                        var backdropObject = new GameObject(
                            BackdropObjectName
                          , typeof(RectTransform)
                          , typeof(Image));
                        backdropObject.transform.SetParent(panel, false);
                        backdropObject.transform.SetAsFirstSibling();
                        Stretch(backdropObject.GetComponent<RectTransform>());
                        var backdrop = backdropObject.GetComponent<Image>();
                        backdrop.color = config.BackgroundColor;
                        backdrop.raycastTarget = false;

                        static Sprite RoundedRectSprite(float radius) {
                            const int TexelsPerUnit = 4;
                            var r = Mathf.Max(1, Mathf.RoundToInt(radius * TexelsPerUnit));
                            if (roundedRectSprites.TryGetValue(r, out var cached)
                                    && cached != null) {
                                return cached;
                            }

                            var size = 2 * r + 2;
                            var half = new Vector2(size * .5f, size * .5f);
                            var pixels = new Color32[size * size];
                            for (var y = 0; y < size; ++y) {
                                for (var x = 0; x < size; ++x) {
                                    var p = new Vector2(x + .5f, y + .5f) - half;
                                    var q = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y))
                                          - half
                                          + Vector2.one * r;
                                    var d = Vector2.Max(q, Vector2.zero).magnitude
                                          + Mathf.Min(Mathf.Max(q.x, q.y), 0f)
                                          - r;
                                    var alpha = Mathf.Clamp01(.5f - d);
                                    pixels[y * size + x] = new Color32(
                                        255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
                                }
                            }

                            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
                                wrapMode   = TextureWrapMode.Clamp
                              , filterMode = FilterMode.Bilinear
                              , hideFlags  = HideFlags.HideAndDontSave
                            };
                            texture.SetPixels32(pixels);
                            texture.Apply();

                            var sprite = Sprite.Create(
                                texture
                              , new Rect(0f, 0f, size, size)
                              , new Vector2(.5f, .5f)
                              , TexelsPerUnit
                              , 0
                              , SpriteMeshType.FullRect
                              , new Vector4(r, r, r, r));
                            sprite.hideFlags = HideFlags.HideAndDontSave;
                            roundedRectSprites[r] = sprite;
                            return sprite;
                        }
                    }
                }

                // ------------------------------------------------------------------
                // Overlay content - the stacked layout the device renders: media
                // bleeding edge to edge, the identity row, the body and a full-width
                // call to action, with the corner controls overlaid at the top.
                // ------------------------------------------------------------------

                static RectTransform CreateContent(
                    EditorAd context
                  , RectTransform panel
                  , EditorAdConfig config) {
                    var fullScreen = config.Mode is EditorAdMode.FullScreen;
                    var contentObject = new GameObject(
                        ContentObjectName
                      , typeof(RectTransform)
                      , typeof(EditorAdaptiveLayoutGroup));
                    contentObject.transform.SetParent(panel, false);

                    var content = contentObject.GetComponent<RectTransform>();
                    content.anchorMin = Vector2.zero;
                    content.anchorMax = Vector2.one;
                    // Both overlay modes share the device's inset: the media box is
                    // an element like every other, 5dp off the sides, sitting below
                    // the control band.
                    content.offsetMin = new(
                        ContentHorizontalPaddingDp
                      , 0f);
                    content.offsetMax = new(
                        -ContentHorizontalPaddingDp
                      , -ControlSizeDp);

                    context.contentLayout =
                            contentObject
                                    .GetComponent<EditorAdaptiveLayoutGroup>();
                    ConfigureContentLayout(context.contentLayout);
                    if (fullScreen) {
                        context.contentLayout.childAlignment = TextAnchor.LowerCenter;
                    }

                    var mediaText = config.AllowsVideo
                            ? FlexibleMediaText
                            : ImageMediaText;
                    context.mediaLayoutElement =
                            CreateMedia(
                                context
                              , content
                              , mediaText
                              , MediaMinSizeDp
                              , out context.mediaLabel);

                    var detailsObject = new GameObject(
                        DetailsObjectName
                      , typeof(RectTransform)
                      , typeof(VerticalLayoutGroup)
                      , typeof(LayoutElement));
                    detailsObject.transform.SetParent(content, false);
                    context.detailsLayoutElement =
                            detailsObject.GetComponent<LayoutElement>();
                    context.detailsLayoutElement.flexibleWidth = 1f;
                    context.detailsLayout =
                            detailsObject.GetComponent<VerticalLayoutGroup>();
                    context.detailsLayout.spacing = ContentSpacingDp;
                    context.detailsLayout.childAlignment = TextAnchor.MiddleLeft;
                    context.detailsLayout.childControlWidth = true;
                    context.detailsLayout.childControlHeight = true;
                    context.detailsLayout.childForceExpandWidth = true;
                    context.detailsLayout.childForceExpandHeight = false;

                    var identityTextParent =
                            CreateIdentityRow(context, detailsObject.transform);
                    var headlineFontSize = fullScreen
                            ? FullscreenHeadlineFontSize
                            : CompactHeadlineFontSize;
                    context.headlineText = CreateText(
                        identityTextParent
                      , HeadlineText
                      , headlineFontSize
                      , TextAnchor.MiddleLeft
                      , Color.white);
                    context.headlineLayoutElement =
                            context.headlineText.GetComponent<LayoutElement>();

                    CreateText(
                        identityTextParent
                      , AdvertiserText
                      , AdvertiserFontSize
                      , TextAnchor.MiddleLeft
                      , secondaryTextColor);
                    EditorRating.Create(identityTextParent, 4f, RatingFontSize, attributionColor);
                    CreateText(
                        detailsObject.transform
                      , BodyText
                      , BodyFontSize
                      , TextAnchor.MiddleLeft
                      , secondaryTextColor);

                    context.callToActionLayoutElement = context.CreateCallToAction(
                        detailsObject.transform
                      , config.AdUnitId
                      , CallToActionHeightDp
                      , CallToActionFontSize
                      , out context.callToActionText);
                    return content;

                    static void ConfigureContentLayout(
                        EditorAdaptiveLayoutGroup layout) {
                        layout.IsVertical = true;
                        layout.spacing = ContentSpacingDp;
                        layout.childAlignment = TextAnchor.MiddleCenter;
                        layout.childControlWidth = true;
                        layout.childControlHeight = true;
                        layout.childForceExpandWidth = true;
                        layout.childForceExpandHeight = false;
                    }

                    static Transform CreateIdentityRow(EditorAd context, Transform parent) {
                        var identityRowObject = new GameObject(
                            IdentityRowObjectName
                          , typeof(RectTransform)
                          , typeof(HorizontalLayoutGroup)
                          , typeof(LayoutElement));
                        identityRowObject.transform.SetParent(parent, false);
                        context.identityRowRect =
                                identityRowObject.GetComponent<RectTransform>();

                        var identityRowLayout =
                                identityRowObject.GetComponent<HorizontalLayoutGroup>();
                        identityRowLayout.spacing = IconGapDp;
                        identityRowLayout.childAlignment = TextAnchor.MiddleLeft;
                        identityRowLayout.childControlWidth = true;
                        identityRowLayout.childControlHeight = true;
                        identityRowLayout.childForceExpandWidth = false;
                        identityRowLayout.childForceExpandHeight = false;

                        var identityRowLayoutElement =
                                identityRowObject.GetComponent<LayoutElement>();
                        identityRowLayoutElement.minHeight = IconSizeDp;
                        identityRowLayoutElement.flexibleWidth = 1f;

                        context.iconLayoutElement = context.CreateIcon(
                            identityRowObject.transform
                          , IconSizeDp);

                        var identityTextObject = new GameObject(
                            IdentityTextObjectName
                          , typeof(RectTransform)
                          , typeof(VerticalLayoutGroup)
                          , typeof(LayoutElement));
                        identityTextObject.transform.SetParent(
                            identityRowObject.transform
                          , false);
                        context.identityTextRect =
                                identityTextObject.GetComponent<RectTransform>();

                        var identityTextLayout =
                                identityTextObject.GetComponent<VerticalLayoutGroup>();
                        identityTextLayout.childAlignment = TextAnchor.MiddleLeft;
                        identityTextLayout.childControlWidth = true;
                        identityTextLayout.childControlHeight = true;
                        identityTextLayout.childForceExpandWidth = true;
                        identityTextLayout.childForceExpandHeight = false;

                        var identityTextLayoutElement =
                                identityTextObject.GetComponent<LayoutElement>();
                        identityTextLayoutElement.flexibleWidth = 1f;
                        return identityTextObject.transform;
                    }

                    static LayoutElement CreateMedia(
                        EditorAd context
                      , Transform parent
                      , string text
                      , float minimumHeight
                      , out Text label) {
                        var mediaObject = new GameObject(
                            MediaObjectName
                          , typeof(RectTransform)
                          , typeof(CanvasRenderer)
                          , typeof(EditorMediaGraphic)
                          , typeof(LayoutElement));
                        mediaObject.transform.SetParent(parent, false);

                        var graphic =
                                mediaObject.GetComponent<EditorMediaGraphic>();
                        graphic.raycastTarget = true;
                        AddOutline(graphic, elementOutlineColor);

                        var button = mediaObject.GetComponent<RectTransform>();
                        context.AddAction(button,
                            () => context.TryOpenUrl(
                                TestAdClickUrl
                              , ClickLogText));

                        var layout = mediaObject.GetComponent<LayoutElement>();
                        layout.minHeight = minimumHeight;
                        layout.flexibleHeight = 1f;

                        label = CreateOverlayText(
                            mediaObject.transform
                          , text
                          , MediaLabelFontSize
                          , TextAnchor.MiddleCenter
                          , Color.white);
                        Stretch(label.rectTransform);
                        ScaleToBox(
                            label
                          , label.rectTransform
                          , MediaLabelBoxRatio
                          , MediaLabelMinSize
                          , MediaLabelMaxSize
                          , followsShortSide: true);
                        return layout;
                    }
                }

                // ------------------------------------------------------------------
                // In-feed content - the two representative device templates. A
                // compact cell renders the scrim template: the media as the cell's
                // background under one full veil, the texts and button over it. A
                // larger cell renders the media-top column.
                // ------------------------------------------------------------------

                static RectTransform CreateInFeedContent(
                    EditorAd context
                  , RectTransform panel
                  , EditorAdConfig config) {
                    var uiScale = ResolveUIScale();
                    var cellWidth = Mathf.Max(1f, config.SizePx.x / uiScale);
                    var cellHeight = Mathf.Max(1f, config.SizePx.y / uiScale);
                    var shortSide = Mathf.Min(cellWidth, cellHeight);
                    // The corner clearance, and the cell that is left inside it:
                    // what the device's outer column measures against once it has
                    // spent the clearance as its padding.
                    context.inFeedCornerInset = ResolveInFeedCornerInset(config, uiScale);
                    var innerWidth = Mathf.Max(1f, cellWidth - 2f * context.inFeedCornerInset);
                    var innerHeight = Mathf.Max(1f, cellHeight - 2f * context.inFeedCornerInset);
                    var tier = ResolveInFeedTier(shortSide);
                    var gap = ResolveInFeedGap(tier);
                    var headlineHeight =
                            InFeedCompactFontSize * TextHeightMultiplier;
                    var callToActionBandHeight = Mathf.Clamp(
                        shortSide * InFeedCtaShortSideRatio
                      , InFeedCtaMinHeightDp
                      , InFeedCtaMaxHeightDp);
                    // The device rule: the scrim template is how media survives a
                    // cell that cannot host a dedicated media band; any cell that
                    // fits the band gets the media-top column.
                    var mediaBandEstimate =
                            InFeedMediaFloorDp
                          + headlineHeight
                          + callToActionBandHeight
                          + 4 * gap;
                    var scrimTemplate = innerHeight < mediaBandEstimate
                            || innerWidth < InFeedMediaFloorDp;

                    // Where the column's content lives. On the scrim template the
                    // picture is the cell's background and runs under the curve, so
                    // everything stays on the panel and only the text block stands
                    // back; every other template stands its whole column back from
                    // the corners, the way the device pads its outer column.
                    var contentArea = panel;
                    if (!scrimTemplate && context.inFeedCornerInset > 0f) {
                        var contentAreaObject = new GameObject(
                            ContentAreaObjectName
                          , typeof(RectTransform));
                        contentAreaObject.transform.SetParent(panel, false);
                        contentArea = contentAreaObject.GetComponent<RectTransform>();
                        contentArea.anchorMin = Vector2.zero;
                        contentArea.anchorMax = Vector2.one;
                        contentArea.offsetMin =
                                new(context.inFeedCornerInset, context.inFeedCornerInset);
                        contentArea.offsetMax =
                                new(-context.inFeedCornerInset, -context.inFeedCornerInset);
                    }

                    // The media: the whole cell on the scrim template, the top band
                    // of the column otherwise.
                    var mediaObject = new GameObject(
                        MediaObjectName
                      , typeof(RectTransform)
                      , typeof(CanvasRenderer)
                      , typeof(EditorMediaGraphic));
                    mediaObject.transform.SetParent(contentArea, false);
                    var mediaRect = mediaObject.GetComponent<RectTransform>();
                    var mediaGraphic =
                            mediaObject.GetComponent<EditorMediaGraphic>();
                    mediaGraphic.raycastTarget = true;
                    AddOutline(mediaGraphic, elementOutlineColor);
                    var mediaButton = mediaObject.GetComponent<RectTransform>();
                    context.AddAction(mediaButton,
                        () => context.TryOpenUrl(
                            TestAdClickUrl
                          , ClickLogText));
                    context.mediaLabel = CreateOverlayText(
                        mediaObject.transform
                      , config.AllowsVideo
                                ? FlexibleMediaText
                                : ImageMediaText
                      , MediaLabelFontSize
                      , TextAnchor.MiddleCenter
                      , Color.white);
                    Stretch(context.mediaLabel.rectTransform);
                    ScaleToBox(
                        context.mediaLabel
                      , context.mediaLabel.rectTransform
                      , MediaLabelBoxRatio
                      , MediaLabelMinSize
                      , MediaLabelMaxSize
                      , followsShortSide: true);

                    if (scrimTemplate) {
                        Stretch(mediaRect);

                        // One veil over the whole cell, exactly like the device: no
                        // uncovered strip above the text block.
                        var scrimObject = new GameObject(
                            ScrimObjectName
                          , typeof(RectTransform)
                          , typeof(Image));
                        scrimObject.transform.SetParent(panel, false);
                        Stretch(scrimObject.GetComponent<RectTransform>());
                        var scrimImage = scrimObject.GetComponent<Image>();
                        scrimImage.color = new(0f, 0f, 0f, ScrimAlpha);
                        scrimImage.raycastTarget = false;
                    } else {
                        // The media absorbs whatever the text stack leaves free,
                        // the way the device's media-top column grows its picture
                        // instead of keeping an empty band.
                        var secondaryLineHeight =
                                (tier is InFeedTier.Compact
                                        ? InFeedSecondaryFontSize
                                        : AdvertiserFontSize)
                                * InFeedTextHeightMultiplier;
                        var lowerEstimate =
                                InFeedCompactFontSize
                                        * InFeedTextHeightMultiplier
                              + secondaryLineHeight * 2f
                              + (tier is not InFeedTier.Compact
                                        ? secondaryLineHeight
                                        : 0f)
                              + callToActionBandHeight
                              + 5 * gap
                              + 2 * Mathf.Max(gap, 2);
                        mediaRect.anchorMin = new(0f, 1f);
                        mediaRect.anchorMax = new(1f, 1f);
                        mediaRect.pivot = new(0.5f, 1f);
                        mediaRect.anchoredPosition = Vector2.zero;
                        mediaRect.sizeDelta = new(
                            0f
                          , Mathf.Max(
                                InFeedMediaFloorDp
                              , innerHeight - lowerEstimate));
                    }

                    // The bottom stack: icon by the device's shared-line floor, the
                    // headline, the body on roomier tiers, then the button.
                    var contentObject = new GameObject(
                        ContentObjectName
                      , typeof(RectTransform)
                      , typeof(VerticalLayoutGroup)
                      , typeof(ContentSizeFitter));
                    contentObject.transform.SetParent(contentArea, false);
                    var content = contentObject.GetComponent<RectTransform>();
                    content.anchorMin = new(0f, 0f);
                    content.anchorMax = new(1f, 0f);
                    content.pivot = new(0.5f, 0f);
                    content.anchoredPosition = Vector2.zero;
                    content.sizeDelta = new(0f, 0f);

                    var stack = contentObject.GetComponent<VerticalLayoutGroup>();
                    // The device spends no tier inset here - the slot is already
                    // bounded by the card it sits in. The column's only inset is
                    // the corner clearance, and the content area above already
                    // carries it. The scrim template is the exception: its block
                    // sits over the media on the panel itself, so it pads by its
                    // own hair of room, floored by the clearance the column did not
                    // spend. A floor, not a sum: both measure from the same cell
                    // edge, so adding them would spend that border twice.
                    var pad = scrimTemplate
                            ? Mathf.Max(
                                Mathf.Clamp(
                                    Mathf.RoundToInt(shortSide * InFeedScrimPaddingRatio)
                                  , InFeedScrimPaddingMinDp
                                  , InFeedScrimPaddingMaxDp)
                              , Mathf.RoundToInt(context.inFeedCornerInset))
                            : 0;
                    stack.padding = new(pad, pad, pad, pad);
                    stack.spacing = gap;
                    stack.childAlignment = TextAnchor.LowerLeft;
                    stack.childControlWidth = true;
                    stack.childControlHeight = true;
                    stack.childForceExpandWidth = true;
                    stack.childForceExpandHeight = false;

                    var fitter = contentObject.GetComponent<ContentSizeFitter>();
                    fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

                    var iconSize = ResolveInFeedIconSize(tier);
                    var headlineFontSize = tier switch {
                        InFeedTier.Roomy => FullscreenHeadlineFontSize
                      , InFeedTier.Regular => CompactHeadlineFontSize
                      , _ => InFeedCompactFontSize
                    };
                    var secondaryFontSize = tier is InFeedTier.Compact
                            ? InFeedSecondaryFontSize
                            : AdvertiserFontSize;
                    var callToActionHeight = Mathf.RoundToInt(
                        Mathf.Clamp(
                            shortSide * InFeedCtaShortSideRatio
                          , InFeedCtaMinHeightDp
                          , InFeedCtaMaxHeightDp));
                    var callToActionFontSize = Mathf.Clamp(
                        Mathf.RoundToInt(
                            callToActionHeight * InFeedCtaFontHeightRatio)
                      , InFeedCtaMinFontSize
                      , CallToActionFontSize);

                    if (scrimTemplate) {
                        // The device's shared-line floor: the icon only joins the
                        // headline's line when the line keeps 72dp of text.
                        var lineTextWidth =
                                cellWidth - 2 * pad - iconSize - gap;
                        if (lineTextWidth < MinIconRowTextWidthDp) {
                            var iconHolder = new GameObject(
                                IdentityRowObjectName
                              , typeof(RectTransform)
                              , typeof(HorizontalLayoutGroup));
                            iconHolder.transform.SetParent(
                                contentObject.transform
                              , false);
                            var iconHolderLayout =
                                    iconHolder.GetComponent<HorizontalLayoutGroup>();
                            iconHolderLayout.childAlignment =
                                    TextAnchor.MiddleCenter;
                            iconHolderLayout.childControlWidth = false;
                            iconHolderLayout.childControlHeight = false;
                            iconHolderLayout.childForceExpandWidth = false;
                            iconHolderLayout.childForceExpandHeight = false;
                            var iconElement = context.CreateIcon(
                                iconHolder.transform
                              , iconSize);
                            iconElement.GetComponent<RectTransform>().sizeDelta =
                                    new(iconSize, iconSize);

                            context.headlineText = CreateText(
                                contentObject.transform
                              , HeadlineText
                              , headlineFontSize
                              , TextAnchor.MiddleLeft
                              , Color.white
                              , InFeedTextHeightMultiplier);
                        } else {
                            var identityRowObject = new GameObject(
                                IdentityRowObjectName
                              , typeof(RectTransform)
                              , typeof(HorizontalLayoutGroup));
                            identityRowObject.transform.SetParent(
                                contentObject.transform
                              , false);
                            var identityRowLayout =
                                    identityRowObject
                                            .GetComponent<HorizontalLayoutGroup>();
                            identityRowLayout.spacing = gap;
                            identityRowLayout.childAlignment =
                                    TextAnchor.MiddleLeft;
                            identityRowLayout.childControlWidth = true;
                            identityRowLayout.childControlHeight = true;
                            identityRowLayout.childForceExpandWidth = false;
                            identityRowLayout.childForceExpandHeight = false;
                            context.CreateIcon(identityRowObject.transform, iconSize);
                            context.headlineText = CreateText(
                                identityRowObject.transform
                              , HeadlineText
                              , headlineFontSize
                              , TextAnchor.MiddleLeft
                              , Color.white
                              , InFeedTextHeightMultiplier);
                            context.headlineText
                                    .GetComponent<LayoutElement>()
                                    .flexibleWidth = 1f;
                        }
                        context.headlineLayoutElement =
                                context.headlineText.GetComponent<LayoutElement>();

                        var body = CreateText(
                            contentObject.transform
                          , BodyText
                          , secondaryFontSize
                          , TextAnchor.MiddleLeft
                          , secondaryTextColor
                          , InFeedTextHeightMultiplier);
                        body.verticalOverflow = VerticalWrapMode.Truncate;

                        context.callToActionLayoutElement = context.CreateCallToAction(
                            contentObject.transform
                          , config.AdUnitId
                          , callToActionHeight
                          , callToActionFontSize
                          , out context.callToActionText);
                        context.callToActionLayoutElement.minHeight = callToActionHeight;
                        context.callToActionLayoutElement.preferredHeight =
                                callToActionHeight;
                        return content;
                    }

                    // The media-top column carries the full element set the device
                    // prefers: headline, body, advertiser - rating on roomier tiers
                    // - with the icon riding the button's row at the button's
                    // height.
                    context.headlineText = CreateText(
                        contentObject.transform
                      , HeadlineText
                      , headlineFontSize
                      , TextAnchor.MiddleLeft
                      , Color.white
                      , InFeedTextHeightMultiplier);
                    context.headlineLayoutElement =
                            context.headlineText.GetComponent<LayoutElement>();

                    var bodyLine = CreateText(
                        contentObject.transform
                      , BodyText
                      , secondaryFontSize
                      , TextAnchor.MiddleLeft
                      , secondaryTextColor
                      , InFeedTextHeightMultiplier);
                    bodyLine.verticalOverflow = VerticalWrapMode.Truncate;
                    CreateText(
                        contentObject.transform
                      , AdvertiserText
                      , secondaryFontSize
                      , TextAnchor.MiddleLeft
                      , secondaryTextColor
                      , InFeedTextHeightMultiplier);
                    if (tier is not InFeedTier.Compact) {
                        EditorRating.Create(contentObject.transform, 4f, secondaryFontSize, attributionColor, InFeedTextHeightMultiplier);
                    }

                    var actionRowObject = new GameObject(
                        IdentityRowObjectName
                      , typeof(RectTransform)
                      , typeof(HorizontalLayoutGroup));
                    actionRowObject.transform.SetParent(
                        contentObject.transform
                      , false);
                    var actionRowLayout =
                            actionRowObject.GetComponent<HorizontalLayoutGroup>();
                    actionRowLayout.spacing = gap;
                    actionRowLayout.childAlignment = TextAnchor.MiddleLeft;
                    actionRowLayout.childControlWidth = true;
                    actionRowLayout.childControlHeight = true;
                    actionRowLayout.childForceExpandWidth = false;
                    actionRowLayout.childForceExpandHeight = false;
                    context.CreateIcon(
                        actionRowObject.transform
                      , Mathf.Min(iconSize, callToActionHeight));
                    context.callToActionLayoutElement = context.CreateCallToAction(
                        actionRowObject.transform
                      , config.AdUnitId
                      , callToActionHeight
                      , callToActionFontSize
                      , out context.callToActionText);
                    context.callToActionLayoutElement.minHeight = callToActionHeight;
                    context.callToActionLayoutElement.preferredHeight = callToActionHeight;
                    context.callToActionLayoutElement.flexibleWidth = 1f;
                    return content;

                    // The device's number, computed the device's way - ceil in pixels -
                    // then scaled for the canvas.
                    static float ResolveInFeedCornerInset(
                        EditorAdConfig config
                      , float uiScale) {
                        if (config.RoundCornerPx <= 0) return 0f;
                        return Mathf.Ceil(config.RoundCornerPx * inFeedCornerInsetRatio)
                             / uiScale;
                    }

                    static InFeedTier ResolveInFeedTier(float shortSide) {
                        if (shortSide >= InFeedRoomyShortSideDp) {
                            return InFeedTier.Roomy;
                        }
                        if (shortSide >= InFeedRegularShortSideDp) {
                            return InFeedTier.Regular;
                        }
                        return InFeedTier.Compact;
                    }

                    static int ResolveInFeedGap(InFeedTier tier) {
                        return tier switch {
                            InFeedTier.Roomy => InFeedRoomyGapDp
                          , InFeedTier.Regular => InFeedRegularGapDp
                          , _ => InFeedCompactGapDp
                        };
                    }

                    static int ResolveInFeedIconSize(InFeedTier tier) {
                        return tier switch {
                            InFeedTier.Roomy => InFeedRoomyIconDp
                          , InFeedTier.Regular => InFeedRegularIconDp
                          , _ => InFeedCompactIconDp
                        };
                    }
                }

                // ------------------------------------------------------------------
                // Badges and controls
                // ------------------------------------------------------------------

                static RectTransform CreateBadges(EditorAd context, RectTransform panel) {
                    var attributionObject = new GameObject(
                        AdAttributionText
                      , typeof(RectTransform)
                      , typeof(Image));
                    attributionObject.transform.SetParent(panel, false);
                    context.attributionRect =
                            attributionObject.GetComponent<RectTransform>();
                    SetTopLeftRect(
                        context.attributionRect
                      , Vector2.zero
                      , new(
                            AttributionWidthDp
                          , AttributionHeightDp));
                    attributionObject.GetComponent<Image>().color =
                            attributionColor;
                    context.attributionText = CreateOverlayText(
                        attributionObject.transform
                      , AdAttributionText
                      , AttributionFontSize
                      , TextAnchor.MiddleCenter
                      , Color.black);
                    Stretch(context.attributionText.rectTransform);
                    context.attributionText.horizontalOverflow = HorizontalWrapMode.Overflow;
                    ScaleToBox(
                        context.attributionText
                      , context.attributionText.rectTransform
                      , AttributionTextBoxRatio
                      , AttributionTextMinSize
                      , AttributionTextMaxSize);

                    var adChoicesObject = new GameObject(
                        AdChoicesText
                      , typeof(RectTransform)
                      , typeof(CanvasRenderer)
                      , typeof(EditorAdChoicesGraphic));
                    adChoicesObject.transform.SetParent(panel, false);
                    var adChoicesRect =
                            adChoicesObject.GetComponent<RectTransform>();
                    PlaceAdChoices(adChoicesRect, safeTopInset: 0f);
                    var graphic =
                            adChoicesObject
                                    .GetComponent<EditorAdChoicesGraphic>();
                    graphic.raycastTarget = true;
                    var button = adChoicesObject.GetComponent<RectTransform>();
                    context.AddAction(button,
                        () => context.TryOpenUrl(
                            AdChoicesUrl
                          , AdChoicesClickLogText));
                    return adChoicesRect;
                }

                static void CreateControls(
                    EditorAd context
                  , RectTransform panel
                  , EditorAdConfig config) {
                    if (config.Mode is EditorAdMode.InFeed) return;

                    // Random is resolved once per presentation, the way the device
                    // does it; the relative timer modes then read that answer.
                    var closeOnLeft = config.Close.CloseSide switch {
                        CloseSide.Left  => true
                      , CloseSide.Right => false
                      , _                  => UnityEngine.Random.value < 0.5f
                    };
                    context.closeControlOnLeft = closeOnLeft;
                    context.closeButton = CreateControlButton(
                        panel
                      , CloseObjectName
                      , CloseText
                      , CloseFontSize
                      , closeOnLeft);
                    DrawCloseGlyph(context.closeButton);
                    // Closes at once, where a device waits for the redirect to take
                    // the screen before closing. There is nothing to wait for here:
                    // opening a URL hands it to the desktop browser and the Editor
                    // never loses focus, so the wait would only ever end on its
                    // timeout.
                    context.AddAction(context.closeButton, () => {
                        if (config.Close.RedirectOnClose) {
                            context.TryOpenUrl(TestAdClickUrl, ClickLogText);
                        }
                        context.Dismiss();
                    });

                    context.countdownControlOnLeft = config.Close.TimerSide switch {
                        TimerSide.Left            => true
                      , TimerSide.Right           => false
                      , TimerSide.SameAsClose     => closeOnLeft
                      , TimerSide.OppositeOfClose => !closeOnLeft
                      , _                         => UnityEngine.Random.value < 0.5f
                    };
                    context.countdownControl = CreateControlText(
                        panel
                      , CountdownObjectName
                      , config.Close.Cooldown.ToString()
                      , CountdownFontSize
                      , context.countdownControlOnLeft
                      , out context.countdownText);
                    context.countdownRemaining = config.Close.Cooldown;

                    var countdownFinished = config.Close.Cooldown <= 0;
                    context.closeButton.gameObject.SetActive(countdownFinished);
                    context.countdownControl.SetActive(!countdownFinished);

                    // The close mark drawn, not typed - U+2715 has no single font behind
                    // it across OEMs, so the device strokes it and the preview rasterizes
                    // the same strokes.
                    static void DrawCloseGlyph(RectTransform closeButton) {
                        var label = closeButton.GetComponentInChildren<Text>();
                        if (label != null) label.text = string.Empty;

                        var glyph = new GameObject(
                            "CloseGlyph"
                          , typeof(RectTransform)
                          , typeof(Image));
                        glyph.transform.SetParent(closeButton.transform, false);
                        Stretch(glyph.GetComponent<RectTransform>());

                        var image = glyph.GetComponent<Image>();
                        image.sprite         = CloseGlyphSprite();
                        image.color          = Color.white;
                        image.preserveAspect = true;
                        image.raycastTarget  = false;

                        static Sprite CloseGlyphSprite() {
                            if (closeGlyphSprite != null) return closeGlyphSprite;

                            // Four texels per unit keeps the edge crisp at any preview scale.
                            const int TexelsPerUnit = 4;
                            var size   = Mathf.RoundToInt(ControlSizeDp * TexelsPerUnit);
                            var center = new Vector2(size * .5f, size * .5f);
                            var half   = size * CloseGlyphSpanRatio * .5f;
                            var radius = CloseGlyphStrokeDp * TexelsPerUnit * .5f;
                            var a1 = center + new Vector2(-half, -half);
                            var b1 = center + new Vector2( half,  half);
                            var a2 = center + new Vector2(-half,  half);
                            var b2 = center + new Vector2( half, -half);

                            var pixels = new Color32[size * size];
                            for (var y = 0; y < size; ++y) {
                                for (var x = 0; x < size; ++x) {
                                    var p = new Vector2(x + .5f, y + .5f);
                                    var d = Mathf.Min(
                                        DistanceToSegment(p, a1, b1)
                                      , DistanceToSegment(p, a2, b2));
                                    // One texel of falloff past the stroke's edge.
                                    var alpha = Mathf.Clamp01(radius + .5f - d);
                                    pixels[y * size + x] = new Color32(
                                        255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
                                }
                            }

                            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
                                wrapMode   = TextureWrapMode.Clamp
                              , filterMode = FilterMode.Bilinear
                              , hideFlags  = HideFlags.HideAndDontSave
                            };
                            texture.SetPixels32(pixels);
                            texture.Apply();

                            closeGlyphSprite = Sprite.Create(
                                texture
                              , new Rect(0f, 0f, size, size)
                              , new Vector2(.5f, .5f)
                              , TexelsPerUnit);
                            closeGlyphSprite.hideFlags = HideFlags.HideAndDontSave;
                            return closeGlyphSprite;

                            static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b) {
                                var ab = b - a;
                                var t  = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                                return Vector2.Distance(p, a + ab * t);
                            }
                        }
                    }

                    static RectTransform CreateControlButton(
                        RectTransform panel
                      , string objectName
                      , string text
                      , int fontSize
                      , bool onLeft) {
                        var buttonObject = new GameObject(
                            objectName
                          , typeof(RectTransform)
                          , typeof(Image));
                        buttonObject.transform.SetParent(panel, false);

                        var rect = buttonObject.GetComponent<RectTransform>();
                        SetControlRect(rect, onLeft);

                        var image = buttonObject.GetComponent<Image>();
                        image.color = controlColor;

                        var button = buttonObject.GetComponent<RectTransform>();

                        var label = CreateOverlayText(
                            buttonObject.transform
                          , text
                          , fontSize
                          , TextAnchor.MiddleCenter
                          , Color.white);
                        Stretch(label.rectTransform);
                        label.horizontalOverflow = HorizontalWrapMode.Overflow;
                        label.verticalOverflow = VerticalWrapMode.Overflow;
                        return button;
                    }

                    static GameObject CreateControlText(
                        RectTransform panel
                      , string objectName
                      , string text
                      , int fontSize
                      , bool onLeft
                      , out Text label) {
                        var controlObject = new GameObject(
                            objectName
                          , typeof(RectTransform)
                          , typeof(Image));
                        controlObject.transform.SetParent(panel, false);
                        var controlRect =
                                controlObject.GetComponent<RectTransform>();
                        SetControlRect(controlRect, onLeft);
                        controlObject.GetComponent<Image>().color = controlColor;

                        label = CreateOverlayText(
                            controlObject.transform
                          , text
                          , fontSize
                          , TextAnchor.MiddleCenter
                          , Color.white);
                        Stretch(label.rectTransform);
                        label.horizontalOverflow = HorizontalWrapMode.Overflow;
                        label.verticalOverflow = VerticalWrapMode.Overflow;
                        return controlObject;
                    }
                }
            }
        }

        internal void Dismiss() {
            Finish(true);
        }

        // A preview torn down by anything but Finish - a scene load, leaving
        // play mode - still has to give its pause back. With the count shared
        // with the cover, a holder that never let go would keep the game
        // stopped after every cover came down.
        private void OnDestroy() {
            ReleasePause();
            if (inputSettings != null) Destroy(inputSettings);
        }

        private void ReleasePause() {
            if (!holdsPause) return;

            holdsPause = false;
            EditorPause.Release();
        }

        internal void Release() {
            Finish(false);
        }

        internal void SetVisible(bool visible) {
            if (!this || dismissed) return;

            gameObject.SetActive(visible);
        }

        internal void SetPosition(Vector2Int positionPx) {
            if (!this || dismissed || config == null) return;

            config.SetPosition(positionPx);
            RefreshResponsiveLayout(true);
        }

        // One sliced sprite per radius: the four corner cells hold the arc,
        // the center stretches. Rasterized from the rounded box's distance
        // field, the way the close glyph is, so the edge is anti-aliased
        // at any preview scale.
        private static readonly Dictionary<int, Sprite> roundedRectSprites =
                new();

        private static void ApplyPanelRect(
            RectTransform panel
          , EditorAdConfig config
          , float uiScale
          , float minimumPanelHeight) {
            if (config.Mode is EditorAdMode.FullScreen) {
                panel.anchorMin = Vector2.zero;
                panel.anchorMax = Vector2.one;
                panel.pivot = new(0.5f, 0.5f);
                panel.anchoredPosition = Vector2.zero;
                panel.sizeDelta = Vector2.zero;
                panel.offsetMin = Vector2.zero;
                panel.offsetMax = Vector2.zero;
                return;
            }

            if (config.Mode is EditorAdMode.Collapsible) {
                var heightRatio = config.HeightRatio;
                var logicalScreenHeight = Screen.height / uiScale;
                var resolvedHeight = Mathf.Min(
                    logicalScreenHeight
                  , Mathf.Max(
                        logicalScreenHeight * heightRatio
                      , minimumPanelHeight));
                panel.anchorMin = new(0f, 0f);
                panel.anchorMax = new(1f, 0f);
                panel.pivot = new(0.5f, 0f);
                panel.anchoredPosition = Vector2.zero;
                panel.sizeDelta = new(0f, resolvedHeight);
                return;
            }

            var screenWidth = Screen.width / uiScale;
            var screenHeight = Screen.height / uiScale;
            var width = Mathf.Min(
                screenWidth
              , Mathf.Max(1f, config.SizePx.x / uiScale));
            var height = Mathf.Min(
                screenHeight
              , Mathf.Max(1f, config.SizePx.y / uiScale));
            var x = Mathf.Clamp(
                config.PositionPx.x / uiScale
              , 0f
              , Mathf.Max(0f, screenWidth - width));
            var y = Mathf.Clamp(
                config.PositionPx.y / uiScale
              , 0f
              , Mathf.Max(0f, screenHeight - height));
            panel.anchorMin = new(0f, 1f);
            panel.anchorMax = new(0f, 1f);
            panel.pivot = new(0f, 1f);
            panel.anchoredPosition = new(
                x
              , -y);
            panel.sizeDelta = new(width, height);
        }

        private LayoutElement CreateIcon(
            Transform parent
          , int sizeDp) {
            var iconObject = new GameObject(
                IconObjectName
              , typeof(RectTransform)
              , typeof(Image)
              , typeof(LayoutElement));
            iconObject.transform.SetParent(parent, false);

            var image = iconObject.GetComponent<Image>();
            image.color = callToActionColor;
            AddOutline(image, elementOutlineColor);

            var button = iconObject.GetComponent<RectTransform>();
            AddAction(button,
                () => TryOpenUrl(
                    TestAdClickUrl
                  , ClickLogText));

            var layout = iconObject.GetComponent<LayoutElement>();
            layout.minWidth = sizeDp;
            layout.minHeight = sizeDp;
            layout.preferredWidth = sizeDp;
            layout.preferredHeight = sizeDp;

            var label = CreateOverlayText(
                iconObject.transform
              , IconText
              , IconFontSize
              , TextAnchor.MiddleCenter
              , Color.white);
            Stretch(label.rectTransform);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            ScaleToBox(
                label
              , label.rectTransform
              , IconTextBoxRatio
              , IconTextMinSize
              , IconTextMaxSize
              , followsShortSide: true);
            return layout;
        }

        private LayoutElement CreateCallToAction(
            Transform parent
          , string adUnitId
          , int heightDp
          , int fontSize
          , out Text label) {
            var buttonObject = new GameObject(
                CallToActionText
              , typeof(RectTransform)
              , typeof(Image)
              , typeof(LayoutElement));
            buttonObject.transform.SetParent(parent, false);

            var image = buttonObject.GetComponent<Image>();
            image.color = callToActionColor;
            AddOutline(image, callToActionBorderColor);

            var button = buttonObject.GetComponent<RectTransform>();
            AddAction(button,
                () => TryOpenUrl(
                    TestAdClickUrl
                  , $"{ClickLogText}. Ad unit ID: {adUnitId}"));

            var layout = buttonObject.GetComponent<LayoutElement>();
            layout.minHeight = heightDp;
            layout.preferredHeight = heightDp;

            label = CreateOverlayText(
                buttonObject.transform
              , CallToActionText
              , fontSize
              , TextAnchor.MiddleCenter
              , Color.white);
            Stretch(label.rectTransform);
            ScaleToBox(
                label
              , label.rectTransform
              , CallToActionTextBoxRatio
              , CallToActionTextMinSize
              , CallToActionTextMaxSize);
            return layout;
        }

        // The image policy floor the device applies to a registered
        // MediaView; only a video creative demands the 120dp minimum.
        private const int InFeedMediaFloorDp = 48;

        // The close mark's geometry, the device's own two numbers: it spans
        // this share of the box's shorter side, in strokes this thick.
        private const float CloseGlyphSpanRatio = .44f;
        private const float CloseGlyphStrokeDp  = 2.5f;

        // Drawn, not typed - the device draws two strokes because U+2715 has
        // no single font behind it across OEMs, so a typed mark never looks
        // the same twice. The preview mirrors the geometry with two bars.
        // Rasterized once, the way the device draws it: every pixel takes
        // its alpha from its distance to the two strokes - a capsule field,
        // so the round caps and the anti-aliasing fall out of the geometry
        // instead of being glued on from sprites. One Image, one sprite,
        // the same silhouette Android's Canvas and iOS's CAShapeLayer paint.
        private static Sprite closeGlyphSprite;

        private static void SetControlRect(
            RectTransform rect
          , bool onLeft
          , float topInset = 0f) {
            if (onLeft) {
                SetTopLeftRect(
                    rect
                  , new(ControlLeftInsetDp, -topInset)
                  , new(ControlSizeDp, ControlSizeDp));
            } else {
                SetTopRightRect(
                    rect
                  , new(-ControlRightInsetDp, -topInset)
                  , new(ControlSizeDp, ControlSizeDp));
            }
        }

        private static Text CreateText(
            Transform parent
          , string text
          , int fontSize
          , TextAnchor alignment
          , Color color
          , float heightMultiplier = TextHeightMultiplier) {
            var label = CreateOverlayText(
                parent
              , text
              , fontSize
              , alignment
              , color);
            var layout = label.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = fontSize * heightMultiplier;
            layout.preferredHeight = layout.minHeight;
            return label;
        }

        // Every label that lives inside a box of its own gets its size from
        // that box rather than from a constant.
        private static void ScaleToBox(
            Text label
          , RectTransform box
          , float ratio
          , int minimumSize
          , int maximumSize
          , bool followsShortSide = false) {
            label.gameObject
                    .AddComponent<EditorScaledText>()
                    .Configure(
                        box
                      , ratio
                      , minimumSize
                      , maximumSize
                      , followsShortSide);
        }

        private static Text CreateOverlayText(
            Transform parent
          , string text
          , int fontSize
          , TextAnchor alignment
          , Color color) {
            var textObject = new GameObject(
                text
              , typeof(RectTransform)
              , typeof(Text));
            textObject.transform.SetParent(parent, false);

            var label = textObject.GetComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>(
                BuiltInFontName);
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = alignment;
            label.color = color;
            label.raycastTarget = false;
            return label;
        }

        // The border the device buttons carry: a thin rim drawn INSIDE the
        // element's own bounds - an inner stroke, the way GradientDrawable
        // strokes on Android - so the border never grows the element.
        private const float InnerStrokeWidthDp = 1.5f;

        private static void AddOutline(Graphic graphic, Color color) {
            var target = graphic.rectTransform;
            CreateStrokeEdge(
                target, color, new(0f, 1f), new(1f, 1f)
              , new(0.5f, 1f), new(0f, InnerStrokeWidthDp));
            CreateStrokeEdge(
                target, color, new(0f, 0f), new(1f, 0f)
              , new(0.5f, 0f), new(0f, InnerStrokeWidthDp));
            // The side bars stop short of the corners the horizontal bars
            // already own, so a translucent stroke never doubles up there.
            CreateStrokeEdge(
                target, color, new(0f, 0f), new(0f, 1f)
              , new(0f, 0.5f)
              , new(InnerStrokeWidthDp, -2f * InnerStrokeWidthDp));
            CreateStrokeEdge(
                target, color, new(1f, 0f), new(1f, 1f)
              , new(1f, 0.5f)
              , new(InnerStrokeWidthDp, -2f * InnerStrokeWidthDp));

            static void CreateStrokeEdge(
                RectTransform parent
              , Color color
              , Vector2 anchorMin
              , Vector2 anchorMax
              , Vector2 pivot
              , Vector2 size) {
                var edgeObject = new GameObject(
                    "Stroke"
                  , typeof(RectTransform)
                  , typeof(Image));
                edgeObject.transform.SetParent(parent, false);
                var rect = edgeObject.GetComponent<RectTransform>();
                rect.anchorMin = anchorMin;
                rect.anchorMax = anchorMax;
                rect.pivot = pivot;
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = size;
                var image = edgeObject.GetComponent<Image>();
                image.color = color;
                image.raycastTarget = false;
            }
        }

        private static void Stretch(RectTransform rect) {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SetTopLeftRect(
            RectTransform rect
          , Vector2 position
          , Vector2 size) {
            rect.anchorMin = new(0f, 1f);
            rect.anchorMax = new(0f, 1f);
            rect.pivot = new(0f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        // The mark hugs the corner, the way the SDK draws it. Both the build
        // and the safe-inset pass come through here, so neither can undo the
        // other.
        private static void PlaceAdChoices(
            RectTransform adChoices
          , float safeTopInset) {
            if (adChoices == null) return;

            SetTopRightRect(
                adChoices
              , new(0f, -safeTopInset)
              , new(AdChoicesSizeDp, AdChoicesSizeDp));
        }

        private static void SetTopRightRect(
            RectTransform rect
          , Vector2 position
          , Vector2 size) {
            rect.anchorMin = Vector2.one;
            rect.anchorMax = Vector2.one;
            rect.pivot = Vector2.one;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        // ------------------------------------------------------------------
        // Responsive refresh
        // ------------------------------------------------------------------

        private void LateUpdate() {
            RefreshResponsiveLayout(false);
            SyncInput();
        }

        private void RefreshResponsiveLayout(bool force) {
            if (dismissed
                    || config == null
                    || panel == null
                    || content == null) {
                return;
            }

            var uiScale = ResolveUIScale();
            if (!force
                    && Screen.width == lastScreenWidth
                    && Screen.height == lastScreenHeight
                    && Screen.safeArea == lastSafeArea
                    && Mathf.Abs(uiScale - lastUiScale)
                            <= ScreenChangeTolerance) {
                return;
            }

            canvasScaler.scaleFactor = uiScale;
            ApplyPanelRect(panel, config, uiScale, 0f);
            Canvas.ForceUpdateCanvases();
            var safeTopInset = ResolveSafeTopInset(this, uiScale);
            ApplySafeTopInset(this, safeTopInset);
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            if (config.Mode is not EditorAdMode.InFeed) {
                if (MatchIconSizeToIdentityText(this)) {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(content);
                }
                var minimumPanelHeight =
                        ControlSizeDp + LayoutUtility.GetMinHeight(content);
                ApplyPanelRect(
                    panel
                  , config
                  , uiScale
                  , minimumPanelHeight);
                Canvas.ForceUpdateCanvases();
            }
            ApplyBadgeRects(
                this
              , safeTopInset
              , uiScale);
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);

            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;
            lastSafeArea = Screen.safeArea;
            lastUiScale = uiScale;

            static bool MatchIconSizeToIdentityText(EditorAd context) {
                if (context.config.Mode is EditorAdMode.InFeed
                        || context.identityRowRect == null
                        || context.identityTextRect == null
                        || context.iconLayoutElement == null) {
                    return false;
                }

                var textHeight = Mathf.Max(
                    context.identityTextRect.rect.height
                  , LayoutUtility.GetPreferredHeight(context.identityTextRect));
                var maximumIconSize = Mathf.Max(
                    IconSizeDp
                  , context.identityRowRect.rect.width
                        * MaxIconRowWidthRatio);
                var resolvedIconSize = Mathf.Clamp(
                    textHeight
                  , IconSizeDp
                  , maximumIconSize);
                if (Mathf.Approximately(
                            context.iconLayoutElement.preferredWidth
                          , resolvedIconSize)
                        && Mathf.Approximately(
                            context.iconLayoutElement.preferredHeight
                          , resolvedIconSize)) {
                    return false;
                }

                context.iconLayoutElement.minWidth = resolvedIconSize;
                context.iconLayoutElement.minHeight = resolvedIconSize;
                context.iconLayoutElement.preferredWidth = resolvedIconSize;
                context.iconLayoutElement.preferredHeight = resolvedIconSize;
                return true;
            }

            static float ResolveSafeTopInset(EditorAd context, float uiScale) {
                if (context.config.Mode is not EditorAdMode.FullScreen) {
                    return 0f;
                }

                return Mathf.Max(
                    0f
                  , (Screen.height - Screen.safeArea.yMax) / uiScale);
            }

            static void ApplySafeTopInset(EditorAd context, float safeTopInset) {
                if (context.config.Mode is EditorAdMode.InFeed) return;

                // Full screen: the content stays below the control band - the
                // device's avoidance keeps close and timer off the media.
                // Collapsible: the content stays below the control strip.
                if (context.config.Mode is EditorAdMode.FullScreen) {
                    context.content.offsetMax = new(
                        -ContentHorizontalPaddingDp
                      , -(ControlSizeDp + safeTopInset));
                } else {
                    context.content.offsetMax = new(
                        -ContentHorizontalPaddingDp
                      , -ControlSizeDp);
                }
                if (context.attributionRect != null) {
                    SetTopLeftRect(
                        context.attributionRect
                      , new(0f, -safeTopInset)
                      , new(
                            AttributionWidthDp
                          , AttributionHeightDp));
                }
                if (context.closeButton != null) {
                    SetControlRect(
                        context.closeButton.GetComponent<RectTransform>()
                      , context.closeControlOnLeft
                      , safeTopInset);
                }
                if (context.countdownControl != null) {
                    SetControlRect(
                        context.countdownControl.GetComponent<RectTransform>()
                      , context.countdownControlOnLeft
                      , safeTopInset);
                }
            }

            static void ApplyBadgeRects(
                EditorAd context
              , float safeTopInset
              , float uiScale) {
                if (context.config.Mode is EditorAdMode.InFeed) {
                    var minimumBadgeSize = MinBadgeSizePx / uiScale;
                    var badgeSize = ResolveInFeedBadgeSize(context, uiScale);
                    var availableAttributionWidth = Mathf.Max(
                        minimumBadgeSize
                      , context.panel.rect.width
                                - badgeSize);
                    var attributionWidth = Mathf.Clamp(
                        badgeSize * InFeedAttributionAspectRatio
                      , minimumBadgeSize
                      , Mathf.Min(
                            AttributionWidthDp
                          , availableAttributionWidth));
                    // The badges sit on the panel, outside the content area, so
                    // they carry the corner clearance themselves - on the scrim
                    // template too: only the picture runs under the curve.
                    if (context.attributionRect != null) {
                        SetTopLeftRect(
                            context.attributionRect
                          , new(context.inFeedCornerInset, -context.inFeedCornerInset)
                          , new(attributionWidth, badgeSize));
                    }
                    if (context.adChoicesRect != null) {
                        SetTopRightRect(
                            context.adChoicesRect
                          , new(-context.inFeedCornerInset, -context.inFeedCornerInset)
                          , new(badgeSize, badgeSize));
                    }
                    return;
                }

                if (context.attributionRect != null) {
                    SetTopLeftRect(
                        context.attributionRect
                      , new(0f, -safeTopInset)
                      , new(
                            AttributionWidthDp
                          , AttributionHeightDp));
                }
                PlaceAdChoices(context.adChoicesRect, safeTopInset);

                static float ResolveInFeedBadgeSize(EditorAd context, float uiScale) {
                    var minimumBadgeSize = MinBadgeSizePx / uiScale;
                    var shortSide = Mathf.Min(
                        context.panel.rect.width
                      , context.panel.rect.height);
                    return Mathf.Clamp(
                        shortSide * InFeedBadgeShortSideRatio
                      , minimumBadgeSize
                      , AdChoicesSizeDp);
                }
            }
        }

        private static float ResolveUIScale() {
            if (float.IsFinite(Screen.dpi)
                    && Screen.dpi >= MinDeviceSimulatorDpi) {
                return Screen.dpi / AndroidBaselineDpi;
            }

            if (Screen.width <= 0
                    || Screen.height <= 0
                    || referenceResolution.x <= 0f
                    || referenceResolution.y <= 0f) {
                return 1f;
            }

            var widthScale = Screen.width / referenceResolution.x;
            var heightScale = Screen.height / referenceResolution.y;
            var logWidth = Mathf.Log(widthScale, 2f);
            var logHeight = Mathf.Log(heightScale, 2f);
            return Mathf.Max(
                Mathf.Epsilon
              , Mathf.Pow(
                    2f
                  , Mathf.Lerp(
                        logWidth
                      , logHeight
                      , CanvasMatchWidthOrHeight)));
        }

        private void TryOpenUrl(string url, string logMessage) {
            if (externalUrlOpening) return;

            externalUrlOpening = true;
            externalUrlFocusLost = false;
            Debug.Log($"{logMessage}: {url}");
            Application.OpenURL(url);
        }

        private void OnApplicationFocus(bool hasFocus) {
            if (!externalUrlOpening) return;
            if (!hasFocus) {
                externalUrlFocusLost = true;
                return;
            }
            if (!externalUrlFocusLost) return;

            externalUrlOpening = false;
            externalUrlFocusLost = false;
        }

        private void Update() {
            if (countdownControl == null
                    || !countdownControl.activeSelf) {
                return;
            }

            countdownRemaining -= Time.unscaledDeltaTime;
            if (countdownRemaining > 0) {
                countdownText.text =
                        Mathf.CeilToInt(countdownRemaining).ToString();
                return;
            }

            countdownControl.SetActive(false);
            closeButton.gameObject.SetActive(true);
        }

        private void Finish(bool notify) {
            if (!this || dismissed) return;
            dismissed = true;

            ReleasePause();

            var callback = notify ? onDismissed : null;
            onDismissed = null;
            gameObject.SetActive(false);
            Destroy(gameObject);
            callback?.Invoke();
        }
    }
}