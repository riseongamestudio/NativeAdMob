using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using RiseOn.NativeAdMob.Editor;

namespace RiseOn.NativeAdMob.Validation {
    internal sealed class NativeAdMobBuildCheck : IPreprocessBuildWithReport {
        public int callbackOrder => -10000;

        public void OnPreprocessBuild(BuildReport report) {
            ValidateTarget(report.summary.platform);
        }

        internal static void ValidateTarget(BuildTarget target) {
            if (target is not BuildTarget.Android and not BuildTarget.iOS) return;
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
            return new SettingsProvider("Project/RiseOn/NativeAdMob", SettingsScope.Project) {
                label = "Native AdMob",
                guiHandler = _ => DrawSettings()
            };

            static void DrawSettings() {
                DrawPreviewSettings();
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
                    EditorApplication.ExecuteMenuItem("Assets/Google Mobile Ads/Settings...");
                }

                static void DrawPreviewSettings() {
                    const string Folder = "Assets/RiseOn/NativeAdMob/Resources";
                    const string Path = Folder + "/NativeAdMobPreviewSettings.asset";
                    var settings = Resources.Load<EditorPreviewSettings>(EditorPreviewSettings.ResourceName);
                    EditorGUILayout.LabelField("Editor preview", EditorStyles.boldLabel);
                    if (settings == null) {
                        EditorGUILayout.HelpBox("Preview layers use 30000–30004 by default. Create settings to change their order.", MessageType.Info);
                        if (GUILayout.Button("Create preview settings")) {
                            // Keep any existing asset in place; creation never migrates it.
                            var existing = AssetDatabase.FindAssets("t:EditorPreviewSettings");
                            if (existing.Length > 0) {
                                Selection.activeObject = AssetDatabase.LoadAssetAtPath<EditorPreviewSettings>(AssetDatabase.GUIDToAssetPath(existing[0]));
                                EditorGUIUtility.PingObject(Selection.activeObject);
                            } else {
                                if (!AssetDatabase.IsValidFolder("Assets/RiseOn")) AssetDatabase.CreateFolder("Assets", "RiseOn");
                                if (!AssetDatabase.IsValidFolder("Assets/RiseOn/NativeAdMob")) AssetDatabase.CreateFolder("Assets/RiseOn", "NativeAdMob");
                                if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/RiseOn/NativeAdMob", "Resources");
                                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<EditorPreviewSettings>(), Path);
                            }
                        }
                        return;
                    }
                    var order = EditorGUILayout.IntField(new GUIContent("Preview Order", "Base layer for in-feed. Covers and overlays use the next four orders; input is half a step above its drawing. Applies to new previews."), settings.sortingOrder);
                    order = Mathf.Clamp(order, EditorPreviewSettings.MinimumOrder, EditorPreviewSettings.MaximumOrder);
                    if (order != settings.sortingOrder) {
                        Undo.RecordObject(settings, "Change NativeAdMob preview order");
                        settings.sortingOrder = order;
                        EditorUtility.SetDirty(settings);
                        AssetDatabase.SaveAssetIfDirty(settings);
                    }
                    EditorGUILayout.HelpBox($"In-feed {order}; half cover {order + 1}; half ad {order + 2}; full cover {order + 3}; full ad {order + 4}. Game UI stays in 0–9999.", MessageType.Info);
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