using System;
using System.Collections.Generic;
using System.IO;
using ALS.Map;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace ALS.Editor
{
    public static class SupplyDropPodBuilder
    {
        private const string FbxPath = "Assets/Models/Props/SupplyDropPod.fbx";
        private const string ControllerPath = "Assets/Animation/Props/SupplyDropPod.controller";
        private const string PrefabPath = "Assets/Prefabs/Map/SupplyDropPod.prefab";
        private const string PaletteFolder = "Assets/Materials/Palette/";
        private const string RingMaterialPath = "Assets/VFX/Materials/Add_Glow_Cyan.mat";
        private const string PreviewPrefix = "__preview__";

        private static readonly string[] _paletteMaterials =
        {
            "Armor_Dark",
            "Metal_Gun",
            "Metal_Light",
            "Accent_Orange",
            "Glow_Cyan",
        };

        [MenuItem("ALS/Wave/Build Supply Drop Pod")]
        public static void Build()
        {
            ConfigureImporter();
            BuildPrefab(BuildController());
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void ConfigureImporter()
        {
            var importer = AssetImporter.GetAtPath(FbxPath) as ModelImporter;
            if (importer == null)
            {
                return;
            }

            importer.importCameras = false;
            importer.importLights = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            foreach (var materialName in _paletteMaterials)
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(PaletteFolder + materialName + ".mat");
                if (material != null)
                {
                    importer.AddRemap(
                        new AssetImporter.SourceAssetIdentifier(typeof(Material), materialName),
                        material
                    );
                }
            }

            ConfigureClips(importer);
            importer.SaveAndReimport();
        }

        private static void ConfigureClips(ModelImporter importer)
        {
            var clips = importer.clipAnimations.Length > 0 ? importer.clipAnimations : importer.defaultClipAnimations;
            for (var index = 0; index < clips.Length; index++)
            {
                var isClosed = clips[index].name.IndexOf("Closed", StringComparison.OrdinalIgnoreCase) >= 0;
                clips[index].loopTime = isClosed;
                clips[index].loopPose = isClosed;
            }

            if (clips.Length > 0)
            {
                importer.clipAnimations = clips;
            }
        }

        private static AnimatorController BuildController()
        {
            Directory.CreateDirectory("Assets/Animation/Props");
            var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter("Open", AnimatorControllerParameterType.Trigger);
            var clips = ExtractClips();
            var closedClip = FindClip(clips, "Closed");
            var openClip = FindClip(clips, "Open");
            var machine = controller.layers[0].stateMachine;
            var closedState = machine.AddState("Closed");
            closedState.motion = closedClip;
            machine.defaultState = closedState;
            var openState = machine.AddState("Open");
            openState.motion = openClip;
            var transition = closedState.AddTransition(openState);
            transition.hasExitTime = false;
            transition.duration = 0.05f;
            transition.AddCondition(AnimatorConditionMode.If, 0f, "Open");
            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static List<AnimationClip> ExtractClips()
        {
            var clips = new List<AnimationClip>();
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(FbxPath))
            {
                if (asset is AnimationClip clip && !clip.name.StartsWith(PreviewPrefix, StringComparison.Ordinal))
                {
                    clips.Add(clip);
                }
            }

            return clips;
        }

        private static AnimationClip FindClip(List<AnimationClip> clips, string token)
        {
            for (var index = 0; index < clips.Count; index++)
            {
                if (clips[index].name.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return clips[index];
                }
            }

            return clips.Count > 0 ? clips[0] : null;
        }

        private static void BuildPrefab(AnimatorController controller)
        {
            Directory.CreateDirectory("Assets/Prefabs/Map");
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
            var root = model != null ? Object.Instantiate(model) : new GameObject("SupplyDropPod");
            root.name = "SupplyDropPod";
            var animator = root.GetComponentInChildren<Animator>(true) ?? root.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            var socket = new GameObject("WeaponSocket").transform;
            socket.SetParent(root.transform, false);
            socket.localPosition = new Vector3(0f, 0.9f, 0f);
            var beacon = BuildBeacon(root.transform);
            beacon.SetActive(false);
            var pod = root.AddComponent<SupplyDropPod>();
            WirePod(pod, animator, socket, beacon);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
        }

        private static GameObject BuildBeacon(Transform parent)
        {
            var beacon = new GameObject("Beacon");
            beacon.transform.SetParent(parent, false);
            var cyan = new Color(0.25f, 0.96f, 1f);
            var beamMat = GlowArt.Beam("Beam_SupplyDropPod", cyan, GlowArt.BeamTexture(), 4.5f);
            var ringMat = AssetDatabase.LoadAssetAtPath<Material>(RingMaterialPath);
            var beam = AddBeaconPart(beacon.transform, "Beam", PrimitiveType.Quad, beamMat);
            beam.localPosition = new Vector3(0f, 2.6f, 0f);
            beam.localScale = Vector3.one * 1.1f;
            var ring = AddBeaconPart(beacon.transform, "Ring", PrimitiveType.Cylinder, ringMat);
            ring.localPosition = new Vector3(0f, 0.05f, 0f);
            ring.localScale = new Vector3(2.2f, 0.02f, 2.2f);
            return beacon;
        }

        private static Transform AddBeaconPart(
            Transform parent,
            string name,
            PrimitiveType primitive,
            Material material
        )
        {
            var instance = GameObject.CreatePrimitive(primitive);
            instance.name = name;
            Object.DestroyImmediate(instance.GetComponent<Collider>());
            instance.transform.SetParent(parent, false);
            var renderer = instance.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return instance.transform;
        }

        private static void WirePod(SupplyDropPod pod, Animator animator, Transform socket, GameObject beacon)
        {
            using var serialized = new SerializedObject(pod);
            serialized.FindProperty("_animator").objectReferenceValue = animator;
            serialized.FindProperty("_weaponSocket").objectReferenceValue = socket;
            serialized.FindProperty("_beacon").objectReferenceValue = beacon;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
