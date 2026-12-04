using System.Collections.Generic;
using ALS.Atmosphere;
using ALS.Game;
using ALS.Streaming;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Editor.Streaming
{
    public static class StreamingSceneSetup
    {
        public static void Apply(Scene scene, ChapterLayout layout, List<string> log)
        {
            var streamer = FindIn<ZoneStreamer>(scene);
            if (streamer == null)
            {
                var holder = new GameObject("Streaming");
                SceneManager.MoveGameObjectToScene(holder, scene);
                streamer = holder.AddComponent<ZoneStreamer>();
            }

            SetReference(streamer, "_layout", layout);
            var director = FindIn<ChapterDirector>(scene);
            if (director == null)
            {
                log.Add("No ChapterDirector in the scene: assign its Streamer field by hand.");
                return;
            }

            SetReference(director, "_streamer", streamer);
            SetReference(director, "_vegetation", FindIn<VegetationRenderer>(scene));
        }

        private static TComponent FindIn<TComponent>(Scene scene)
            where TComponent : Component
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var found = root.GetComponentInChildren<TComponent>(true);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        private static void SetReference(Object owner, string field, Object value)
        {
            var serialized = new SerializedObject(owner);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedProperties();
        }
    }
}
