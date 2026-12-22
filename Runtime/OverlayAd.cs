using System;
using UnityEngine;

namespace RiseOn.NativeAdMob {
    /// <summary>
    /// The shared engine of the two overlay formats - an ad presented over the game in its own window.<br/>
    /// FullScreenAd covers the whole screen; HalfScreenAd covers a bottom slice.<br/>
    /// The constructor is assembly-locked: those two are its only faces.
    /// </summary>
    public abstract class OverlayAd : BaseAd, IOverlayAdCallbacks {
        private const int InvalidGeneration = 0;
        private const string AdReleasedError        = "Ad released";
        private const string AdAlreadyShowingError = "Ad already showing";
        // A show that never reached the screen. The native side owns its own
        // codes; this one is raised on this side of the boundary.
        private const int ShowRejectedCode = -1;

        /// <summary>Presentation-side events of this placement.</summary>
        public event Action OnAdDisplayed;
        public event Action<AdError> OnAdDisplayFailed;
        public event Action OnAdHidden;

        private IOverlayAdClient client;
        private bool showPendingOrActive;
        private bool cachedAdReady;
        private bool cachedAdLoading;
        private int  showGeneration;

        private protected OverlayAd(
            string adUnitId
          , string format
          , bool fullScreen
          , float heightRatio
          , int cacheSize
          , Color backgroundColor
          , in CloseSettings controls)
            : base(adUnitId, format) {
            if (AdPlatformRegistry.IsUnsupported) return;

            var platform = AdPlatformRegistry.Installed;
            if (platform == null) {
                throw new InvalidOperationException(
                    $"NativeAdMob platform bootstrap is missing on {Application.platform}.");
            }
            client = platform.CreateOverlay(
                new OverlayAdSettings {
                    AdUnitId         = adUnitId
                  , FullScreen = fullScreen
                  , HeightRatio      = heightRatio
                  , CacheSize        = cacheSize
                  , BackgroundColor  = AdColor.Pack(backgroundColor)
                  , Close         = controls
                }
              , this);
        }

        /// <summary>
        /// Replaces the whole control strip: the ad shown next carries these.<br/>
        /// Every knob moves together, so a placement never ends up with one rule from an old plan and one from a new one.
        /// </summary>
        public void SetClose(in CloseSettings controls) {
            lock (nativeAdStateLock) {
                if (releasedManaged) return;

                client?.SetClose(controls);
            }
        }

        public void Load() {
            lock (nativeAdStateLock) {
                if (releasedManaged || client == null) return;

                client.Load();
            }
        }

        public void Show() {
            if (AdPlatformRegistry.IsUnsupported) return;

            int    generation = InvalidGeneration;
            string rejectedError = null;
            lock (nativeAdStateLock) {
                if (releasedManaged || client == null) {
                    rejectedError = AdReleasedError;
                } else if (showPendingOrActive) {
                    rejectedError = AdAlreadyShowingError;
                } else {
                    showPendingOrActive = true;
                    generation          = ++showGeneration;
                }
            }

            // A show that is turned away never reaches the screen, which is
            // the same news as one that breaks on the way there.
            if (rejectedError != null) {
                RaiseDisplayFailed(ShowRejectedCode, rejectedError);
                return;
            }

            lock (nativeAdStateLock) {
                if (!releasedManaged
                 && showPendingOrActive
                 && generation == showGeneration
                 && client != null) {
                    // The show id travels with the call and is echoed back, so
                    // a completion can only resolve the show that registered it.
                    client.Show(generation);
                }
            }
        }

        public void Hide() {
            lock (nativeAdStateLock) {
                if (releasedManaged) return;

                client?.Hide();
            }
        }

        public bool IsReady() {
            lock (nativeAdStateLock) {
                return
                    !releasedManaged
                 && !showPendingOrActive
                 && client != null
                 && cachedAdReady;
            }
        }

        public bool IsLoading() {
            lock (nativeAdStateLock) {
                return
                    !releasedManaged
                 && client != null
                 && cachedAdLoading;
            }
        }

        public void Release() {
            IOverlayAdClient releasedClient;
            bool             showWasPending;
            lock (nativeAdStateLock) {
                if (releasedManaged) return;

                releasedManaged = true;
                releasedClient  = client;
                client          = null;

                showWasPending      = showPendingOrActive;
                showPendingOrActive = false;
                cachedAdReady       = false;
                cachedAdLoading     = false;
                ++showGeneration;
            }

            releasedClient?.Release();
            // A show still in flight can no longer land.
            if (showWasPending) {
                RaiseDisplayFailed(ShowRejectedCode, AdReleasedError);
            }
        }

        void IOverlayAdCallbacks.OnLoadingCompleted(
            int errorCode
          , string errorMessage
          , int cachedCount
          , int cacheSize)
            => DispatchFromNative(
                () => RaiseLoadingCompleted(
                    errorCode
                  , errorMessage
                  , cachedCount
                  , cacheSize));

        void IOverlayAdCallbacks.OnAdPaid(
            string source
          , string adUnitId
          , double value
          , string currencyCode)
            => DispatchFromNative(
                () => RaiseAdPaid(source, adUnitId, value, currencyCode));

        // Synchronous under the lock: IsReady right after a load completes
        // must already see the new state.
        void IOverlayAdCallbacks.OnStateChanged(bool isReady, bool isLoading) {
            lock (nativeAdStateLock) {
                if (releasedManaged) return;

                cachedAdReady   = isReady;
                cachedAdLoading = isLoading;
            }
        }

        void IOverlayAdCallbacks.OnShowNotReady() {}

        void IOverlayAdCallbacks.OnDisplayed() {
            DispatchFromNative(() => InvokeSafely(OnAdDisplayed));
            // The replacement starts the moment this ad reaches the screen, so
            // the next placement finds one waiting instead of a load that only
            // began when this ad closed.
            Load();
        }

        void IOverlayAdCallbacks.OnDisplayFailed(int errorCode, string errorMessage) {
            UncoverBeforeMainThread();
            DispatchFromNative(() => RaiseDisplayFailed(errorCode, errorMessage));
        }

        void IOverlayAdCallbacks.OnShowCompleted(
            int showId
          , string errorMessage
          , bool adConsumed
          , int cachedCount) {
            if (!TryTakeShow(this, showId, cachedCount)) return;
            UncoverBeforeMainThread();

            // A handler on the native thread returns before the consumed ad starts
            // its replacement load; one on Unity's thread may run much later.
            Deliver(() => {
                if (string.IsNullOrEmpty(errorMessage)) {
                    InvokeSafely(OnAdHidden);
                } else {
                    RaiseDisplayFailed(ShowRejectedCode, errorMessage);
                }
            });
            if (adConsumed) Load();

            // Settle show ownership and cache readiness under the same lock.
            static bool TryTakeShow(OverlayAd context, int generation, int cachedCount) {
                lock (context.nativeAdStateLock) {
                    if (!context.showPendingOrActive || generation != context.showGeneration) {
                        return false;
                    }

                    context.showPendingOrActive = false;
                    context.cachedAdReady       = cachedCount > 0;
                }

                return true;
            }
        }

        // Unity is paused behind a full-screen cover, so a handler waiting for its
        // thread could never take the cover down.
        private void UncoverBeforeMainThread() {
            if (!RaisesEventsOnNativeThread) FullScreenCover.Hide();
        }

        private void RaiseDisplayFailed(int errorCode, string errorMessage) {
            AdError error = new(errorCode, errorMessage);
            Deliver(() => {
                var handler = OnAdDisplayFailed;
                if (handler != null) InvokeSafely(() => handler(error));
            });
        }
    }
}