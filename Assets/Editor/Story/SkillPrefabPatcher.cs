using ALS.Game;
using ALS.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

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
            var hudObject = new SerializedObject(hud);
            var activeButton = (Button)hudObject.FindProperty("_active").objectReferenceValue;
            if (activeButton == null)
            {
                ActiveButtonBuilder.Add(hud);
            }
            else if (hudObject.FindProperty("_activeIcon").objectReferenceValue == null)
            {
                ActiveButtonBuilder.AddIcon(hud, activeButton);
            }

            var screen = ui.GetComponentInChildren<SkillTreeScreen>(true);
            if (new SerializedObject(screen).FindProperty("_activePicker").objectReferenceValue == null)
            {
                ActivePickerBuilder.Add(screen, screen.transform.Find("Panel/SkillsPage"));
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
