using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace RiseOn.NativeAdMob.Tests {
    public sealed class PreviewRatingTests {
        [UnityTest] public IEnumerator FullScreenPreviewDrawsSpriteRatingAndPreservesSpriteClose() {
            const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
            var assembly = AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == "RiseOn.NativeAdMob.Editor");
            var configType = assembly.GetType("RiseOn.NativeAdMob.Editor.EditorAdConfig");
            var config = configType.GetMethod("CreateFullScreen", Flags).Invoke(null, new object[] { "hfix-rating", true, .5f, Color.black, new CloseSettings() });
            var view = (Component)assembly.GetType("RiseOn.NativeAdMob.Editor.EditorAd").GetMethod("Show", Flags).Invoke(null, new object[] { config, (Action)(() => { }) });
            yield return null;
            try {
                var texts = view.GetComponentsInChildren<Text>(true);
                Assert.That(texts.Any(t => t.text.Contains("★") || t.text.Contains("☆")), Is.False);
                var stars = view.GetComponentsInChildren<Image>(true).Where(i => i.name == "Star").ToArray();
                Assert.That(stars.Length, Is.EqualTo(5));
                Assert.That(stars.All(i => i.sprite != null), Is.True);
                var close = (RectTransform)view.GetType().GetField("closeButton", Flags).GetValue(view);
                Assert.That(close.GetComponentsInChildren<Image>().Any(i => i.sprite != null), Is.True);
                Assert.That(close.GetComponentInChildren<Text>().text, Is.Empty);
            } finally { UnityEngine.Object.Destroy(view.gameObject); }
            yield return null;
        }
    }
}