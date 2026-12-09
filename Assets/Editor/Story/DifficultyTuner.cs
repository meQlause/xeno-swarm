using ALS.Combat;
using ALS.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Editor
{
    public static class DifficultyTuner
    {
        private const int PlayerMaxHealth = 75;

        private static readonly string[] _storyScenes =
        {
            "Assets/Scenes/Story/Ch1_Wreck.unity",
            "Assets/Scenes/Story/Ch2_WhisperingCanyon.unity",
            "Assets/Scenes/Story/Ch3_SporeMarsh.unity",
            "Assets/Scenes/Story/Ch4_GlassDesert.unity",
            "Assets/Scenes/Story/Ch5_HiveTunnels.unity",
            "Assets/Scenes/Story/Ch6_IceOutpost.unity",
            "Assets/Scenes/Story/Ch7_SunkenLab.unity",
            "Assets/Scenes/Story/Ch8_LastLight.unity",
        };

        [MenuItem("ALS/Story/Apply Difficulty Tuning")]
        public static void ApplyAll()
        {
            foreach (var scenePath in _storyScenes)
            {
                TuneScene(scenePath);
            }

            AssetDatabase.SaveAssets();
        }

        private static void TuneScene(string scenePath)
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var player = FindPlayer(scene);
            if (player == null)
            {
                return;
            }

            var health = player.GetComponent<HealthComponent>();
            if (health == null)
            {
                return;
            }

            var serialized = new SerializedObject(health);
            serialized.FindProperty("_maxHealth").intValue = PlayerMaxHealth;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static PlayerController FindPlayer(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var found = root.GetComponentInChildren<PlayerController>(true);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }
    }
}
