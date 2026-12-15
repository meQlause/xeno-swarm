using System.Collections.Generic;
using ALS.Game;
using ALS.Net;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace ALS.Editor
{
    public static class MainMenuSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/MainMenu.unity";
        private const string GameDataPath = "Assets/Data/Game/GameData.asset";
        private const string NetLaunchPath = "Assets/Data/Net/NetLaunch.asset";

        private static readonly Color _backgroundColor = new Color(0.03f, 0.05f, 0.08f, 1f);

        [MenuItem("ALS/Menu/Build Main Menu Scene")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera();
            CreateEventSystem();
            CreateMenuCanvas();
            EditorSceneManager.SaveScene(scene, ScenePath);
            RegisterSceneAtStart();
        }

        private static void CreateCamera()
        {
            var holder = new GameObject("Main Camera", typeof(Camera));
            holder.tag = "MainCamera";
            var camera = holder.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = _backgroundColor;
            camera.orthographic = true;
        }

        private static void CreateEventSystem()
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        private static void CreateMenuCanvas()
        {
            var root = new GameObject(
                "MainMenuCanvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(GraphicRaycaster)
            );
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var controller = root.AddComponent<MainMenuController>();
            var data = AssetDatabase.LoadAssetAtPath<GameData>(GameDataPath);
            if (data != null)
            {
                UiFactory.Wire(controller, "_data", data);
            }

            UiFactory.Wire(controller, "_netDefaults", AssetDatabase.LoadAssetAtPath<NetLaunchData>(NetLaunchPath));
        }

        private static void RegisterSceneAtStart()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!scenes.Exists(entry => entry.path == ScenePath))
            {
                scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }
        }
    }
}
