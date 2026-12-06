using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using ToolkitButton = UnityEngine.UIElements.Button;

namespace RiseOn.NativeAdMob.Editor {
    internal sealed partial class EditorAd {
        private sealed class PreviewAction {
            internal RectTransform rect;
            internal Action invoke;
            internal ToolkitButton button;
        }

        private readonly List<PreviewAction> actions = new();
        private UIDocument inputDocument;
        private PanelSettings inputSettings;

        private void AddAction(RectTransform rect, Action invoke) {
            actions.Add(new PreviewAction { rect = rect, invoke = invoke });
        }

        private void OnEnable() {
            if (inputDocument != null) RebuildInput();
        }

        private void RebuildInput() {
            var root = inputDocument.rootVisualElement;
            root.Clear();
            root.pickingMode = PickingMode.Ignore;
            root.StretchToParentSize();
            foreach (var action in actions) {
                var button = new ToolkitButton(() => {
                    if (!dismissed && action.rect != null && action.rect.gameObject.activeInHierarchy) action.invoke();
                }) { name = action.rect.name };
                button.style.position = Position.Absolute;
                button.style.backgroundColor = Color.clear;
                button.style.borderLeftWidth = button.style.borderRightWidth = 0;
                button.style.borderTopWidth = button.style.borderBottomWidth = 0;
                button.style.marginLeft = button.style.marginRight = 0;
                button.style.marginTop = button.style.marginBottom = 0;
                button.style.paddingLeft = button.style.paddingRight = 0;
                button.style.paddingTop = button.style.paddingBottom = 0;
                button.style.minWidth = button.style.minHeight = 0;
                action.button = button;
                root.Add(button);
            }
            SyncInput();
        }

        // Match the painted assets through safe-area, screen, position, and visibility changes.
        private void SyncInput() {
            if (inputDocument == null) return;
            var root = inputDocument.rootVisualElement;
            if (root.childCount != actions.Count) { RebuildInput(); return; }
            if (root.panel == null) return;
            foreach (var action in actions) {
                var rect = action.rect;
                var visible = !dismissed && rect != null && rect.gameObject.activeInHierarchy;
                action.button.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
                if (!visible) continue;
                var bounds = Intersect(ScreenRect(rect), new Rect(0, 0, Screen.width, Screen.height));
                for (var parent = rect.parent; parent != null; parent = parent.parent) {
                    if (parent.GetComponent<Mask>() == null && parent.GetComponent<RectMask2D>() == null) continue;
                    bounds = Intersect(bounds, ScreenRect((RectTransform)parent));
                }
                var min = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(bounds.xMin, Screen.height - bounds.yMax));
                var max = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(bounds.xMax, Screen.height - bounds.yMin));
                action.button.style.left = min.x;
                action.button.style.top = min.y;
                action.button.style.width = Mathf.Max(0, max.x - min.x);
                action.button.style.height = Mathf.Max(0, max.y - min.y);
            }

            static Rect Intersect(Rect a, Rect b) {
                var min = Vector2.Max(a.min, b.min);
                return Rect.MinMaxRect(min.x, min.y, Mathf.Max(min.x, Mathf.Min(a.xMax, b.xMax)), Mathf.Max(min.y, Mathf.Min(a.yMax, b.yMax)));
            }
            static Rect ScreenRect(RectTransform rect) {
                var corners = new Vector3[4];
                rect.GetWorldCorners(corners);
                return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
            }
        }
    }
}