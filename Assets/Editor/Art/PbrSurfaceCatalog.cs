using System;

namespace ALS.Editor.Art
{
    internal static class PbrSurfaceCatalog
    {
        private static readonly PbrSurfacePreset _metal = Surface("Metal_Normal.png", 0.7f, 0.85f, 0.62f)
            .WithDetail("Metal_Albedo.png", "Metal_AO.png", 0.8f)
            .WithTileMeters(1f);
        private static readonly PbrSurfacePreset _armor = Surface("Armor_Normal.png", 0.6f, 0.35f, 0.58f)
            .WithDetail("Armor_Albedo.png", "Armor_AO.png", 0.75f)
            .WithTileMeters(1.2f);
        private static readonly PbrSurfacePreset _accent = Surface("Armor_Normal.png", 0.5f, 0.25f, 0.6f)
            .WithDetail("Armor_Albedo.png", "Armor_AO.png", 0.6f)
            .WithTileMeters(1.2f);
        private static readonly PbrSurfacePreset _glass = Surface("Rock_Normal.png", 0.45f, 0.15f, 0.82f)
            .WithTileMeters(2f);
        private static readonly PbrSurfacePreset _rock = Surface("Rock_Normal.png", 0.78f, 0f, 0.18f)
            .WithTileMeters(4f);
        private static readonly PbrSurfacePreset _concrete = Surface("Concrete_Normal.png", 0.65f, 0.05f, 0.25f)
            .WithTileMeters(3f);
        private static readonly PbrSurfacePreset _hull = Surface("Concrete_Normal.png", 0.65f, 0.2f, 0.35f)
            .WithTileMeters(3f);
        private static readonly PbrSurfacePreset _ground = Surface("Ground_Normal.png", 0.7f, 0f, 0.15f)
            .WithTileMeters(6f);
        private static readonly PbrSurfacePreset _mud = Surface("Ground_Normal.png", 0.68f, 0f, 0.22f)
            .WithTileMeters(4f);
        private static readonly PbrSurfacePreset _chitin = Surface("Chitin_Normal.png", 0.9f, 0.15f, 0.68f)
            .WithDetail("Chitin_Albedo.png", "Chitin_AO.png", 0.9f)
            .WithTileMeters(1.6f);
        private static readonly PbrSurfacePreset _organic = Surface("AlienFlesh_Normal.png", 0.85f, 0.02f, 0.48f)
            .WithDetail("AlienFlesh_Albedo.png", "AlienFlesh_AO.png", 0.85f)
            .WithTileMeters(1.4f);
        private static readonly PbrSurfacePreset _fungus = Surface("Fungus_Normal.png", 0.8f, 0f, 0.36f)
            .WithDetail("Fungus_Albedo.png", "Fungus_AO.png", 0.8f)
            .WithTileMeters(1f);
        private static readonly PbrSurfacePreset _bark = Surface("Bark_Normal.png", 0.9f, 0f, 0.16f)
            .WithDetail("Bark_Albedo.png", "Bark_AO.png", 0.9f)
            .WithTileMeters(1.5f);
        private static readonly PbrSurfacePreset _foliage = Surface("Foliage_Normal.png", 0.7f, 0f, 0.28f)
            .WithDetail("Foliage_Albedo.png", "Foliage_AO.png", 0.8f)
            .WithTileMeters(0.8f);
        private static readonly PbrSurfacePreset _fallback = Surface("Rock_Normal.png", 0.55f, 0f, 0.25f)
            .WithTileMeters(3f);

        private static readonly PrefixRule[] _rules =
        {
            new PrefixRule("Metal_", _metal),
            new PrefixRule("Armor_", _armor),
            new PrefixRule("Hazard_", _armor),
            new PrefixRule("Accent_", _accent),
            new PrefixRule("Glass_", _glass),
            new PrefixRule("Rock_", _rock),
            new PrefixRule("Cliff_", _rock),
            new PrefixRule("Stone_", _rock),
            new PrefixRule("Concrete_", _concrete),
            new PrefixRule("Hull_", _hull),
            new PrefixRule("Debris_", _concrete),
            new PrefixRule("Ground_", _ground),
            new PrefixRule("Mud_", _mud),
            new PrefixRule("Boss_Shell", _chitin),
            new PrefixRule("Carapace_", _chitin),
            new PrefixRule("Chitin_", _chitin),
            new PrefixRule("Alien_", _organic),
            new PrefixRule("Boss_", _organic),
            new PrefixRule("Hive_", _organic),
            new PrefixRule("Worm_", _organic),
            new PrefixRule("Fungus_", _fungus),
            new PrefixRule("Bark_", _bark),
            new PrefixRule("Moss_", _foliage),
            new PrefixRule("Reed_", _foliage),
            new PrefixRule("Rust_", _foliage),
        };

        internal static PbrSurfacePreset ResolveMaterialPreset(string materialName)
        {
            foreach (var rule in _rules)
            {
                if (materialName.StartsWith(rule.Prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return rule.Preset;
                }
            }

            return _fallback;
        }

        internal static PbrSurfacePreset ResolveVegetationPreset(string materialName)
        {
            if (
                materialName.StartsWith("Mud_", StringComparison.OrdinalIgnoreCase)
                || materialName.StartsWith("Worm_", StringComparison.OrdinalIgnoreCase)
                || materialName.StartsWith("Bark_", StringComparison.OrdinalIgnoreCase)
            )
            {
                return _bark;
            }

            if (materialName.StartsWith("Fungus_", StringComparison.OrdinalIgnoreCase))
            {
                return _fungus;
            }

            return _foliage;
        }

        internal static string ResolveTerrainNormalName(string layerName)
        {
            if (layerName.Contains("Rock", StringComparison.OrdinalIgnoreCase))
            {
                return "Terrain_Rock_Normal.png";
            }

            if (layerName.Contains("Violet", StringComparison.OrdinalIgnoreCase))
            {
                return "Terrain_Violet_Normal.png";
            }

            if (layerName.Contains("Sand", StringComparison.OrdinalIgnoreCase))
            {
                return "Terrain_Sand_Normal.png";
            }

            return "Terrain_Dark_Normal.png";
        }

        private static PbrSurfacePreset Surface(string normalName, float bumpScale, float metallic, float smoothness) =>
            new PbrSurfacePreset(normalName, bumpScale, metallic, smoothness);

        private readonly struct PrefixRule
        {
            public PrefixRule(string prefix, PbrSurfacePreset preset)
            {
                Prefix = prefix;
                Preset = preset;
            }

            public string Prefix { get; }
            public PbrSurfacePreset Preset { get; }
        }
    }
}
