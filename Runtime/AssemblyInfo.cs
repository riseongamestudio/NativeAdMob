using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

// Run the startup check even when the game never references an ad API.
[assembly: AlwaysLinkAssembly]

// The platform assemblies implement the internal client SPI; nobody else
// gets to see it.
[assembly: InternalsVisibleTo("RiseOn.NativeAdMob.Android")]
[assembly: InternalsVisibleTo("RiseOn.NativeAdMob.IOS")]
[assembly: InternalsVisibleTo("RiseOn.NativeAdMob.Editor")]