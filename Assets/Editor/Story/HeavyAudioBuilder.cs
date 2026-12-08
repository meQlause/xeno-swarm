using ALS.Audio;
using ALS.Core;
using ALS.Game;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class HeavyAudioBuilder
    {
        private const string DataFolder = "Assets/Data/Audio/";
        private const string ClipFolder = "Assets/Audio/SFX/";
        private const float PitchJitter = 0.05f;
        private const int Priority = 150;

        private static readonly HeavySound[] _extraFeel =
        {
            new HeavySound
            {
                WeaponId = WeaponIds.Pistol,
                Sound = SoundId.Shot,
                Shake = 0.04f,
                RecoilKick = 0.05f,
                MuzzleColor = new Color(0.2f, 0.9f, 1f, 1f),
            },
            new HeavySound
            {
                WeaponId = "arcgun",
                Sound = SoundId.RailgunShot,
                Shake = 0.12f,
                RecoilKick = 0.08f,
                MuzzleColor = new Color(0.35f, 0.85f, 1f, 1f),
            },
            new HeavySound
            {
                WeaponId = "cryo",
                Sound = SoundId.FlamerShot,
                Shake = 0.03f,
                RecoilKick = 0.04f,
                MuzzleColor = new Color(0.6f, 0.95f, 1f, 1f),
            },
            new HeavySound
            {
                WeaponId = "sawlauncher",
                Sound = SoundId.LauncherShot,
                Shake = 0.16f,
                RecoilKick = 0.11f,
                MuzzleColor = new Color(1f, 0.65f, 0.2f, 1f),
            },
            new HeavySound
            {
                WeaponId = "minigun",
                Sound = SoundId.RifleShot,
                Shake = 0.07f,
                RecoilKick = 0.07f,
                MuzzleColor = new Color(1f, 0.85f, 0.35f, 1f),
                EjectsShell = true,
            },
            new HeavySound
            {
                WeaponId = "minelayer",
                Sound = SoundId.EchoDeploy,
                Shake = 0.08f,
                RecoilKick = 0.06f,
                MuzzleColor = new Color(1f, 0.3f, 0.2f, 1f),
            },
            new HeavySound
            {
                WeaponId = "blackhole",
                Sound = SoundId.EchoBlast,
                Shake = 0.25f,
                RecoilKick = 0.13f,
                MuzzleColor = new Color(0.55f, 0.25f, 1f, 1f),
            },
            new HeavySound
            {
                WeaponId = "drone",
                Sound = SoundId.EchoDeploy,
                Shake = 0.06f,
                RecoilKick = 0.05f,
                MuzzleColor = new Color(0.25f, 0.95f, 1f, 1f),
            },
        };

        public static HeavyFeel Build()
        {
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(DataFolder + "SoundBank.asset");
            var serialized = new SerializedObject(bank);
            var list = serialized.FindProperty("_sounds");
            var feel = WeaponDataBuilder.Ensure(
                "Assets/Data/Weapons/HeavyFeel.asset",
                ScriptableObject.CreateInstance<HeavyFeel>
            );
            var feelObject = new SerializedObject(feel);
            var entries = feelObject.FindProperty("_entries");
            entries.arraySize = HeavySounds.All.Length + _extraFeel.Length;
            for (var index = 0; index < HeavySounds.All.Length; index++)
            {
                var sound = HeavySounds.All[index];
                list.arraySize = Mathf.Max(list.arraySize, (int)sound.Sound + 1);
                list.GetArrayElementAtIndex((int)sound.Sound).objectReferenceValue = BuildSound(sound);
                FillEntry(entries.GetArrayElementAtIndex(index), sound);
            }

            for (var index = 0; index < _extraFeel.Length; index++)
            {
                FillEntry(entries.GetArrayElementAtIndex(HeavySounds.All.Length + index), _extraFeel[index]);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            feelObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(feel);
            return feel;
        }

        public static void BuildWorld()
        {
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(DataFolder + "SoundBank.asset");
            var serialized = new SerializedObject(bank);
            var list = serialized.FindProperty("_sounds");
            foreach (var sound in WorldSounds.All)
            {
                list.arraySize = Mathf.Max(list.arraySize, (int)sound.Sound + 1);
                list.GetArrayElementAtIndex((int)sound.Sound).objectReferenceValue = BuildSound(sound);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(bank);
        }

        private static void FillEntry(SerializedProperty entry, HeavySound sound)
        {
            entry.FindPropertyRelative("_weaponId").stringValue = sound.WeaponId;
            entry.FindPropertyRelative("_sound").enumValueIndex = (int)sound.Sound;
            entry.FindPropertyRelative("_shake").floatValue = sound.Shake;
            entry.FindPropertyRelative("_recoilKick").floatValue = sound.RecoilKick;
            entry.FindPropertyRelative("_muzzleColor").colorValue = sound.MuzzleColor;
            entry.FindPropertyRelative("_ejectsShell").boolValue = sound.EjectsShell;
        }

        private static SoundData BuildSound(HeavySound sound)
        {
            var path = DataFolder + "Sound_" + sound.Sound + ".asset";
            var data = WeaponDataBuilder.Ensure(path, ScriptableObject.CreateInstance<SoundData>);
            var serialized = new SerializedObject(data);
            var clips = serialized.FindProperty("_clips");
            clips.arraySize = sound.Clips.Length;
            for (var index = 0; index < sound.Clips.Length; index++)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(ClipFolder + sound.Clips[index] + ".wav");
                clips.GetArrayElementAtIndex(index).objectReferenceValue = clip;
            }

            serialized.FindProperty("_volume").floatValue = sound.Volume;
            serialized.FindProperty("_pitch").floatValue = sound.Pitch;
            serialized.FindProperty("_pitchJitter").floatValue = PitchJitter;
            serialized.FindProperty("_cooldown").floatValue = sound.Cooldown;
            serialized.FindProperty("_maxVoices").intValue = sound.Voices;
            serialized.FindProperty("_priority").intValue = Priority;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return data;
        }
    }
}
