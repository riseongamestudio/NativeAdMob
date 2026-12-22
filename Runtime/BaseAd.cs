using System;
using UnityEngine;

namespace RiseOn.NativeAdMob {
    /// <summary>
    /// Shares the release gate and unit-level events while preserving the native callback thread.<br/>
    /// Callers must dispatch to the Unity main thread before using Unity APIs that require it.
    /// </summary>
    public abstract class BaseAd {
        private const int LoadSuccessCode = 0;

        private protected readonly object nativeAdStateLock = new();
        private protected bool releasedManaged;

        /// <summary>Supply-side events of the ad unit.</summary>
        // Declared in the order an ad lives them: it loads, it goes up,
        // it earns, it goes away. Every list about an ad follows this - the
        // events here, the subscriptions, the handlers - so the order is
        // learned once.
        public event Action<LoadedAdInfo> OnAdLoaded;
        public event Action<AdError> OnAdLoadFailed;
        public event Action<AdInfo> OnAdPaid;

        /// <summary>
        /// Where the game puts this placement.<br/>
        /// No SDK can know it - one native ad unit serves an in-feed cell, a collapsible strip or an end card depending only on who asked - so each placement declares it, and every paid impression this unit raises carries it.
        /// </summary>
        public string Format { get; }

        private protected BaseAd(string adUnitId, string format) {
            if (string.IsNullOrWhiteSpace(adUnitId)) {
                throw new ArgumentException(
                    "A non-empty ad unit ID is required."
                  , nameof(adUnitId));
            }
            Format = format;
        }


        /// <summary>
        /// Events and show callbacks arrive on Unity's main thread.<br/>
        /// Set true only to act the moment native reports, while Unity may be paused behind a full-screen ad or cover: every one of them then arrives on the native thread and the handler must not touch Unity.
        /// </summary>
        public bool RaisesEventsOnNativeThread { get; set; }

        private protected void DispatchFromNative(Action callback) {
            Deliver(() => {
                lock (nativeAdStateLock) {
                    if (releasedManaged) return;
                }
                InvokeSafely(callback);
            });
        }

        private protected void Deliver(Action callback) {
            if (RaisesEventsOnNativeThread) callback();
            else MainThread.Run(callback);
        }

        // The native side reports one completion carrying a code. The two
        // outcomes part company here, so no caller ever has to test a code
        // again to find out which of them it got.
        private protected void RaiseLoadingCompleted(
            int errorCode
          , string errorMessage
          , int cachedCount
          , int cacheSize) {
            if (errorCode is LoadSuccessCode) {
                var loaded = OnAdLoaded;
                if (loaded == null) return;

                LoadedAdInfo info = new(cachedCount, cacheSize);
                InvokeSafely(() => loaded(info));
                return;
            }

            var handler = OnAdLoadFailed;
            if (handler == null) return;

            AdError error = new(errorCode, errorMessage);
            InvokeSafely(() => handler(error));
        }

        private protected void RaiseAdPaid(
            string source
          , string adUnitId
          , double value
          , string currencyCode) {
            var handler = OnAdPaid;
            if (handler == null) return;

            // Native reports the money and the network; only this side knows
            // the placement. The record is therefore assembled here and
            // nowhere else, and it leaves the pack already complete.
            var impression = new AdInfo(
                source
              , adUnitId
              , Format
              , value
              , currencyCode);
            InvokeSafely(() => handler(impression));
        }

        private protected static void InvokeSafely(Action callback) {
            try {
                callback?.Invoke();
            } catch (Exception exception) {
                Debug.LogException(exception);
            }
        }
    }
}