using System;
using System.Threading;
using UnityEngine;

namespace RiseOn.NativeAdMob {
    /// <summary>Hands native callbacks to Unity's thread in the order they arrive.</summary>
    internal static class MainThread {
        private static SynchronizationContext context;
        private static int threadId;

        // Unity installs its synchronization context after SubsystemRegistration.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Capture() {
            context = SynchronizationContext.Current;
            threadId = Thread.CurrentThread.ManagedThreadId;
        }

        internal static void Run(Action action) {
            if (context == null || Thread.CurrentThread.ManagedThreadId == threadId) action();
            else context.Post(static state => ((Action)state)(), action);
        }
    }
}