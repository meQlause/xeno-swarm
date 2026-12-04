using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Editor.Streaming
{
    public static class AreaSceneWriter
    {
        public static void Move(Transform root, string scenePath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(scenePath));
            var area = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            root.SetParent(null, true);
            SceneManager.MoveGameObjectToScene(root.gameObject, area);
            EditorSceneManager.SaveScene(area, scenePath);
            EditorSceneManager.CloseScene(area, true);
        }
    }
}
