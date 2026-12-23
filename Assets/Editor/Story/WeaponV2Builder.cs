using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class WeaponV2Builder
    {
        private const string V2Folder = "Assets/Models/Weapons_v2/";
        private const string LegacyFolder = "Assets/Prefabs/Art/";

        private static readonly Quaternion _socketTurn = Quaternion.Euler(90f, 0f, 0f);

        private static readonly Dictionary<string, string> _modelPaths = new Dictionary<string, string>
        {
            { "pistol", V2Folder + "Pistol/Pistol.fbx" },
            { "rifle", V2Folder + "Rifle/Rifle.fbx" },
            { "shotgun", V2Folder + "Shotgun/Shotgun.fbx" },
            { "launcher", V2Folder + "Launcher/Launcher.fbx" },
            { "railgun", V2Folder + "Railgun/Railgun.fbx" },
            { "flamer", V2Folder + "Flamer/Flamer.fbx" },
            { "arcgun", V2Folder + "ArcGun/ArcGun.fbx" },
            { "cryo", V2Folder + "Cryo/Cryo.fbx" },
            { "sawlauncher", V2Folder + "SawLauncher/SawLauncher.fbx" },
            { "minigun", V2Folder + "Minigun/Minigun.fbx" },
            { "minelayer", V2Folder + "MineLayer/MineLayer.fbx" },
            { "blackhole", V2Folder + "BlackHole/BlackHoleGrenade.fbx" },
            { "drone", V2Folder + "Drone/CompanionDrone.fbx" },
        };

        public static Quaternion SocketTurn => _socketTurn;

        private static readonly Dictionary<string, string> _legacyArt = new Dictionary<string, string>
        {
            { "rifle", "LaserRifle" },
            { "shotgun", "Shotgun" },
            { "launcher", "RocketLauncher" },
            { "railgun", "Railgun" },
            { "flamer", "Flamer" },
        };

        public static GameObject LoadWeaponModel(string weaponId)
        {
            if (_modelPaths.TryGetValue(weaponId, out var v2Path))
            {
                var v2Asset = AssetDatabase.LoadAssetAtPath<GameObject>(v2Path);
                if (v2Asset != null)
                {
                    return v2Asset;
                }
            }

            if (_legacyArt.TryGetValue(weaponId, out var legacyName))
            {
                return AssetDatabase.LoadAssetAtPath<GameObject>(LegacyFolder + legacyName + ".prefab");
            }

            return null;
        }
    }
}
