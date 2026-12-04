using ALS.Weapons;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class WeaponPrefabBuilder
    {
        private const string Folder = "Assets/Prefabs/Weapons";
        private const string BoltPath = Folder + "/PlasmaBolt.prefab";
        private static readonly Vector3 _pickupSize = new Vector3(0.9f, 0.25f, 0.3f);
        private static readonly Color _pickupColor = new Color(0.1f, 0.9f, 1f, 1f);

        public static PlasmaGrenade BuildGrenade()
        {
            var bolt = AssetDatabase.LoadAssetAtPath<GameObject>(BoltPath);
            var root = (GameObject)PrefabUtility.InstantiatePrefab(bolt);
            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
            Object.DestroyImmediate(root.GetComponent<PlasmaBolt>());
            root.name = "PlasmaGrenade";
            var grenade = root.AddComponent<PlasmaGrenade>();
            UiFactory.Wire(grenade, "_trail", root.GetComponentInChildren<TrailRenderer>());
            return GraphBuilder.SaveTo(root, Folder, "PlasmaGrenade").GetComponent<PlasmaGrenade>();
        }

        public static HeavyPickup BuildPickups()
        {
            var drop = BuildPickup("HeavyPickup", string.Empty);
            foreach (var spec in HeavySpecs.All)
            {
                BuildPickup("Pickup_" + spec.WeaponId, spec.WeaponId);
            }

            return drop;
        }

        private static HeavyPickup BuildPickup(string name, string weaponId)
        {
            var root = new GameObject(name);
            var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = Vector3.up * 0.4f;
            visual.transform.localScale = _pickupSize;
            visual.GetComponent<MeshRenderer>().sharedMaterial = PickupMaterial();
            var pickup = root.AddComponent<HeavyPickup>();
            var serialized = new SerializedObject(pickup);
            serialized.FindProperty("_weaponId").stringValue = weaponId;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return GraphBuilder.SaveTo(root, Folder, name).GetComponent<HeavyPickup>();
        }

        private static Material PickupMaterial()
        {
            return WeaponDataBuilder.Ensure(Folder + "/HeavyPickup.mat", NewMaterial);
        }

        private static Material NewMaterial()
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.color = _pickupColor;
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", _pickupColor * 2f);
            return material;
        }
    }
}
