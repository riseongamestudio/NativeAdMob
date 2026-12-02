using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RiseOn.NativeAdMob.Validation {
    internal sealed class NativeAdMobBuildCheck : IPreprocessBuildWithReport {
        public int callbackOrder => -10000;

        public void OnPreprocessBuild(BuildReport report) {
            ValidateTarget(report.summary.platform);
        }

        internal static void ValidateTarget(BuildTarget target) {
            if (target is not BuildTarget.Android and not BuildTarget.iOS) {
                throw new BuildFailedException("NativeAdMob supports only Android and iOS players.");
            }
            if (target is BuildTarget.Android && UsesNextGen()) {
                throw new BuildFailedException("NativeAdMob's Android bridge requires the Standard Google Mobile Ads SDK. Open Project Settings > RiseOn > Native AdMob and select Standard.");
            }
        }

        internal static bool UsesNextGen() {
            var settings = Resources.Load<ScriptableObject>("GoogleMobileAdsSettings");
            if (settings == null) {
                throw new BuildFailedException("NativeAdMob cannot find Google Mobile Ads settings. Open Assets > Google Mobile Ads > Settings to create them.");
            }
            // Google's settings type is internal; read its effective choice, including the SDK default.
            var property = settings.GetType().GetProperty("EffectiveGmaAndroidSdk", BindingFlags.Instance | BindingFlags.Public);
            if (property == null) {
                throw new BuildFailedException("NativeAdMob cannot read the effective Android SDK choice. Install the required Google Mobile Ads Unity plugin.");
            }
            return Convert.ToInt32(property.GetValue(settings)) is 1;
        }

        [SettingsProvider]
        private static SettingsProvider CreateSettingsProvider() {
            return new SettingsProvider("Project/RiseOn/Native AdMob", SettingsScope.Project) {
                label = "Native AdMob",
                guiHandler = _ => DrawSettings()
            };

            static void DrawSettings() {
                if (EditorUserBuildSettings.activeBuildTarget is BuildTarget.Android) {
                    try {
                        if (UsesNextGen()) {
                            EditorGUILayout.HelpBox("The Android native bridge requires the Standard Google Mobile Ads SDK.", MessageType.Error);
                            if (GUILayout.Button("Use Standard Android SDK")) SelectStandard();
                        }
                    } catch (BuildFailedException exception) {
                        EditorGUILayout.HelpBox(exception.Message, MessageType.Error);
                    }
                }
                if (GUILayout.Button("Open Google Mobile Ads Settings")) {
                    EditorApplication.ExecuteMenuItem("Assets/Google Mobile Ads/Settings");
                }

                static void SelectStandard() {
                    var settings = Resources.Load<ScriptableObject>("GoogleMobileAdsSettings");
                    var serialized = new SerializedObject(settings);
                    // Serialized SDK fields have no public compile-time type available to this assembly.
                    var overriding = serialized.FindProperty("overrideDefaultGmaAndroidSdk");
                    var selected = serialized.FindProperty("selectedGmaAndroidSdk");
                    if (overriding == null || selected == null) {
                        throw new BuildFailedException("NativeAdMob cannot update this Google Mobile Ads SDK's settings.");
                    }
                    overriding.boolValue = true;
                    selected.intValue = 0;
                    serialized.ApplyModifiedProperties();
                    AssetDatabase.SaveAssetIfDirty(settings);
                }
            }
        }
    }
}