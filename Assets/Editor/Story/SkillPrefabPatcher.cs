using ALS.Game;
using ALS.UI;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class SkillPrefabPatcher
    {
        private const string KitPath = "Assets/Prefabs/Progression/StoryKit.prefab";

        [MenuItem("ALS/Story/Patch Skill Prefabs")]
        public static void Patch()
        {
            var uiPath = StoryUiBuilder.Folder + "/StoryUi.prefab";
            var ui = PrefabUtility.LoadPrefabContents(uiPath);
            var hud = ui.GetComponentInChildren<StoryHudView>(true);
            if (new SerializedObject(hud).FindProperty("_active").objectReferenceValue == null)
            {
                ActiveButtonBuilder.Add(hud);
            }

            Save(ui, uiPath);
            var kit = PrefabUtility.LoadPrefabContents(KitPath);
            SkillKitWiring.Wire(kit.GetComponent<StoryKit>());
            Save(kit, KitPath);
            AssetDatabase.SaveAssets();
        }

        private static void Save(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
