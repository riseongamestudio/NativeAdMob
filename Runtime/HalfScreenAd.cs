using System;
using UnityEngine;

namespace RiseOn.NativeAdMob {
    /// <summary>
    /// An overlay ad that covers a bottom slice of the screen - the collapsible placement.<br/>
    /// HeightRatio is the covered fraction.
    /// </summary>
    public sealed class HalfScreenAd : OverlayAd {
        private const string DefaultFormat = "NATIVE_HALF_SCREEN";

        [Serializable]
        public struct Settings {
            public string AdUnitId;
            public float  HeightRatio;

            /// <summary>
            /// How many ads this placement keeps warm at once.<br/>
            /// 0 means 1 - always hold a spare.<br/>
            /// Raise it where one show is followed straight by another, so the second is already in hand.
            /// </summary>
            public int CacheSize;

            /// <summary>
            /// The panel's own color, alpha included.<br/>
            /// Passed through whole - there is no "unset": a fully transparent color means exactly that, and black is what every placement here asks for.
            /// </summary>
            public Color BackgroundColor;

            [SerializeField] private string format;

            /// <summary>
            /// Where the game puts this placement.<br/>
            /// Unset means NATIVE_COLLAPSIBLE.
            /// </summary>
            public string Format {
                // A struct cannot initialize a field, so the default lives in
                // the reading of it rather than in an assignment.
                readonly get => string.IsNullOrEmpty(format) ? DefaultFormat : format;
                set => format = value;
            }

            /// <summary>
            /// The close button and the countdown that gates it.<br/>
            /// Changeable afterwards through SetClose.
            /// </summary>
            public CloseSettings Close;
        }

        public HalfScreenAd(in Settings settings)
            : base(
                settings.AdUnitId
              , settings.Format
              , fullScreen: false
              , settings.HeightRatio
              , settings.CacheSize
              , settings.BackgroundColor
              , settings.Close) {}
    }
}