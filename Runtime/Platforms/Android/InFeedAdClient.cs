using System;
using UnityEngine;
using UnityEngine.Android;

namespace RiseOn.NativeAdMob.Android {
    internal sealed class InFeedAdClient : IInFeedAdClient {
        private const string JavaClassName          = "com.riseon.nativeadmob.InFeedAd";
        private const string JavaSetListenerMethod = "SetListener";
        private const string JavaConfigureMethod    = "Configure";
        private const string JavaShowMethod         = "Show";
        private const string JavaHideMethod         = "Hide";
        private const string JavaSetPositionMethod = "SetPosition";
        private const string JavaReleaseMethod      = "Release";

        private AndroidJavaObject javaObject;
        // Anchors the proxy while the Java side holds it.
        private InFeedAdListenerProxy listener;

        internal InFeedAdClient(
            InFeedAd.Settings settings
          , IInFeedAdCallbacks callbacks) {
            javaObject = new AndroidJavaObject(
                JavaClassName
              , AndroidApplication.currentActivity
              , settings.AdUnitId
              , settings.SlotCount
              , settings.CacheSize
              , AdColor.Pack(settings.BackgroundColor));
            listener = new InFeedAdListenerProxy(callbacks);
            javaObject.Call(
                JavaSetListenerMethod
              , new object[] { listener });
        }

        public void ConfigureSlot(
            int slotIndex
          , Vector2Int positionPx
          , Vector2Int sizePx
          , int roundCornerPx, int generation) {
            javaObject?.Call(
                JavaConfigureMethod
              , AndroidApplication.currentActivity
              , slotIndex
              , positionPx.x
              , positionPx.y
              , sizePx.x
              , sizePx.y
              , roundCornerPx
              , generation);
        }

        public void ShowSlot(int slotIndex, int generation) {
            javaObject?.Call(
                JavaShowMethod
              , AndroidApplication.currentActivity
              , slotIndex
              , generation);
        }

        public void HideSlot(int slotIndex) {
            javaObject?.Call(JavaHideMethod, slotIndex);
        }

        public void SetSlotPosition(int slotIndex, Vector2Int positionPx) {
            javaObject?.Call(
                JavaSetPositionMethod
              , slotIndex
              , positionPx.x
              , positionPx.y);
        }

        public void Release() {
            var releasedObject = javaObject;
            javaObject = null;
            listener   = null;
            try {
                releasedObject?.Call(JavaReleaseMethod);
            } catch (Exception exception) {
                Debug.LogException(exception);
            } finally {
                releasedObject?.Dispose();
            }
        }
    }
}