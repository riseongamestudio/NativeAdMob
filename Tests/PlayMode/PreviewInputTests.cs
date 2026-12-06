using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RiseOn.NativeAdMob.Tests {
    public sealed class PreviewInputTests {
        private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

        [UnityTest] public IEnumerator CloseUsesPointerInputWithoutEventSystemAndWithLateGameOwner() {
            Assert.That(Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None), Is.Empty);
            var initialScale = Time.timeScale;
            var dismissed = 0;
            Component preview = null;
            GameObject gameEvents = null;
            try {
                preview = Show(true, new CloseSettings(), () => dismissed++);
                yield return Settle();
                Assert.That(Time.timeScale, Is.Zero);
                Assert.That(preview.GetComponentsInChildren<UnityEngine.UI.Button>(true), Is.Empty);
                Assert.That(preview.GetComponent<GraphicRaycaster>(), Is.Null);
                Assert.That(Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None), Is.Empty);
                Click(preview, "Close");
                yield return null;
                Assert.That(dismissed, Is.EqualTo(1));
                Assert.That(preview == null, Is.True);
                Assert.That(Time.timeScale, Is.EqualTo(initialScale));

                preview = Show(true, new CloseSettings { Cooldown = 1 }, () => dismissed++);
                yield return Settle();
                var root = preview.GetComponent<UIDocument>().rootVisualElement;
                Assert.That(root.Q<UnityEngine.UIElements.Button>("Close").resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
                gameEvents = new GameObject("Game-owned EventSystem", typeof(EventSystem));
                yield return new WaitForSecondsRealtime(1.1f);
                yield return Settle();
                Assert.That(Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Single().gameObject, Is.SameAs(gameEvents));
                Click(preview, "Close");
                yield return null;
                Assert.That(dismissed, Is.EqualTo(2));
                Assert.That(preview == null, Is.True);
                Assert.That(gameEvents != null, Is.True);
                Assert.That(Time.timeScale, Is.EqualTo(initialScale));
            } finally {
                if (preview != null) Object.DestroyImmediate(preview.gameObject);
                if (gameEvents != null) Object.DestroyImmediate(gameEvents);
            }
        }

        [UnityTest] public IEnumerator InFeedInputFollowsPositionAndVisibilityAboveDefaultGameCanvas() {
            var game = new GameObject("Game canvas", typeof(Canvas));
            var canvas = game.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var config = Call("EditorAdConfig", "CreateInFeed", "input-regression", new Vector2Int(30, 50), new Vector2Int(240, 280), Color.black, 0);
            var preview = (Component)Call("EditorAd", "Show", config, (Action)(() => { }));
            try {
                yield return Settle();
                Assert.That(canvas.sortingOrder, Is.Zero);
                Assert.That(preview.GetComponent<Canvas>().sortingOrder, Is.InRange(30000, 32762));
                var document = preview.GetComponent<UIDocument>();
                Assert.That(document.panelSettings.sortingOrder, Is.EqualTo(preview.GetComponent<Canvas>().sortingOrder + .5f));
                var cta = document.rootVisualElement.Q<UnityEngine.UIElements.Button>("Install");
                var previous = cta.worldBound;
                preview.GetType().GetMethod("SetPosition", Flags).Invoke(preview, new object[] { new Vector2Int(80, 80) });
                yield return Settle();
                Assert.That(cta.worldBound.position, Is.Not.EqualTo(previous.position));
                Assert.That(document.rootVisualElement.panel.Pick(cta.worldBound.center), Is.SameAs(cta));
                // Substitute the external URL action while exercising the same pointer mapping.
                var actions = (IEnumerable)preview.GetType().GetField("actions", Flags).GetValue(preview);
                var action = actions.Cast<object>().Single(a => ((RectTransform)a.GetType().GetField("rect", Flags).GetValue(a)).name == "Install");
                var clicked = 0;
                action.GetType().GetField("invoke", Flags).SetValue(action, (Action)(() => clicked++));
                Click(preview, "Install");
                Assert.That(clicked, Is.EqualTo(1));
                preview.GetType().GetMethod("SetVisible", Flags).Invoke(preview, new object[] { false });
                yield return null;
                preview.GetType().GetMethod("SetVisible", Flags).Invoke(preview, new object[] { true });
                yield return Settle();
                Click(preview, "Install");
                Assert.That(clicked, Is.EqualTo(2));
                Assert.That(canvas.sortingOrder, Is.Zero);
                Assert.That(Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None), Is.Empty);
            } finally {
                Object.DestroyImmediate(preview.gameObject);
                Object.DestroyImmediate(game);
            }
        }

        [UnityTest] public IEnumerator CoversAndAdsKeepTheirNativeLayerOrderAndPauseOwnership() {
            var initialScale = Time.timeScale;
            Component full = null, half = null, ad = null;
            try {
                full = (Component)Call("EditorCover", "Create", "Full cover test", (int)Get("EditorSortingOrder", "FullScreenCover"), true);
                full.GetType().GetMethod("ApplyFullScreen", Flags).Invoke(full, new object[] { Color.black });
                half = (Component)Call("EditorCover", "Create", "Half cover test", (int)Get("EditorSortingOrder", "HalfScreenCover"), false);
                half.GetType().GetMethod("Apply", Flags).Invoke(half, new object[] { Color.black, .5f });
                ad = Show(true, new CloseSettings(), () => { });
                yield return Settle();
                var orders = new[] { "InFeedAd", "HalfScreenCover", "HalfScreenAd", "FullScreenCover", "FullScreenAd" }.Select(n => (int)Get("EditorSortingOrder", n)).ToArray();
                Assert.That(orders, Is.Ordered.Ascending);
                Assert.That(orders.Distinct().Count(), Is.EqualTo(5));
                Assert.That(orders.All(n => n >= 30000 && n <= 32766), Is.True);
                Assert.That(ad.GetComponent<Canvas>().sortingOrder, Is.GreaterThan(full.GetComponent<Canvas>().sortingOrder));
                Assert.That(half.GetComponent<UIDocument>().panelSettings.themeStyleSheet, Is.Not.Null);
                var halfRoot = half.GetComponent<UIDocument>().rootVisualElement;
                var blocker = halfRoot.Q("Cover input area");
                Assert.That(blocker.worldBound.height, Is.EqualTo(Screen.height * .5f).Within(1));
                Assert.That(halfRoot.panel.Pick(new Vector2(10, Screen.height * .75f)), Is.SameAs(blocker));
                Assert.That(halfRoot.panel.Pick(new Vector2(10, Screen.height * .25f)), Is.Null);
                Click(ad, "Close");
                yield return null;
                Assert.That(Time.timeScale, Is.Zero, "The full cover still holds pause.");
                Object.DestroyImmediate(full.gameObject); full = null;
                Assert.That(Time.timeScale, Is.EqualTo(initialScale));
            } finally {
                if (ad != null) Object.DestroyImmediate(ad.gameObject);
                if (half != null) Object.DestroyImmediate(half.gameObject);
                if (full != null) Object.DestroyImmediate(full.gameObject);
            }
        }

        private static Component Show(bool full, CloseSettings close, Action dismissed) {
            var config = Call("EditorAdConfig", "CreateFullScreen", "pointer-regression", full, .5f, Color.black, close);
            return (Component)Call("EditorAd", "Show", config, dismissed);
        }

        private static IEnumerator Settle() {
            for (var i = 0; i < 8; ++i) yield return null;
        }

        // Dispatch pointer down/up to the element actually hit by panel picking, not a callback invocation.
        private static void Click(Component preview, string name) {
            var root = preview.GetComponent<UIDocument>().rootVisualElement;
            var button = root.Q<UnityEngine.UIElements.Button>(name);
            Assert.That(button, Is.Not.Null);
            var position = button.worldBound.center;
            Assert.That(root.panel.Pick(position), Is.SameAs(button));
            using (var down = PointerDownEvent.GetPooled(new Event { type = EventType.MouseDown, button = 0, mousePosition = position, clickCount = 1 })) {
                down.target = button; button.SendEvent(down);
            }
            using (var up = PointerUpEvent.GetPooled(new Event { type = EventType.MouseUp, button = 0, mousePosition = position, clickCount = 1 })) {
                up.target = button; button.SendEvent(up);
            }
        }

        private static Type Type(string name) {
            return AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == "RiseOn.NativeAdMob.Editor").GetType("RiseOn.NativeAdMob.Editor." + name);
        }

        private static object Call(string type, string name, params object[] args) {
            return Type(type).GetMethod(name, Flags).Invoke(null, args);
        }

        private static object Get(string type, string name) {
            return Type(type).GetProperty(name, Flags).GetValue(null);
        }
    }
}