using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace UniVRMXT
{
    /// <summary>
    /// Dispatches optional root glTF extension objects to installed consumers after a VRM import.
    /// The consumer owns its component, asset lifetime and duplicate-import behavior.
    /// </summary>
    public static class VrmxtRootExtensionImport
    {
        public delegate void Consumer(GameObject root, IReadOnlyList<Transform> nodes, string payload, string assetPath);

        private static readonly Dictionary<string, Consumer> Consumers =
            new Dictionary<string, Consumer>(StringComparer.Ordinal);

        public static void Register(string name, Consumer consumer)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Specify the glTF extension name.", nameof(name));
            if (consumer == null)
                throw new ArgumentNullException(nameof(consumer));
            if (Consumers.TryGetValue(name, out var existing) && existing != consumer)
                throw new InvalidOperationException($"An import consumer already owns {name}.");
            Consumers[name] = consumer;
        }

        public static void Unregister(string name, Consumer consumer)
        {
            if (Consumers.TryGetValue(name, out var existing) && existing == consumer)
                Consumers.Remove(name);
        }

        public static void Apply(GameObject root, string gltf, string assetPath, IReadOnlyList<Transform> nodes = null)
        {
            if (!root || Consumers.Count == 0 || string.IsNullOrWhiteSpace(gltf))
                return;

            JObject document;
            try { document = JObject.Parse(gltf); }
            catch (JsonException) { return; }
            if (!(document["extensions"] is JObject extensions))
                return;

            foreach (var consumer in Consumers.ToArray())
            {
                if (!(extensions[consumer.Key] is JObject payload))
                    continue;
                try { consumer.Value(root, nodes, payload.ToString(Formatting.None), assetPath); }
                catch (Exception error) { Debug.LogException(error); }
            }
        }
    }
}
