using ALS.Game;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class SkillKitWiring
    {
        private const string DataFolder = "Assets/Data/Progression/Story";
        private const string FxFolder = "Assets/VFX/Prefabs/";
        private const string MaterialFolder = "Assets/VFX/Materials/";

        public static void Wire(StoryKit kit)
        {
            UiFactory.Wire(kit, "_tuning", Ensure<SkillTuning>("SkillTuning"));
            var active = Ensure<ActiveSkillData>("ActiveSkillData");
            var serialized = new SerializedObject(active);
            serialized.FindProperty("_enemyMask.m_Bits").intValue = LayerMask.GetMask("Enemy");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            UiFactory.Wire(kit, "_active", active);
            UiFactory.Wire(kit, "_fx._shockwave", Particle("VFX_BossStomp"));
            UiFactory.Wire(kit, "_fx._echo", Particle("VFX_EchoDeploy"));
            UiFactory.Wire(kit, "_fx._plantDust", Particle("VFX_PlantDust"));
            UiFactory.Wire(kit, "_fx._releasePuff", Particle("VFX_ReleasePuff"));
            UiFactory.Wire(kit, "_fx._explosion", Particle("VFX_BarrelExplosion"));
            UiFactory.Wire(kit, "_fx._blitz", Particle("VFX_PlasmaHit"));
            UiFactory.Wire(kit, "_fx._revive", Particle("VFX_LevelUp"));
            UiFactory.Wire(kit, "_fx._hologram", Hologram());
        }

        private static TAsset Ensure<TAsset>(string name)
            where TAsset : ScriptableObject
        {
            var path = DataFolder + "/" + name + ".asset";
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<TAsset>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }

        private static Material Hologram()
        {
            var path = MaterialFolder + "EchoHologram.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("ALS/EchoHologram"));
                AssetDatabase.CreateAsset(material, path);
            }

            return material;
        }

        private static ParticleSystem Particle(string name)
        {
            return AssetDatabase
                .LoadAssetAtPath<GameObject>(FxFolder + name + ".prefab")
                .GetComponent<ParticleSystem>();
        }
    }
}
