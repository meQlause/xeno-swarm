using UnityEditor;

namespace ALS.Editor
{
    public static class WeaponAssetBuilder
    {
        [MenuItem("ALS/Story/Build Weapon Assets")]
        public static void Build()
        {
            WeaponDataBuilder.Build();
            UpgradeTrackBuilder.Build();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
