using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.PackageManager;
using UnityEngine.UIElements;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace RiseOn.NativeAdMob.Tests {
    public sealed class DependencyClosureTests {
        [Test] public void NativePackageOwnClosureEnablesUiToolkit() {
            const string module = "com.unity.modules.uielements";
            var owner = PackageInfo.FindForAssembly(typeof(FullScreenAd).Assembly);
            Assert.That(owner, Is.Not.Null);
            Assert.That(owner.name, Is.EqualTo("com.riseon.nativeadmob"));
            Assert.That(owner.version, Is.EqualTo("2.1.5"));
            var registered = PackageInfo.GetAllRegisteredPackages().ToDictionary(p => p.name);
            var seen = new HashSet<string>();
            var pending = new Stack<string>();
            pending.Push(owner.name);
            while (pending.Count != 0) {
                var name = pending.Pop();
                if (!seen.Add(name)) continue;
                Assert.That(registered.ContainsKey(name), Is.True, "Unresolved package dependency: " + name);
                foreach (var dependency in registered[name].dependencies) pending.Push(dependency.name);
            }
            Assert.That(seen.Contains(module), Is.True,
                "The package dependency closure must enable UI Toolkit even without a project root module declaration.");
            Assert.That(registered[module].version, Is.EqualTo("1.0.0"));
        }

        [Test] public void PreviewAndUiToolkitBelongToTheRegisteredPackages() {
            var owner = PackageInfo.FindForAssembly(typeof(FullScreenAd).Assembly);
            Assert.That(owner, Is.Not.Null);
            var preview = AppDomain.CurrentDomain.GetAssemblies().Single(a => a.GetName().Name == "RiseOn.NativeAdMob.Editor");
            var previewOwner = PackageInfo.FindForAssembly(preview);
            Assert.That(previewOwner, Is.Not.Null);
            Assert.That(previewOwner.resolvedPath, Is.EqualTo(owner.resolvedPath));
            Assert.That(preview.GetReferencedAssemblies().Any(a => a.Name == typeof(UIDocument).Assembly.GetName().Name), Is.True);
            Assert.That(preview.GetType("RiseOn.NativeAdMob.Editor.EditorAd"), Is.Not.Null);
            Assert.That(preview.GetType("RiseOn.NativeAdMob.Editor.EditorCover"), Is.Not.Null);
            var module = PackageInfo.GetAllRegisteredPackages().Single(p => p.name == "com.unity.modules.uielements");
            Assert.That(typeof(UIDocument).Assembly.GetName().Name, Is.EqualTo("UnityEngine.UIElementsModule"));
            Assert.That(module.name, Is.EqualTo("com.unity.modules.uielements"));
            Assert.That(module.version, Is.EqualTo("1.0.0"));
        }
    }
}