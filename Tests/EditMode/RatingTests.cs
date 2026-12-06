using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace RiseOn.NativeAdMob.Tests {
    public sealed class RatingTests {
        [Test] public void RatingUsesFullHalfAndOutlinedSpritesAndNumericText() {
            var parent = new GameObject("Rating test", typeof(RectTransform));
            try {
                var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("RiseOn.NativeAdMob.Editor.EditorRating")).First(t => t != null);
                type.GetMethod("Create", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { parent.transform, 3.5f, 16, Color.yellow, 1.3f });
                var images = parent.GetComponentsInChildren<Image>();
                Assert.That(images.Length, Is.EqualTo(5));
                Assert.That(images[0].sprite, Is.SameAs(images[2].sprite));
                Assert.That(images[3].sprite, Is.Not.SameAs(images[0].sprite));
                Assert.That(images[4].sprite, Is.Not.SameAs(images[3].sprite));
                Assert.That(images.All(i => i.sprite != null && !i.raycastTarget), Is.True);
                Assert.That(images.All(i => i.sprite.texture.filterMode == FilterMode.Bilinear), Is.True);
                Assert.That(parent.GetComponentInChildren<Text>().text, Is.EqualTo("3.5"));
            } finally { UnityEngine.Object.DestroyImmediate(parent); }
        }
    }
}