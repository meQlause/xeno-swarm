using ALS.Game;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class SkillKitWiring
    {
        private const string DataFolder = "Assets/Data/Progression/Story";
        private const string FxFolder = "Assets/VFX/Prefabs/";

        public static void Wire(StoryKit kit)
        {
            UiFactory.Wire(kit, "_tuning", Ensure<SkillTuning>("SkillTuning"));
            var active = Ensure<ActiveSkillData>("ActiveSkillData");
            var serialized = new SerializedObject(active);
            serialized.FindProperty("_enemyMask.m_Bits").intValue = LayerMask.GetMask("Enemy");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            UiFactory.Wire(kit, "_active", active);
            UiFactory.Wire(kit, "_fx._shockwave", Particle("VFX_BossStomp"));
            UiFactory.Wire(kit, "_fx._echo", Particle("VFX_ElectricSparks"));
            UiFactory.Wire(kit, "_fx._explosion", Particle("VFX_BarrelExplosion"));
            UiFactory.Wire(kit, "_fx._blitz", Particle("VFX_PlasmaHit"));
            UiFactory.Wire(kit, "_fx._revive", Particle("VFX_LevelUp"));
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

        private static ParticleSystem Particle(string name)
        {
            return AssetDatabase
                .LoadAssetAtPath<GameObject>(FxFolder + name + ".prefab")
                .GetComponent<ParticleSystem>();
        }
    }
}
