using System;
using NUnit.Framework;
using UnityEngine;

namespace UniVRMXT.Tests
{
    public sealed class VrmxtRootExtensionImportTests
    {
        [Test]
        public void DispatchesOnlyTheNamedRootObject()
        {
            var root = new GameObject();
            const string Key = "TEST_materials_contours";
            var calls = 0;
            VrmxtRootExtensionImport.Consumer receive = (avatar, nodes, json, file) =>
            {
                Assert.AreSame(root, avatar);
                Assert.AreSame(root.transform, nodes[0]);
                Assert.AreEqual("{\"mode\":\"silhouette\"}", json);
                Assert.AreEqual("Assets/Character.vrm", file);
                calls++;
            };
            VrmxtRootExtensionImport.Register(Key, receive);
            try
            {
                Assert.Throws<InvalidOperationException>(() =>
                    VrmxtRootExtensionImport.Register(Key, (_, __, ___, ____) => {}));
                VrmxtRootExtensionImport.Apply(root, "{\"extensions\":{\"TEST_other\":{}}}", null);
                VrmxtRootExtensionImport.Apply(root, "{\"extensions\":{\"TEST_materials_contours\":true}}", null);
                VrmxtRootExtensionImport.Apply(root, "broken", null);
                VrmxtRootExtensionImport.Apply(root,
                    "{\"extensions\":{\"TEST_materials_contours\":{\"mode\":\"silhouette\"}}}",
                    "Assets/Character.vrm", new[] { root.transform });
                Assert.AreEqual(1, calls);
            }
            finally
            {
                VrmxtRootExtensionImport.Unregister(Key, receive);
                UnityEngine.Object.DestroyImmediate(root);
            }
        }
    }
}
