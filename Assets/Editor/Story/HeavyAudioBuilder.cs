using ALS.Audio;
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

        [MenuItem("ALS/Story/Build Audio Assets")]
        public static void BuildAll()
        {
            Build();
            BuildWorld();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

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
            entries.arraySize = HeavySounds.All.Length + HeavySoundsExtra.All.Length;
            AddWeaponGroup(list, entries, 0, HeavySounds.All);
            AddWeaponGroup(list, entries, HeavySounds.All.Length, HeavySoundsExtra.All);
            foreach (var reload in HeavySounds.Reloads)
            {
                AddBankSound(list, reload);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            feelObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(bank);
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
                AddBankSound(list, sound);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(bank);
        }

        private static void AddWeaponGroup(
            SerializedProperty bankList,
            SerializedProperty entries,
            int offset,
            HeavySound[] sounds
        )
        {
            for (var index = 0; index < sounds.Length; index++)
            {
                AddBankSound(bankList, sounds[index]);
                FillEntry(entries.GetArrayElementAtIndex(offset + index), sounds[index]);
            }
        }

        private static void AddBankSound(SerializedProperty list, HeavySound sound)
        {
            list.arraySize = Mathf.Max(list.arraySize, (int)sound.Sound + 1);
            list.GetArrayElementAtIndex((int)sound.Sound).objectReferenceValue = BuildSound(sound);
        }

        private static void FillEntry(SerializedProperty entry, HeavySound sound)
        {
            entry.FindPropertyRelative("_weaponId").stringValue = sound.WeaponId;
            entry.FindPropertyRelative("_sound").enumValueIndex = (int)sound.Sound;
            entry.FindPropertyRelative("_reloadSound").enumValueIndex = (int)sound.ReloadSound;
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
            EditorUtility.SetDirty(data);
            return data;
        }
    }
}
