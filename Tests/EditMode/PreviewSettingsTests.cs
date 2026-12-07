using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace RiseOn.NativeAdMob.Tests {
    public sealed class PreviewSettingsTests {
        [Test] public void SavedPreviewOrderAppliesToAllLayersWithinTheNativeBand() {
            const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
            const string Folder = "Assets/RiseOn/NativeAdMob/Resources";
            const string Path = Folder + "/NativeAdMobPreviewSettings.asset";
            var type = typeof(FullScreenAd).Assembly.GetType("RiseOn.NativeAdMob.Editor.EditorPreviewSettings");
            var settings = Resources.Load("NativeAdMobPreviewSettings", type) as ScriptableObject;
            var created = settings == null;
            var saved = created ? 30000 : (int)type.GetField("sortingOrder", Flags).GetValue(settings);
            // The topmost folder this test makes; deleting it takes the asset and every folder under it, and nothing else.
            string topmost = null;
            try {
                if (created) {
                    foreach (var (parent, name) in new[] { ("Assets", "RiseOn"), ("Assets/RiseOn", "NativeAdMob"), ("Assets/RiseOn/NativeAdMob", "Resources") }) {
                        if (AssetDatabase.IsValidFolder(parent + "/" + name)) continue;
                        AssetDatabase.CreateFolder(parent, name);
                        topmost ??= parent + "/" + name;
                    }
                    settings = ScriptableObject.CreateInstance(type);
                    AssetDatabase.CreateAsset(settings, Path);
                }
                var layers = AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == "RiseOn.NativeAdMob.Editor").GetType("RiseOn.NativeAdMob.Editor.EditorSortingOrder");
                foreach (var value in new[] { 30120, int.MinValue, int.MaxValue }) {
                    type.GetField("sortingOrder", Flags).SetValue(settings, value);
                    var first = (int)layers.GetProperty("InFeedAd", Flags).GetValue(null);
                    var last = (int)layers.GetProperty("FullScreenAd", Flags).GetValue(null);
                    Assert.That(first, Is.EqualTo(Mathf.Clamp(value, 30000, 32762)));
                    Assert.That(last, Is.EqualTo(first + 4));
                    Assert.That(last + .5f, Is.LessThan(32767));
                }
            } finally {
                if (created) AssetDatabase.DeleteAsset(topmost ?? Path);
                else type.GetField("sortingOrder", Flags).SetValue(settings, saved);
            }
        }
    }
}