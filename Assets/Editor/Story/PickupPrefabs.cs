using ALS.Feedback;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class PickupPrefabs
    {
        public const string LootFolder = "Assets/Prefabs/Progression/Loot/";
        private const string ProgressionFolder = "Assets/Prefabs/Progression/";

        public static GameObject Item(string name, Color color, PrimitiveType shape)
        {
            var root = new GameObject(name);
            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);
            var model = GameObject.CreatePrimitive(shape);
            Object.DestroyImmediate(model.GetComponent<Collider>());
            model.transform.SetParent(visual.transform, false);
            model.transform.localScale = Vector3.one * 0.35f;
            var renderer = model.GetComponent<Renderer>();
            renderer.sharedMaterial = GlowArt.Emissive("Pickup_" + name, color);
            AddGlow(root, visual.transform, new[] { renderer }, color);
            return Save(root, LootFolder + name + ".prefab");
        }

        public static void PatchExisting()
        {
            Patch(ProgressionFolder + "ScrapPickup.prefab", new Color(1f, 0.8f, 0.15f));
            Patch(ProgressionFolder + "EmberPickup.prefab", new Color(0.7f, 0.3f, 1f));
            Patch(LootFolder + "MedkitPickup.prefab", new Color(0.3f, 1f, 0.4f));
            Patch(LootFolder + "AmmoPickup.prefab", new Color(1f, 0.55f, 0.1f));
        }

        private static void Patch(string path, Color color)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            if (root.GetComponent<PickupGlow>() == null)
            {
                var visual = new GameObject("Visual");
                visual.transform.SetParent(root.transform, false);
                for (var index = root.transform.childCount - 2; index >= 0; index--)
                {
                    root.transform.GetChild(index).SetParent(visual.transform, true);
                }

                AddGlow(root, visual.transform, root.GetComponentsInChildren<Renderer>(), color);
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        private static void AddGlow(GameObject root, Transform visual, Renderer[] renderers, Color color)
        {
            var beam = GameObject.CreatePrimitive(PrimitiveType.Quad);
            beam.name = "Beam";
            Object.DestroyImmediate(beam.GetComponent<Collider>());
            beam.transform.SetParent(root.transform, false);
            beam.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            var beamRenderer = beam.GetComponent<Renderer>();
            beamRenderer.sharedMaterial = GlowArt.Beam("Beam_" + root.name, color, GlowArt.BeamTexture(), 2.6f);
            beamRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            beam.transform.localScale = Vector3.one * 0.9f;
            var halo = Object.Instantiate(beam, root.transform);
            halo.name = "Halo";
            halo.transform.localPosition = Vector3.zero;
            halo.GetComponent<Renderer>().sharedMaterial = GlowArt.Beam(
                "Halo_" + root.name,
                color,
                GlowArt.RadialTexture(),
                1f
            );
            var glow = root.AddComponent<PickupGlow>();
            UiFactory.Wire(glow, "_visual", visual);
            UiFactory.WireAll(glow, "_glowRenderers", renderers);
        }

        private static GameObject Save(GameObject root, string path)
        {
            var asset = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return asset;
        }
    }
}
